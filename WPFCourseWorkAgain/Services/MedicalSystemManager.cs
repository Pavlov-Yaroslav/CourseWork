using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Services/MedicalSystemManager.cs - ИСПРАВЛЕННЫЙ ДЛЯ C# 7.3
using WPFCourseWork.Models;
using WPFCourseWork.Enums;

namespace WPFCourseWork.Services
{
    public class MedicalSystemManager
    {
        private static MedicalSystemManager _instance;
        private static readonly object _lock = new object();

        public static MedicalSystemManager Instance
        {
            get
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new MedicalSystemManager();
                    }
                    return _instance;
                }
            }
        }

        public XmlDataService DataService { get; private set; }
        public List<Hospital> Hospitals { get; private set; }
        public List<Building> Buildings { get; private set; }
        public List<Clinic> Clinics { get; private set; }
        public List<Laboratory> Laboratories { get; private set; }

        private MedicalSystemManager()
        {
            DataService = new XmlDataService();
            Hospitals = new List<Hospital>();
            Buildings = new List<Building>();
            Clinics = new List<Clinic>();
            Laboratories = new List<Laboratory>();
        }

        public void AddClinic(Clinic clinic)
        {
            if (!Clinics.Any(c => c.ID == clinic.ID))
            {
                Clinics.Add(clinic);
            }
        }

        public void AddLaboratory(Laboratory laboratory)
        {
            if (!Laboratories.Any(l => l.ID == laboratory.ID))
            {
                Laboratories.Add(laboratory);
            }
        }

        public List<Clinic> GetClinics()
        {
            return Clinics;
        }

        public List<Laboratory> GetLaboratories()
        {
            return Laboratories;
        }

        public void LoadData()
        {
            try
            {
                var (hospitals, buildings) = DataService.LoadAll();
                Hospitals = hospitals ?? new List<Hospital>();
                Buildings = buildings ?? new List<Building>();

                // Попробуем загрузить клиники и лаборатории
                LoadClinicsAndLaboratories();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки данных: {ex.Message}");
                Hospitals = new List<Hospital>();
                Buildings = new List<Building>();
                Clinics = new List<Clinic>();
                Laboratories = new List<Laboratory>();
            }
        }

        private void LoadClinicsAndLaboratories()
        {
            try
            {
                // Если файл существует, попробуем загрузить клиники и лаборатории
                if (System.IO.File.Exists("medical_data.xml"))
                {
                    // Пока создадим тестовые данные, если их нет
                    if (!Clinics.Any())
                    {
                        CreateTestClinics();
                    }

                    if (!Laboratories.Any())
                    {
                        CreateTestLaboratories();
                    }
                }
                else
                {
                    // Если файла нет, создаем тестовые данные
                    CreateTestClinics();
                    CreateTestLaboratories();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки клиник/лабораторий: {ex.Message}");
                // Создаем тестовые данные при ошибке
                CreateTestClinics();
                CreateTestLaboratories();
            }
        }

        private void CreateTestClinics()
        {
            Clinics = new List<Clinic>
        {
            new Clinic("CLIN001", "Городская поликлиника №1", "ул. Центральная, 15"),
            new Clinic("CLIN002", "Детская поликлиника", "ул. Малышева, 25"),
            new Clinic("CLIN003", "Стоматологическая поликлиника", "ул. Зубная, 8"),
            new Clinic("CLIN004", "Женская консультация", "ул. Материнская, 12")
        };
        }

        private void CreateTestLaboratories()
        {
            Laboratories = new List<Laboratory>
        {
            new Laboratory("LAB001", "Клиническая лаборатория", "ул. Аналитическая, 5", LabProfileType.Clinical),
            new Laboratory("LAB002", "Биохимическая лаборатория", "ул. Исследовательская, 15", LabProfileType.Biochemical),
            new Laboratory("LAB003", "Иммунологическая лаборатория", "ул. Защитная, 3", LabProfileType.Immunological)
        };
        }


        public void SaveData()
        {
            DataService.SaveAll(Hospitals, Buildings);
            // TODO: Добавить сохранение клиник и лабораторий
        }

        public void DeleteAllData()
        {
            DataService.DeleteAll();
            Hospitals.Clear();
            Buildings.Clear();
            Clinics.Clear();
            Laboratories.Clear();
        }

        public void AddHospital(Hospital hospital)
        {
            if (!Hospitals.Any(h => h.ID == hospital.ID))
            {
                Hospitals.Add(hospital);
            }
        }

        public void AddBuilding(Building building)
        {
            if (!Buildings.Any(b => b.ID == building.ID))
            {
                Buildings.Add(building);
            }
        }

        public void AttachBuildingToHospital(string buildingId, string hospitalId)
        {
            var building = Buildings.FirstOrDefault(b => b.ID == buildingId);
            var hospital = Hospitals.FirstOrDefault(h => h.ID == hospitalId);

            if (building == null || hospital == null)
                return;

            // Открепляем от всех больниц
            foreach (var h in Hospitals)
            {
                if (h.Buildings.Contains(building))
                {
                    h.RemoveBuilding(building);
                }
            }

            // Прикрепляем к новой
            hospital.AddBuilding(building);
        }

        public Hospital FindHospitalById(string id)
        {
            return Hospitals.FirstOrDefault(h => h.ID == id);
        }

        public Building FindBuildingById(string id)
        {
            return Buildings.FirstOrDefault(b => b.ID == id);
        }

        public List<Building> GetBuildingsForHospital(Hospital hospital)
        {
            if (hospital == null)
                return new List<Building>();

            return hospital.Buildings.ToList();
        }

        public int GetTotalDepartments()
        {
            return Buildings.Sum(b => b.Departments.Count);
        }

        public int GetTotalWards()
        {
            return Buildings.Sum(b =>
                b.Departments.Sum(d => d.GetWards().Count));
        }

        public int GetTotalBeds()
        {
            return Buildings.Sum(b =>
                b.Departments.Sum(d => d.GetWards().Sum(w => w.TotalBeds)));
        }

        public int GetOccupiedBeds()
        {
            return Buildings.Sum(b =>
                b.Departments.Sum(d =>
                    d.GetWards().Sum(w =>
                        w.BedOccupancy.Count(bed => bed.Value))));
        }

        public void CreateTestData()
        {
            try
            {
                Hospitals.Clear();
                Buildings.Clear();
                Clinics.Clear();
                Laboratories.Clear();

                // Создаем больницу
                var hospital = new Hospital("HOSP001", "Городская клиническая больница №1", "ул. Медицинская, 1");
                Hospitals.Add(hospital);

                // Создаем корпуса
                var mainBuilding = new Building("BLD001", "Главный корпус", "ул. Медицинская, 1");
                var surgicalBuilding = new Building("BLD002", "Хирургический корпус", "ул. Медицинская, 1а");
                var therapyBuilding = new Building("BLD003", "Терапевтический корпус", "ул. Медицинская, 1б");

                // Добавляем отделения и палаты в корпуса
                CreateTestDepartmentsForBuilding(mainBuilding);
                CreateTestDepartmentsForBuilding(surgicalBuilding);
                CreateTestDepartmentsForBuilding(therapyBuilding);

                Buildings.Add(mainBuilding);
                Buildings.Add(surgicalBuilding);
                Buildings.Add(therapyBuilding);

                // Привязываем корпуса к больнице
                hospital.AddBuilding(mainBuilding);
                hospital.AddBuilding(surgicalBuilding);
                hospital.AddBuilding(therapyBuilding);

                // СОЗДАЕМ КЛИНИКИ
                var clinic1 = new Clinic("CLIN001", "Поликлиника №1", "ул. Здоровья, 10");
                var clinic2 = new Clinic("CLIN002", "Детская поликлиника", "ул. Малышева, 25");
                Clinics.Add(clinic1);
                Clinics.Add(clinic2);

                // СОЗДАЕМ ЛАБОРАТОРИИ
                var lab1 = new Laboratory("LAB001", "Клиническая лаборатория", "ул. Аналитическая, 5", LabProfileType.Clinical);
                var lab2 = new Laboratory("LAB002", "Биохимическая лаборатория", "ул. Исследовательская, 15", LabProfileType.Biochemical);
                Laboratories.Add(lab1);
                Laboratories.Add(lab2);
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка создания тестовых данных: {ex.Message}", ex);
            }
        }

        private void CreateTestDepartmentsForBuilding(Building building)
        {
            // Создаем отделения в зависимости от типа корпуса
            if (building.Name.Contains("Хирургический"))
            {
                var surgeryDept = new Department("DEPT001", "Хирургическое отделение", SpecializationDep.SurgicalDep);
                AddTestWardsToDepartment(surgeryDept, 3, 6); // 3 палаты по 6 коек
                building.AddDepartment(surgeryDept);

                var traumaDept = new Department("DEPT002", "Травматологическое отделение", SpecializationDep.SurgicalDep);
                AddTestWardsToDepartment(traumaDept, 2, 4); // 2 палаты по 4 койки
                building.AddDepartment(traumaDept);
            }
            else if (building.Name.Contains("Терапевтический"))
            {
                var therapyDept = new Department("DEPT003", "Терапевтическое отделение", SpecializationDep.GeneralMedicineDep);
                AddTestWardsToDepartment(therapyDept, 5, 4); // 5 палат по 4 койки
                building.AddDepartment(therapyDept);

                var cardioDept = new Department("DEPT004", "Кардиологическое отделение", SpecializationDep.CardiologyDep);
                AddTestWardsToDepartment(cardioDept, 3, 3); // 3 палаты по 3 койки
                building.AddDepartment(cardioDept);
            }
            else // Главный корпус
            {
                var receptionDept = new Department("DEPT005", "Приемное отделение", SpecializationDep.GeneralMedicineDep);
                AddTestWardsToDepartment(receptionDept, 2, 2);
                building.AddDepartment(receptionDept);

                var diagnosticDept = new Department("DEPT006", "Диагностическое отделение", SpecializationDep.XrayDep);
                AddTestWardsToDepartment(diagnosticDept, 1, 1);
                building.AddDepartment(diagnosticDept);
            }
        }

        private void AddTestWardsToDepartment(Department department, int wardCount, int bedsPerWard)
        {
            for (int i = 1; i <= wardCount; i++)
            {
                var ward = new Ward(i, bedsPerWard);
                department.AddWard(ward);
            }
        }
    }
}