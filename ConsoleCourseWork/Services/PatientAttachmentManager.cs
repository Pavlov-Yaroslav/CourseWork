using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleCourceWork.Interfaces;
using ConsoleCourceWork.Models;

namespace ConsoleCourceWork.Services
{
    public class PatientAttachmentManager
    {
        private readonly Dictionary<IPatient, Clinic> _patientToClinic = new Dictionary<IPatient, Clinic>();
        private readonly Dictionary<Clinic, List<IPatient>> _clinicToPatients = new Dictionary<Clinic, List<IPatient>>();

        private static PatientAttachmentManager _instance;
        private static readonly object _lock = new object();

        public static PatientAttachmentManager Instance
        {
            get
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new PatientAttachmentManager();
                    }
                    return _instance;
                }
            }
        }

        private PatientAttachmentManager() { }

        public bool Attach(IPatient patient, Clinic clinic)
        {
            if (patient == null || clinic == null)
            {
                throw new ArgumentNullException("Пациент или клиника не могут быть null");
            }

            if (_patientToClinic.ContainsKey(patient) && _patientToClinic[patient] == clinic)
            {
                throw new InvalidOperationException($"Пациент {patient.Surname} уже прикреплен к '{clinic.Name}'");
            }

            if (_patientToClinic.ContainsKey(patient))
            {
                var currentClinic = _patientToClinic[patient];
                throw new InvalidOperationException($"Пациент {patient.Surname} уже прикреплен к '{currentClinic.Name}'");
            }

            _patientToClinic[patient] = clinic;

            if (!_clinicToPatients.ContainsKey(clinic))
                _clinicToPatients[clinic] = new List<IPatient>();

            _clinicToPatients[clinic].Add(patient);

            return true;
        }

        public bool Detach(IPatient patient)
        {
            if (!_patientToClinic.ContainsKey(patient))
            {
                throw new InvalidOperationException($"Пациент {patient.Surname} не прикреплен ни к одной клинике");
            }

            var clinic = _patientToClinic[patient];

            _patientToClinic.Remove(patient);
            _clinicToPatients[clinic].Remove(patient);

            if (!_clinicToPatients[clinic].Any())
                _clinicToPatients.Remove(clinic);

            return true;
        }

        public Clinic GetClinicForPatient(IPatient patient)
        {
            _patientToClinic.TryGetValue(patient, out var clinic);
            return clinic;
        }

        public List<IPatient> GetPatientsForClinic(Clinic clinic)
        {
            _clinicToPatients.TryGetValue(clinic, out var patients);
            return patients ?? new List<IPatient>();
        }

        public bool IsAttached(IPatient patient) => _patientToClinic.ContainsKey(patient);

        public int GetPatientCount(Clinic clinic)
        {
            return GetPatientsForClinic(clinic).Count;
        }

        public bool TransferPatient(IPatient patient, Clinic newClinic)
        {
            if (!IsAttached(patient))
            {
                return Attach(patient, newClinic);
            }

            var oldClinic = GetClinicForPatient(patient);
            Detach(patient);
            Attach(patient, newClinic);

            return true;
        }
    }
}