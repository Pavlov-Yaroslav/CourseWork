using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleCourceWork.Interfaces;
using ConsoleCourceWork.Models;
using ConsoleCourceWork.Enums;

namespace ConsoleCourceWork.Services
{
    public class PatientManagementService
    {
        private readonly Hospital _hospital;
        private readonly Dictionary<IPatient, PatientPlacement> _patientPlacements;

        public PatientManagementService(Hospital hospital)
        {
            _hospital = hospital ?? throw new ArgumentNullException(nameof(hospital));
            _patientPlacements = new Dictionary<IPatient, PatientPlacement>();
        }

        public PatientPlacement AdmitPatient(IPatient patient, IDiagnosis diagnosis)
        {
            if (_patientPlacements.ContainsKey(patient) && _patientPlacements[patient].IsActive)
            {
                throw new InvalidOperationException($"Пациент уже находится в больнице!");
            }

            var department = FindAvailableDepartment(diagnosis.RequiredSpecialization);
            if (department == null)
            {
                throw new InvalidOperationException($"Нет свободных коек в отделении {diagnosis.RequiredSpecialization}");
            }

            var availableBed = department.FindAvailableBed();
            if (availableBed == null)
            {
                throw new InvalidOperationException("Не удалось найти свободную койку");
            }

            var building = FindBuildingByDepartment(department);
            if (building == null)
                throw new InvalidOperationException("Не удалось найти здание для отделения");

            var placement = new PatientPlacement(
                patient, diagnosis, building,
                department, availableBed.Value.ward,
                availableBed.Value.bedNumber
            );

            _patientPlacements[patient] = placement;
            return placement;
        }

        public bool DischargePatient(IPatient patient)
        {
            if (!_patientPlacements.ContainsKey(patient))
                return false;

            var placement = _patientPlacements[patient];
            if (!placement.IsActive)
                return false;

            var doctors = new List<IMedicalStaff>();
            if (placement.AttendingDoctor != null)
                doctors.Add(placement.AttendingDoctor);

            var record = TreatmentRecordGenerator.GenerateTreatmentRecord(
                patient: patient,
                institution: _hospital as IMedInstitution,
                diagnosis: placement.Diagnosis,
                doctors: doctors,
                daysInTreatment: (int)(DateTime.Now - placement.AdmissionDate).TotalDays
            );

            patient.TreatmentHistory.Add(record);
            placement.Discharge();

            return true;
        }

        public List<PatientPlacement> GetActivePlacements()
        {
            return _patientPlacements.Values
                .Where(p => p.IsActive)
                .ToList();
        }

        public List<PatientPlacement> GetDischargedPatients()
        {
            return _patientPlacements.Values
                .Where(p => !p.IsActive)
                .ToList();
        }

        public bool HasPatient(IPatient patient)
        {
            return _patientPlacements.ContainsKey(patient);
        }

        public PatientPlacement GetPatientPlacement(IPatient patient)
        {
            _patientPlacements.TryGetValue(patient, out var placement);
            return placement;
        }

        private IDepartment FindAvailableDepartment(SpecializationDep specialization)
        {
            foreach (var building in _hospital.Buildings)
            {
                var department = building.FindDepartmentBySpecialization(specialization);
                if (department != null) return department;
            }
            return null;
        }

        private IBuilding FindBuildingByDepartment(IDepartment department)
        {
            return _hospital.Buildings.FirstOrDefault(b => b.Departments.Contains(department));
        }

        public bool DischargePatient(IPatient patient, IDiagnosis finalDiagnosis = null)
        {
            if (!_patientPlacements.ContainsKey(patient))
            {
                throw new InvalidOperationException($"Пациент {patient.Surname} {patient.Name} не найден в системе.");
            }

            var placement = _patientPlacements[patient];

            if (!placement.IsActive)
            {
                throw new InvalidOperationException($"Пациент {patient.Surname} {patient.Name} уже выписан.");
            }

            var diagnosis = finalDiagnosis ?? placement.Diagnosis;

            var doctors = new List<IMedicalStaff>();
            if (placement.AttendingDoctor != null)
                doctors.Add(placement.AttendingDoctor);

            var hospitalStaff = _hospital.StaffService.GetAllMedicalStaff();
            foreach (var doctor in hospitalStaff)
            {
                if (doctor != placement.AttendingDoctor && doctors.Count < 3)
                    doctors.Add(doctor);
            }

            var treatmentRecord = TreatmentRecordGenerator.GenerateTreatmentRecord(
                patient: patient,
                institution: _hospital as IMedInstitution,
                diagnosis: diagnosis,
                doctors: doctors,
                daysInTreatment: (int)(DateTime.Now - placement.AdmissionDate).TotalDays
            );

            patient.TreatmentHistory.Add(treatmentRecord);
            placement.Discharge();

            return true;
        }
    }
}