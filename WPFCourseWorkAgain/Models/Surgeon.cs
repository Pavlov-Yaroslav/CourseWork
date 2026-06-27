using WPFCourseWork.Enums;
using WPFCourseWork.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPFCourseWork.Models
{
    public class Surgeon : IStaff, IMedicalStaff, IOperatingStaff
    {
        public string Name { get; }
        public string Surname { get; }
        public string Patronymic { get; }
        public decimal Salary { get; private set; }
        public bool IsActive { get; set; }
        public List<IMedInstitution> Workplaces { get; }
        public string ID { get; }
        public int VacationDays { get; private set; }

        public MedicalSpecialization Specialization { get; }
        public AcademicDegree AcademicDegree { get; private set; }
        public AcademicTitle AcademicTitle { get; private set; }
        public string LicenseNumber { get; }

        public int CompletedOperations { get; private set; }
        public int FatalOperations { get; private set; }
        public decimal SuccessRate
        {
            get
            {
                if (CompletedOperations == 0) return 0;
                return Math.Round(((decimal)(CompletedOperations - FatalOperations) / CompletedOperations) * 100, 2);
            }
        }

        public Surgeon(string id, string surname, string name, string patronymic,
                      string licenseNumber, decimal initialSalary)
        {
            ID = id;
            Surname = surname;
            Name = name;
            Patronymic = patronymic;
            Specialization = MedicalSpecialization.Surgeon;
            LicenseNumber = licenseNumber;
            Salary = initialSalary;
            IsActive = true;
            Workplaces = new List<IMedInstitution>();
            VacationDays = 28;
            AcademicDegree = AcademicDegree.None;
            AcademicTitle = AcademicTitle.None;
            CompletedOperations = 0;
            FatalOperations = 0;
        }

        public void SetOpStats(int completed, int fatal)
        {
            if (completed < 0 || fatal < 0 || fatal > completed)
                throw new ArgumentException("Некорректные данные операций");

            CompletedOperations = completed;  // Устанавливаем, а не добавляем!
            FatalOperations = fatal;
        }

        public void UpdateSalary(decimal newSalary)
        {
            if (newSalary < 0)
                throw new ArgumentException("Зарплата не может быть отрицательной");
            Salary = newSalary;
        }

        public void UpdateVacationDays(int newVacationDays)
        {
            if (newVacationDays < 0)
                throw new ArgumentException("Дни отпуска не могут быть отрицательными");
            VacationDays = newVacationDays;
        }

        public void AddWorkplace(IMedInstitution institution)
        {
            if (institution == null)
                throw new ArgumentNullException(nameof(institution));

            if (!Workplaces.Contains(institution))
            {
                Workplaces.Add(institution);
            }
        }

        public void UpdateOpStats(int completed, int fatal)
        {
            if (completed < 0 || fatal < 0 || fatal > completed)
                throw new ArgumentException("Некорректные данные операций");

            CompletedOperations += completed;
            FatalOperations += fatal;
        }

        public bool CanCureDiagnosis(SpecializationDep specialization)
        {
            return specialization == SpecializationDep.SurgicalDep;
        }

        public void SetAcademicDegree(AcademicDegree degree)
        {
            AcademicDegree = degree;

            if (degree == AcademicDegree.DoctorOfMedicalSciences)
            {
                AcademicTitle = AcademicTitle.Professor;
            }
            else if (degree == AcademicDegree.CandidateOfMedicalSciences)
            {
                AcademicTitle = AcademicTitle.AssistantProfessor;
            }
            else
            {
                AcademicTitle = AcademicTitle.None;
            }
        }

        public void SetAcademicTitle(AcademicTitle title)
        {
            if (title == AcademicTitle.Professor &&
                AcademicDegree != AcademicDegree.DoctorOfMedicalSciences)
            {
                AcademicTitle = AcademicTitle.None;
                return;
            }

            if (title == AcademicTitle.AssistantProfessor &&
                AcademicDegree != AcademicDegree.CandidateOfMedicalSciences)
            {
                AcademicTitle = AcademicTitle.None;
                return;
            }

            AcademicTitle = title;
        }

        public void RemoveWorkplace(IMedInstitution institution)
        {
            Workplaces.Remove(institution);
        }

        public string GetOperationStats()
        {
            return $"Операций: {CompletedOperations}, Успешных: {SuccessRate}%";
        }

        public override string ToString()
        {
            string degree = AcademicDegree != AcademicDegree.None ? $"{AcademicDegree} " : "";
            string title = AcademicTitle != AcademicTitle.None ? $"{AcademicTitle} " : "";
            return $"{degree}{title}{Surname} {Name} {Patronymic} - {Specialization} (ID: {ID})";
        }

        public override bool Equals(object obj)
        {
            return obj is Surgeon surgeon && ID == surgeon.ID;
        }

        public override int GetHashCode()
        {
            return ID.GetHashCode();
        }
    }
}