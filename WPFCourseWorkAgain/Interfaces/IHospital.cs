using WPFCourseWork.Enums;
using WPFCourseWork.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPFCourseWork.Interfaces;

namespace WPFCourseWork.Interfaces
{
    public interface IHospital
    {
        List<Building> Buildings { get; }
        Dictionary<IPatient, PatientPlacement> PatientPlacements { get; }
        void AddBuilding(Building building);
        void RemoveBuilding(Building building);
        PatientPlacement AdmitPatient(IPatient patient, IDiagnosis diagnosis);
        bool DischargePatient(IPatient patient);
        bool DeletePatient(IPatient patient);
        List<PatientPlacement> GetActivePlacements();
        List<PatientPlacement> GetDischargedPatients();
    }
}
