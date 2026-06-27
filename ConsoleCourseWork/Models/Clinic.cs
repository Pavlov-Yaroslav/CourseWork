using ConsoleCourceWork.Interfaces;
using ConsoleCourceWork.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleCourceWork.Models
{
    public class Clinic : IClinic, IMedInstitutClient
    {
        public string Name { get; }
        public string ID { get; }
        public string Address { get; }
        public bool IsActive { get; set; }
        public List<IStaff> MedicalStaff { get; private set; }

        private PatientAttachmentManager PatientManager => PatientAttachmentManager.Instance;

        public Clinic(string id, string name, string address)
        {
            ID = id;
            Name = name;
            Address = address;
            IsActive = true;
            MedicalStaff = new List<IStaff>();
        }

        public void AddStaff(IStaff staff)
        {
            if (staff == null) throw new ArgumentNullException(nameof(staff));
            if (!MedicalStaff.Contains(staff))
            {
                MedicalStaff.Add(staff);
            }
        }

        public void RemoveStaff(IStaff staff)
        {
            MedicalStaff.Remove(staff);
        }

        public int GetPatientCount() => PatientManager.GetPatientCount(this);

        public List<IPatient> GetRegisteredPatients() => PatientManager.GetPatientsForClinic(this);

        public bool IsPatientRegistered(IPatient patient) => PatientManager.IsAttached(patient);

        public bool CanProvideService(IPatient patient)
        {
            var attachedClinic = PatientManager.GetClinicForPatient(patient);

            if (attachedClinic == null)
            {
                return false;
            }

            if (attachedClinic != this)
            {
                return false;
            }

            return true;
        }

        public void ProvideSimpleService(IPatient patient, string serviceName)
        {
            if (!CanProvideService(patient))
            {
                throw new InvalidOperationException($"Услуга '{serviceName}' не может быть оказана!");
            }
        }

        public override string ToString()
        {
            return $"{Name} (ID: {ID})\n" +
                   $"Адрес: {Address}\n" +
                   $"Персонал: {MedicalStaff.Count} чел.\n" +
                   $"Пациентов: {GetPatientCount()} чел.";
        }
    }
}
