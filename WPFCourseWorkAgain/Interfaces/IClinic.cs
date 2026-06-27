using WPFCourseWork.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPFCourseWork.Interfaces
{
    public interface IClinic : IMedInstitution
    {
        int GetPatientCount();
        List<IPatient> GetRegisteredPatients();
        List<IStaff> MedicalStaff { get; }
        void AddStaff(IStaff staff);
        void RemoveStaff(IStaff staff);
        bool CanProvideService(IPatient patient);
        void ProvideSimpleService(IPatient patient, string serviceName);
    }
}

