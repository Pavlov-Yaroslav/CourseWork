using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleCourceWork.Enums;
using ConsoleCourceWork.Interfaces;
using ConsoleCourceWork.Models;

namespace ConsoleCourceWork.Services
{
    public class StaffManagementService
    {
        private readonly Hospital _hospital;
        private readonly Dictionary<IStaff, StaffPlacement> _staffPlacements;

        public StaffManagementService(Hospital hospital)
        {
            _hospital = hospital ?? throw new ArgumentNullException(nameof(hospital));
            _staffPlacements = new Dictionary<IStaff, StaffPlacement>();
        }

        public StaffPlacement HireStaff(IStaff staff, IDepartment department = null)
        {
            if (staff == null)
                throw new ArgumentNullException(nameof(staff));

            if (_staffPlacements.ContainsKey(staff) && _staffPlacements[staff].IsActive)
            {
                throw new InvalidOperationException($"Сотрудник {staff.Surname} уже работает в больнице!");
            }

            var placement = new StaffPlacement(staff, department);
            _staffPlacements[staff] = placement;

            return placement;
        }

        public bool DismissStaff(IStaff staff)
        {
            if (!_staffPlacements.ContainsKey(staff))
            {
                throw new InvalidOperationException($"Сотрудник {staff.Surname} не работает в этой больнице.");
            }

            var placement = _staffPlacements[staff];

            if (!placement.IsActive)
            {
                throw new InvalidOperationException($"Сотрудник {staff.Surname} уже уволен.");
            }

            placement.SetDismissal();
            return true;
        }

        public List<StaffPlacement> GetActiveStaff()
        {
            return _staffPlacements.Values
                .Where(p => p.IsActive)
                .ToList();
        }

        public List<StaffPlacement> GetStaffByDepartment(IDepartment department)
        {
            return _staffPlacements.Values
                .Where(p => p.IsActive && p.Department == department)
                .ToList();
        }

        public bool AssignStaffToDepartment(IStaff staff, IDepartment department)
        {
            if (!_staffPlacements.ContainsKey(staff))
            {
                throw new InvalidOperationException($"Сотрудник {staff.Surname} не работает в этой больнице.");
            }

            var placement = _staffPlacements[staff];

            if (!placement.IsActive)
            {
                throw new InvalidOperationException($"Сотрудник {staff.Surname} уволен, нельзя назначить в отделение.");
            }

            placement.UpdateDepartment(department);
            return true;
        }

        public IMedicalStaff FindDoctorForPatient(IDepartment department, SpecializationDep requiredSpecialization,
                                                 PatientManagementService patientService)
        {
            var doctorsInDepartment = _staffPlacements
                .Where(kvp => kvp.Value.IsActive &&
                              kvp.Value.Department == department &&
                              kvp.Key is IMedicalStaff medicalStaff &&
                              medicalStaff.IsActive &&
                              IsSpecializationMatch(medicalStaff.Specialization, requiredSpecialization))
                .Select(kvp => kvp.Key as IMedicalStaff)
                .ToList();

            if (doctorsInDepartment.Any())
            {
                return doctorsInDepartment
                    .OrderBy(doctor => CountPatientsByDoctor(doctor, patientService))
                    .First();
            }

            var allDoctors = _staffPlacements
                .Where(kvp => kvp.Value.IsActive &&
                              kvp.Key is IMedicalStaff medicalStaff &&
                              medicalStaff.IsActive &&
                              IsSpecializationMatch(medicalStaff.Specialization, requiredSpecialization))
                .Select(kvp => kvp.Key as IMedicalStaff)
                .ToList();

            if (!allDoctors.Any())
            {
                return null;
            }

            return allDoctors
                .OrderBy(doctor => CountPatientsByDoctor(doctor, patientService))
                .First();
        }

        private int CountPatientsByDoctor(IMedicalStaff doctor, PatientManagementService patientService)
        {
            return patientService.GetActivePlacements()
                .Count(p => p.AttendingDoctor == doctor);
        }

        private bool IsSpecializationMatch(MedicalSpecialization doctorSpecialization, SpecializationDep departmentSpecialization)
        {
            switch (departmentSpecialization)
            {
                case SpecializationDep.SurgicalDep:
                    return doctorSpecialization == MedicalSpecialization.Surgeon;
                case SpecializationDep.CardiologyDep:
                    return doctorSpecialization == MedicalSpecialization.Cardiologist;
                case SpecializationDep.GeneralMedicineDep:
                    return doctorSpecialization == MedicalSpecialization.Therapist;
                default:
                    return false;
            }
        }

        public List<IMedicalStaff> GetAllMedicalStaff()
        {
            return _staffPlacements.Values
                .Where(p => p.IsActive && p.Staff is IMedicalStaff)
                .Select(p => p.Staff as IMedicalStaff)
                .ToList();
        }

        public List<ISupportStaff> GetAllSupportStaff()
        {
            return _staffPlacements.Values
                .Where(p => p.IsActive && p.Staff is ISupportStaff)
                .Select(p => p.Staff as ISupportStaff)
                .ToList();
        }

        public List<IHazardWorkStaff> GetAllHazardStaff()
        {
            return _staffPlacements.Values
                .Where(p => p.IsActive && p.Staff is IHazardWorkStaff)
                .Select(p => p.Staff as IHazardWorkStaff)
                .ToList();
        }
    }
}
