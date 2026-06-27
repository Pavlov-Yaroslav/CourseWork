using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Xml.Serialization;
using WPFCourseWork.Models;
using WPFCourseWork.Interfaces;
using System.Windows;

// Services/XmlDataService.cs - ИСПРАВЛЕННЫЙ ВАРИАНТ
using WPFCourseWork.Enums;

namespace WPFCourseWork.Services
{
    public class XmlDataService
    {
        private string _dataFilePath;

        // Классы для сериализации (плоские структуры)
        [XmlRoot("MedicalData")]
        public class MedicalData
        {
            [XmlArray("Hospitals")]
            [XmlArrayItem("Hospital")]
            public List<HospitalData> Hospitals { get; set; } = new List<HospitalData>();

            [XmlArray("Buildings")]
            [XmlArrayItem("Building")]
            public List<BuildingData> Buildings { get; set; } = new List<BuildingData>();
        }

        public class HospitalData
        {
            public string ID { get; set; }
            public string Name { get; set; }
            public string Address { get; set; }
            public bool IsActive { get; set; }
            [XmlArray("BuildingRefs")]
            [XmlArrayItem("BuildingID")]
            public List<string> BuildingIDs { get; set; } = new List<string>();
        }

        public class BuildingData
        {
            public string ID { get; set; }
            public string Name { get; set; }
            public string Address { get; set; }
            public bool IsActive { get; set; }
            [XmlArray("Departments")]
            [XmlArrayItem("Department")]
            public List<DepartmentData> Departments { get; set; } = new List<DepartmentData>();
        }

        public class DepartmentData
        {
            public string ID { get; set; }
            public string Name { get; set; }
            public SpecializationDep Specialization { get; set; }
            public bool IsActive { get; set; }
            [XmlArray("Wards")]
            [XmlArrayItem("Ward")]
            public List<WardData> Wards { get; set; } = new List<WardData>();
        }

        public class WardData
        {
            public int WardNumber { get; set; }
            public int TotalBeds { get; set; }
            [XmlArray("BedOccupancy")]
            [XmlArrayItem("Bed")]
            public List<BedData> Beds { get; set; } = new List<BedData>();
        }

        public class BedData
        {
            public int Number { get; set; }
            public bool IsOccupied { get; set; }
        }

        public XmlDataService()
        {
            // Сохраняем в папку с программой
            string appPath = AppDomain.CurrentDomain.BaseDirectory;
            _dataFilePath = Path.Combine(appPath, "medical_data.xml");

            Console.WriteLine($"Путь к файлу данных: {_dataFilePath}");
        }

        public void SaveAll(List<Hospital> hospitals, List<Building> buildings)
        {
            try
            {
                var data = new MedicalData();

                // Сохраняем больницы
                foreach (var hospital in hospitals)
                {
                    var hospitalData = new HospitalData
                    {
                        ID = hospital.ID,
                        Name = hospital.Name,
                        Address = hospital.Address,
                        IsActive = hospital.IsActive,
                        BuildingIDs = hospital.Buildings.Select(b => b.ID).ToList()
                    };
                    data.Hospitals.Add(hospitalData);
                }

                // Сохраняем корпуса с отделами и палатами
                foreach (var building in buildings)
                {
                    var buildingData = new BuildingData
                    {
                        ID = building.ID,
                        Name = building.Name,
                        Address = building.Address,
                        IsActive = building.IsActive
                    };

                    // Сохраняем отделения
                    foreach (var dept in building.Departments)
                    {
                        var deptData = new DepartmentData
                        {
                            ID = dept.ID,
                            Name = dept.Name,
                            Specialization = dept.Specialization,
                            IsActive = dept.IsActive
                        };

                        // Сохраняем палаты
                        foreach (var ward in dept.GetWards())
                        {
                            var wardData = new WardData
                            {
                                WardNumber = ward.WardNumber,
                                TotalBeds = ward.TotalBeds
                            };

                            // Сохраняем занятость коек
                            foreach (var bed in ward.BedOccupancy)
                            {
                                wardData.Beds.Add(new BedData
                                {
                                    Number = bed.Key,
                                    IsOccupied = bed.Value
                                });
                            }

                            deptData.Wards.Add(wardData);
                        }

                        buildingData.Departments.Add(deptData);
                    }

                    data.Buildings.Add(buildingData);
                }

                var serializer = new XmlSerializer(typeof(MedicalData));
                using (var writer = new StreamWriter(_dataFilePath))
                {
                    serializer.Serialize(writer, data);
                }

                MessageBox.Show($"Данные сохранены в:\n{_dataFilePath}", "Успешно",
                              MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}\n\n{ex.StackTrace}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public (List<Hospital>, List<Building>) LoadAll()
        {
            if (!File.Exists(_dataFilePath))
            {
                MessageBox.Show("Файл данных не найден. Будет создана новая база.", "Информация",
                              MessageBoxButton.OK, MessageBoxImage.Information);
                return (new List<Hospital>(), new List<Building>());
            }

            try
            {
                var serializer = new XmlSerializer(typeof(MedicalData));
                using (var reader = new StreamReader(_dataFilePath))
                {
                    var data = (MedicalData)serializer.Deserialize(reader);

                    // Восстанавливаем корпуса
                    var buildings = new List<Building>();
                    foreach (var buildingData in data.Buildings)
                    {
                        var building = new Building(
                            buildingData.ID,
                            buildingData.Name,
                            buildingData.Address
                        );
                        building.IsActive = buildingData.IsActive;

                        // Восстанавливаем отделения
                        foreach (var deptData in buildingData.Departments)
                        {
                            var dept = new Department(
                                deptData.ID,
                                deptData.Name,
                                deptData.Specialization
                            );
                            dept.IsActive = deptData.IsActive;

                            // Восстанавливаем палаты
                            foreach (var wardData in deptData.Wards)
                            {
                                var ward = new Ward(wardData.WardNumber, wardData.TotalBeds);

                                // Восстанавливаем занятость коек
                                foreach (var bedData in wardData.Beds)
                                {
                                    if (bedData.Number >= 1 && bedData.Number <= wardData.TotalBeds)
                                    {
                                        if (bedData.IsOccupied)
                                        {
                                            ward.OccupyBed(bedData.Number);
                                        }
                                    }
                                }

                                dept.AddWard(ward);
                            }

                            building.AddDepartment(dept);
                        }

                        buildings.Add(building);
                    }

                    // Восстанавливаем больницы
                    var hospitals = new List<Hospital>();
                    foreach (var hospitalData in data.Hospitals)
                    {
                        var hospital = new Hospital(
                            hospitalData.ID,
                            hospitalData.Name,
                            hospitalData.Address
                        );
                        hospital.IsActive = hospitalData.IsActive;

                        // Восстанавливаем связи с корпусами
                        foreach (var buildingId in hospitalData.BuildingIDs)
                        {
                            var building = buildings.FirstOrDefault(b => b.ID == buildingId);
                            if (building != null)
                            {
                                hospital.AddBuilding(building);
                            }
                        }

                        hospitals.Add(hospital);
                    }

                    MessageBox.Show($"Загружено:\n{hospitals.Count} больниц\n{buildings.Count} корпусов",
                                  "Успешно", MessageBoxButton.OK, MessageBoxImage.Information);

                    return (hospitals, buildings);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}\n\nБудет создана новая база.", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
                return (new List<Hospital>(), new List<Building>());
            }
        }

        public void DeleteAll()
        {
            try
            {
                if (File.Exists(_dataFilePath))
                {
                    File.Delete(_dataFilePath);
                    MessageBox.Show("Файл данных удален", "Успешно",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}