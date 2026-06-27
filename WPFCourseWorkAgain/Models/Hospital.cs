using WPFCourseWork.Enums;
using WPFCourseWork.Interfaces;
using WPFCourseWork.Services;
using System;
using System.Collections.Generic;
using System.Linq;

namespace WPFCourseWork.Models
{
    public class Hospital : IMedInstitution, IMedInstitutClient
    {
        public string Name { get; private set; }
        public string Address { get; private set; }
        public string ID { get; private set; }
        public bool IsActive { get; set; }

        public List<Building> Buildings { get; private set; }
        public PatientManagementService PatientService { get; private set; }
        public StaffManagementService StaffService { get; private set; }

        public Hospital(string id, string name, string address)
        {
            ID = id;
            Name = name;
            Address = address;
            IsActive = true;
            Buildings = new List<Building>();
            PatientService = new PatientManagementService(this);
            StaffService = new StaffManagementService(this);
        }

        public void AddBuilding(Building building) => Buildings.Add(building);
        public void RemoveBuilding(Building building)
        {
            if (building != null && Buildings.Contains(building))
            {
                Buildings.Remove(building);
            }
        }

        public override string ToString() => $"{Name} (ID: {ID})\nАдрес: {Address}\nЗданий: {Buildings.Count}";
    }
}
