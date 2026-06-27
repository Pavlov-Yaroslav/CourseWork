using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleCourceWork.Interfaces;
using ConsoleCourceWork.Models;

namespace ConsoleCourceWork.Services
{
    public class ClinicAttachmentManager
    {
        private readonly Dictionary<Clinic, Hospital> _clinicToHospital = new Dictionary<Clinic, Hospital>();
        private readonly Dictionary<Hospital, List<Clinic>> _hospitalToClinics = new Dictionary<Hospital, List<Clinic>>();

        private static ClinicAttachmentManager _instance;
        private static readonly object _lock = new object();

        public static ClinicAttachmentManager Instance
        {
            get
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new ClinicAttachmentManager();
                    }
                    return _instance;
                }
            }
        }

        private ClinicAttachmentManager() { }

        public bool Attach(Clinic clinic, Hospital hospital)
        {
            if (clinic == null || hospital == null)
            {
                throw new ArgumentNullException("Клиника или больница не могут быть null");
            }

            if (_clinicToHospital.ContainsKey(clinic) && _clinicToHospital[clinic] == hospital)
            {
                throw new InvalidOperationException($"Клиника '{clinic.Name}' уже прикреплена к '{hospital.Name}'");
            }

            if (_clinicToHospital.ContainsKey(clinic))
            {
                var currentHospital = _clinicToHospital[clinic];
                throw new InvalidOperationException(
                    $"Клиника '{clinic.Name}' уже прикреплена к другой больнице '{currentHospital.Name}'");
            }

            _clinicToHospital[clinic] = hospital;

            if (!_hospitalToClinics.ContainsKey(hospital))
                _hospitalToClinics[hospital] = new List<Clinic>();

            if (!_hospitalToClinics[hospital].Contains(clinic))
                _hospitalToClinics[hospital].Add(clinic);

            return true;
        }

        public bool Detach(Clinic clinic)
        {
            if (!_clinicToHospital.ContainsKey(clinic))
            {
                throw new InvalidOperationException($"Клиника '{clinic.Name}' не прикреплена ни к одной больнице");
            }

            var hospital = _clinicToHospital[clinic];

            _clinicToHospital.Remove(clinic);

            if (_hospitalToClinics.ContainsKey(hospital))
            {
                _hospitalToClinics[hospital].Remove(clinic);

                if (!_hospitalToClinics[hospital].Any())
                    _hospitalToClinics.Remove(hospital);
            }

            return true;
        }

        public Hospital GetHospitalForClinic(Clinic clinic)
        {
            if (_clinicToHospital.TryGetValue(clinic, out var hospital))
                return hospital;
            return null;
        }

        public List<Clinic> GetClinicsForHospital(Hospital hospital)
        {
            if (_hospitalToClinics.TryGetValue(hospital, out var clinics))
                return clinics;
            return new List<Clinic>();
        }

        public bool IsAttached(Clinic clinic) => _clinicToHospital.ContainsKey(clinic);

        public bool HasClinics(Hospital hospital) =>
            _hospitalToClinics.ContainsKey(hospital) && _hospitalToClinics[hospital].Any();

        public int GetClinicCount(Hospital hospital)
        {
            if (_hospitalToClinics.TryGetValue(hospital, out var clinics))
                return clinics.Count;
            return 0;
        }

        public void DetachAllFromHospital(Hospital hospital)
        {
            var clinics = GetClinicsForHospital(hospital).ToList();
            int count = clinics.Count;

            foreach (var clinic in clinics)
            {
                Detach(clinic);
            }
        }

        public void Transfer(Clinic clinic, Hospital newHospital)
        {
            if (!IsAttached(clinic))
            {
                Attach(clinic, newHospital);
                return;
            }

            var oldHospital = GetHospitalForClinic(clinic);
            Detach(clinic);
            Attach(clinic, newHospital);
        }
    }
}
