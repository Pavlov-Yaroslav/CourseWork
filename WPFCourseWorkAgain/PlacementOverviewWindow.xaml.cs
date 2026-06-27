using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using WPFCourseWork.Models;
using WPFCourseWork.Services;
using WPFCourseWork.Enums;
using WPFCourseWork.Interfaces;

namespace WPFCourseWorkAgain
{
    public partial class PlacementOverviewWindow : Window
    {
        private MedicalSystemManager _manager;
        private PatientAttachmentManager _patientManager;
        private DispatcherTimer _updateTimer;

        public PlacementOverviewWindow()
        {
            InitializeComponent();
            InitializeSystem();
            SetupAutoRefresh();
        }

        private void InitializeSystem()
        {
            try
            {
                _manager = MedicalSystemManager.Instance;
                _patientManager = PatientAttachmentManager.Instance;
                LoadAllData();
                StatusText.Text = "Данные загружены";
                LastUpdateTime.Text = DateTime.Now.ToString("HH:mm");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SetupAutoRefresh()
        {
            // Автообновление каждые 30 секунд
            _updateTimer = new DispatcherTimer();
            _updateTimer.Interval = TimeSpan.FromSeconds(30);
            _updateTimer.Tick += (s, e) => RefreshData();
            _updateTimer.Start();
        }

        private void LoadAllData()
        {
            try
            {
                // Загрузка статистики
                UpdateStatistics();

                // Загрузка быстрых действий
                LoadQuickActionData();

                // Создание вкладок
                CreateTabs();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private void RefreshData()
        {
            try
            {
                UpdateStatistics();
                RefreshTabs();
                LastUpdateTime.Text = DateTime.Now.ToString("HH:mm");
                StatusText.Text = "Данные обновлены автоматически";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка обновления: {ex.Message}");
            }
        }

        private void UpdateStatistics()
        {
            try
            {
                // Больницы
                int hospitalCount = _manager.Hospitals?.Count ?? 0;
                HospitalCount.Text = hospitalCount.ToString();

                // Койки
                int totalBeds = 0;
                int occupiedBeds = 0;

                foreach (var hospital in _manager.Hospitals)
                {
                    foreach (var building in hospital.Buildings)
                    {
                        foreach (var dept in building.Departments)
                        {
                            foreach (var ward in dept.GetWards())
                            {
                                totalBeds += ward.TotalBeds;
                                occupiedBeds += ward.BedOccupancy.Count(b => b.Value);
                            }
                        }
                    }
                }

                HospitalBedsCount.Text = $"Койки: {occupiedBeds}/{totalBeds}";

                // Пациенты в больницах
                int hospitalized = 0;
                foreach (var hospital in _manager.Hospitals)
                {
                    hospitalized += hospital.PatientService?.GetActivePlacements()?.Count ?? 0;
                }
                HospitalizedCount.Text = hospitalized.ToString();

                // Пациенты в клиниках
                int clinicPatients = 0;
                var clinics = _manager.GetClinics();
                if (clinics != null)
                {
                    foreach (var clinic in clinics)
                    {
                        clinicPatients += _patientManager?.GetPatientsForClinic(clinic)?.Count ?? 0;
                    }
                }
                ClinicPatientsCount.Text = clinicPatients.ToString();

                // Общее количество пациентов
                int totalPatients = hospitalized + clinicPatients;
                PatientCount.Text = totalPatients.ToString();

                // Персонал
                int totalStaff = 0;
                int activeStaff = 0;

                // Больницы
                foreach (var hospital in _manager.Hospitals)
                {
                    var placements = hospital.StaffService?.GetActiveStaff();
                    if (placements != null)
                    {
                        totalStaff += placements.Count;
                        activeStaff += placements.Count(p => p.Staff.IsActive);
                    }
                }

                // Клиники
                if (clinics != null)
                {
                    foreach (var clinic in clinics)
                    {
                        totalStaff += clinic.MedicalStaff?.Count ?? 0;
                        activeStaff += clinic.MedicalStaff?.Count(s => s.IsActive) ?? 0;
                    }
                }

                // Лаборатории
                var labs = _manager.GetLaboratories();
                if (labs != null)
                {
                    foreach (var lab in labs)
                    {
                        totalStaff += lab.Staff?.Count ?? 0;
                        activeStaff += lab.Staff?.Count(s => s.IsActive) ?? 0;
                    }
                }

                StaffCount.Text = totalStaff.ToString();
                ActiveStaffCount.Text = $"Активных: {activeStaff}";

                // Клиники
                int clinicCount = clinics?.Count ?? 0;
                ClinicCount.Text = clinicCount.ToString();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка обновления статистики: {ex.Message}");
            }
        }

        private void LoadQuickActionData()
        {
            try
            {
                // Очистка
                QuickPatientCombo.Items.Clear();
                QuickPatientClinicCombo.Items.Clear();
                QuickStaffCombo.Items.Clear();
                QuickHospitalCombo.Items.Clear();
                QuickClinicCombo.Items.Clear();
                QuickDepartmentCombo.Items.Clear();

                // Загрузка пациентов (тестовые данные)
                LoadTestPatients();

                // Больницы
                foreach (var hospital in _manager.Hospitals)
                {
                    QuickHospitalCombo.Items.Add(new ComboBoxItem
                    {
                        Content = hospital.Name,
                        Tag = hospital
                    });
                }

                if (QuickHospitalCombo.Items.Count > 0)
                    QuickHospitalCombo.SelectedIndex = 0;

                // Клиники
                var clinics = _manager.GetClinics();
                if (clinics != null)
                {
                    foreach (var clinic in clinics)
                    {
                        QuickClinicCombo.Items.Add(new ComboBoxItem
                        {
                            Content = clinic.Name,
                            Tag = clinic
                        });
                    }
                }

                if (QuickClinicCombo.Items.Count > 0)
                    QuickClinicCombo.SelectedIndex = 0;

                // Персонал
                LoadStaffForQuickActions();

                // Отделения
                LoadDepartmentsForQuickActions();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки данных для быстрых действий: {ex.Message}");
            }
        }

        private void LoadTestPatients()
        {
            // Тестовые пациенты
            var testPatients = new List<Patient>
            {
                new Patient("PAT001", "Иванов", "Иван", "Иванович",
                           new DateTime(1980, 5, 15), "INS001"),
                new Patient("PAT002", "Петрова", "Мария", "Сергеевна",
                           new DateTime(1990, 8, 22), "INS002"),
                new Patient("PAT003", "Сидоров", "Алексей", "Петрович",
                           new DateTime(1975, 3, 10), "INS003")
            };

            foreach (var patient in testPatients)
            {
                QuickPatientCombo.Items.Add(new ComboBoxItem
                {
                    Content = $"{patient.Surname} {patient.Name}",
                    Tag = patient
                });

                QuickPatientClinicCombo.Items.Add(new ComboBoxItem
                {
                    Content = $"{patient.Surname} {patient.Name}",
                    Tag = patient
                });
            }

            if (QuickPatientCombo.Items.Count > 0)
            {
                QuickPatientCombo.SelectedIndex = 0;
                QuickPatientClinicCombo.SelectedIndex = 0;
            }
        }

        private void LoadStaffForQuickActions()
        {
            try
            {
                // Собираем весь персонал
                var allStaff = new List<IStaff>();

                // Из больниц
                foreach (var hospital in _manager.Hospitals)
                {
                    var placements = hospital.StaffService?.GetActiveStaff();
                    if (placements != null)
                    {
                        allStaff.AddRange(placements.Select(p => p.Staff));
                    }
                }

                // Из клиник
                var clinics = _manager.GetClinics();
                if (clinics != null)
                {
                    foreach (var clinic in clinics)
                    {
                        allStaff.AddRange(clinic.MedicalStaff ?? new List<IStaff>());
                    }
                }

                // Из лабораторий
                var labs = _manager.GetLaboratories();
                if (labs != null)
                {
                    foreach (var lab in labs)
                    {
                        allStaff.AddRange(lab.Staff ?? new List<IStaff>());
                    }
                }

                foreach (var staff in allStaff.Distinct())
                {
                    QuickStaffCombo.Items.Add(new ComboBoxItem
                    {
                        Content = $"{staff.Surname} {staff.Name} ({GetStaffPosition(staff)})",
                        Tag = staff
                    });
                }

                if (QuickStaffCombo.Items.Count > 0)
                    QuickStaffCombo.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки персонала: {ex.Message}");
            }
        }

        private void LoadDepartmentsForQuickActions()
        {
            try
            {
                // Собираем все отделения из всех больниц
                foreach (var hospital in _manager.Hospitals)
                {
                    foreach (var building in hospital.Buildings)
                    {
                        foreach (var dept in building.Departments)
                        {
                            QuickDepartmentCombo.Items.Add(new ComboBoxItem
                            {
                                Content = $"{dept.Name} ({hospital.Name})",
                                Tag = new { Department = dept, Hospital = hospital }
                            });
                        }
                    }
                }

                if (QuickDepartmentCombo.Items.Count > 0)
                    QuickDepartmentCombo.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки отделений: {ex.Message}");
            }
        }

        private string GetStaffPosition(IStaff staff)
        {
            if (staff is IMedicalStaff medicalStaff)
                return medicalStaff.Specialization.ToString();
            if (staff is ISupportStaff supportStaff)
                return supportStaff.Specialization.ToString();
            if (staff is LaboratoryAssistant)
                return "Лаборант";
            if (staff is Radiologist)
                return "Радиолог";
            return "Сотрудник";
        }

        private void CreateTabs()
        {
            try
            {
                MainTabControl.Items.Clear();

                // Вкладка 1: Больницы
                var hospitalsTab = CreateTabItem("🏥 Больницы", CreateHospitalsContent());
                MainTabControl.Items.Add(hospitalsTab);

                // Вкладка 2: Клиники
                var clinics = _manager.GetClinics();
                var clinicsTab = CreateTabItem("🏢 Клиники", CreateClinicsContent());
                MainTabControl.Items.Add(clinicsTab);

                // Вкладка 3: Лаборатории
                var labs = _manager.GetLaboratories();
                var labsTab = CreateTabItem("🧪 Лаборатории", CreateLaboratoriesContent());
                MainTabControl.Items.Add(labsTab);

                // Выбираем первую вкладку
                if (MainTabControl.Items.Count > 0)
                    MainTabControl.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка создания вкладок: {ex.Message}");
            }
        }

        private void RefreshTabs()
        {
            // Обновляем содержимое текущей вкладки
            if (MainTabControl.SelectedItem is TabItem selectedTab)
            {
                var header = (selectedTab.Header as StackPanel)?.Children
                    .OfType<TextBlock>()
                    .FirstOrDefault(tb => !tb.Text.Contains("🏥") &&
                                          !tb.Text.Contains("🏢") &&
                                          !tb.Text.Contains("🧪"));

                if (header != null)
                {
                    if (header.Text.Contains("Больницы"))
                        selectedTab.Content = CreateHospitalsContent();
                    else if (header.Text.Contains("Клиники"))
                        selectedTab.Content = CreateClinicsContent();
                    else if (header.Text.Contains("Лаборатории"))
                        selectedTab.Content = CreateLaboratoriesContent();
                }
            }
        }

        private TabItem CreateTabItem(string title, UIElement content)
        {
            var headerPanel = new StackPanel { Orientation = Orientation.Horizontal };
            headerPanel.Children.Add(new TextBlock
            {
                Text = GetIconForTitle(title),
                Margin = new Thickness(0, 0, 5, 0)
            });
            headerPanel.Children.Add(new TextBlock { Text = title });

            return new TabItem
            {
                Header = headerPanel,
                Content = content
            };
        }

        private string GetIconForTitle(string title)
        {
            if (title.Contains("Больницы")) return "🏥";
            if (title.Contains("Клиники")) return "🏢";
            if (title.Contains("Лаборатории")) return "🧪";
            return "📄";
        }

        private ScrollViewer CreateHospitalsContent()
        {
            var stackPanel = new StackPanel { Margin = new Thickness(10) };

            if (!_manager.Hospitals.Any())
            {
                stackPanel.Children.Add(new TextBlock
                {
                    Text = "Больницы не найдены",
                    FontStyle = FontStyles.Italic,
                    Foreground = Brushes.Gray,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Margin = new Thickness(0, 50, 0, 0)
                });
            }
            else
            {
                foreach (var hospital in _manager.Hospitals)
                {
                    var hospitalCard = CreateHospitalCard(hospital);
                    stackPanel.Children.Add(hospitalCard);
                }
            }

            return new ScrollViewer
            {
                Content = stackPanel,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto
            };
        }

        private Border CreateHospitalCard(Hospital hospital)
        {
            var card = new Border
            {
                Style = (Style)FindResource("CardStyle"),
                Margin = new Thickness(0, 0, 0, 20)
            };

            var content = new StackPanel();

            // Заголовок больницы
            var header = new TextBlock
            {
                Text = $"🏥 {hospital.Name}",
                Style = (Style)FindResource("HeaderStyle")
            };
            content.Children.Add(header);

            // Адрес
            content.Children.Add(new TextBlock
            {
                Text = $"📍 Адрес: {hospital.Address}",
                Margin = new Thickness(0, 0, 0, 5)
            });

            // Статистика больницы
            var statsPanel = new StackPanel { Orientation = Orientation.Horizontal };
            statsPanel.Children.Add(new TextBlock
            {
                Text = $"🏢 Корпусов: {hospital.Buildings.Count}",
                Margin = new Thickness(0, 0, 15, 0)
            });

            // Подсчет отделений и коек
            int deptCount = hospital.Buildings.Sum(b => b.Departments.Count);
            int bedCount = hospital.Buildings.Sum(b =>
                b.Departments.Sum(d => d.GetWards().Sum(w => w.TotalBeds)));

            statsPanel.Children.Add(new TextBlock
            {
                Text = $"🏥 Отделений: {deptCount}"
            });

            content.Children.Add(statsPanel);

            // Корпуса
            if (hospital.Buildings.Any())
            {
                var buildingsHeader = new TextBlock
                {
                    Text = "🏢 Корпуса:",
                    Style = (Style)FindResource("SubHeaderStyle"),
                    Margin = new Thickness(0, 15, 0, 10)
                };
                content.Children.Add(buildingsHeader);

                foreach (var building in hospital.Buildings)
                {
                    var buildingPanel = CreateBuildingPanel(building, hospital);
                    content.Children.Add(buildingPanel);
                }
            }

            // Персонал больницы
            var staffPanel = CreateHospitalStaffPanel(hospital);
            if (staffPanel != null)
                content.Children.Add(staffPanel);

            card.Child = content;
            return card;
        }

        private Border CreateBuildingPanel(Building building, Hospital hospital)
        {
            // Используем Border для отступов и фона
            var border = new Border
            {
                Margin = new Thickness(10, 5, 0, 10),
                Background = Brushes.AliceBlue,
                Padding = new Thickness(10)
            };

            var panel = new StackPanel();

            var buildingHeader = new TextBlock
            {
                Text = $"🏢 {building.Name}",
                FontWeight = FontWeights.SemiBold,
                Margin = new Thickness(0, 0, 0, 5)
            };
            panel.Children.Add(buildingHeader);

            // Адрес корпуса
            if (!string.IsNullOrEmpty(building.Address))
            {
                panel.Children.Add(new TextBlock
                {
                    Text = $"📍 {building.Address}",
                    FontSize = 12,
                    Margin = new Thickness(0, 0, 0, 5),
                    Foreground = Brushes.DarkSlateGray
                });
            }

            // Отделения
            if (building.Departments.Any())
            {
                foreach (var department in building.Departments)
                {
                    var deptPanel = CreateDepartmentPanel(department, hospital);
                    panel.Children.Add(deptPanel);
                }
            }
            else
            {
                panel.Children.Add(new TextBlock
                {
                    Text = "Нет отделений",
                    FontStyle = FontStyles.Italic,
                    Foreground = Brushes.Gray,
                    Margin = new Thickness(5, 5, 0, 0)
                });
            }

            border.Child = panel;
            return border;
        }

        private Border CreateDepartmentPanel(IDepartment department, Hospital hospital)
        {
            var border = new Border
            {
                Margin = new Thickness(10, 5, 0, 5),
                Background = Brushes.Lavender,
                Padding = new Thickness(8)
            };

            var panel = new StackPanel();

            var deptHeader = new TextBlock
            {
                Text = $"🏥 {department.Name} ({department.Specialization})",
                FontWeight = FontWeights.SemiBold,
                Margin = new Thickness(0, 0, 0, 3)
            };
            panel.Children.Add(deptHeader);

            // Палаты
            var wards = department.GetWards();
            if (wards != null && wards.Any())
            {
                int totalBeds = wards.Sum(w => w.TotalBeds);
                int occupiedBeds = wards.Sum(w => w.BedOccupancy.Count(b => b.Value));

                panel.Children.Add(new TextBlock
                {
                    Text = $"🛏️ Всего палат: {wards.Count}, Койки: {occupiedBeds}/{totalBeds}",
                    FontSize = 12,
                    Margin = new Thickness(5, 0, 0, 5),
                    Foreground = Brushes.DarkSlateGray
                });

                // Детали по палатам
                foreach (var ward in wards)
                {
                    var wardPanel = CreateWardPanel(ward, hospital);
                    panel.Children.Add(wardPanel);
                }
            }
            else
            {
                panel.Children.Add(new TextBlock
                {
                    Text = "Нет палат",
                    FontStyle = FontStyles.Italic,
                    Foreground = Brushes.Gray,
                    Margin = new Thickness(5, 2, 0, 0)
                });
            }

            border.Child = panel;
            return border;
        }

        private Border CreateWardPanel(IWard ward, Hospital hospital)
        {
            var border = new Border
            {
                Margin = new Thickness(15, 3, 0, 3),
                Background = Brushes.White,
                Padding = new Thickness(8),
                BorderBrush = Brushes.LightGray,
                BorderThickness = new Thickness(1)
            };

            var panel = new StackPanel();

            var occupiedBeds = ward.BedOccupancy.Count(b => b.Value);
            var wardInfo = new TextBlock
            {
                Text = $"🛏️ Палата {ward.WardNumber}: {occupiedBeds}/{ward.TotalBeds} коек занято",
                FontSize = 13,
                Margin = new Thickness(0, 0, 0, 3)
            };
            panel.Children.Add(wardInfo);

            // Пациенты в палате
            var patients = hospital.PatientService?.GetActivePlacements()
                ?.Where(p => p.Ward == ward)
                .ToList();

            if (patients != null && patients.Any())
            {
                foreach (var placement in patients)
                {
                    var patientInfo = new TextBlock
                    {
                        Text = $"  🛏️{placement.BedNumber}: {placement.Patient.Surname} {placement.Patient.Name} " +
                               $"(Врач: {placement.AttendingDoctor?.Surname ?? "Не назначен"})",
                        Margin = new Thickness(10, 2, 0, 2),
                        FontSize = 12
                    };
                    panel.Children.Add(patientInfo);
                }
            }
            else
            {
                panel.Children.Add(new TextBlock
                {
                    Text = "  Нет пациентов",
                    FontStyle = FontStyles.Italic,
                    Foreground = Brushes.Gray,
                    Margin = new Thickness(10, 2, 0, 2),
                    FontSize = 12
                });
            }

            border.Child = panel;
            return border;
        }

        private Border CreateHospitalStaffPanel(Hospital hospital)
        {
            var staffList = hospital.StaffService?.GetActiveStaff();
            if (staffList == null || !staffList.Any())
                return null;

            var border = new Border
            {
                Margin = new Thickness(0, 10, 0, 0),
                Background = Brushes.Honeydew,
                Padding = new Thickness(10)
            };

            var panel = new StackPanel();

            var header = new TextBlock
            {
                Text = $"👨‍⚕️ Персонал больницы ({staffList.Count}):",
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 0, 0, 5)
            };
            panel.Children.Add(header);

            foreach (var placement in staffList)
            {
                var staffInfo = new TextBlock
                {
                    Text = $"• {placement.Staff.Surname} {placement.Staff.Name} " +
                           $"{GetStaffPosition(placement.Staff)} → " +
                           $"{placement.Department?.Name ?? "Не назначен"}",
                    Margin = new Thickness(5, 1, 0, 1),
                    FontSize = 12
                };
                panel.Children.Add(staffInfo);
            }

            border.Child = panel;
            return border;
        }

        private ScrollViewer CreateClinicsContent()
        {
            var stackPanel = new StackPanel { Margin = new Thickness(10) };
            var clinics = _manager.GetClinics();

            if (clinics == null || !clinics.Any())
            {
                stackPanel.Children.Add(new TextBlock
                {
                    Text = "Клиники не найдены",
                    FontStyle = FontStyles.Italic,
                    Foreground = Brushes.Gray,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Margin = new Thickness(0, 50, 0, 0)
                });
            }
            else
            {
                foreach (var clinic in clinics)
                {
                    var clinicCard = CreateClinicCard(clinic);
                    stackPanel.Children.Add(clinicCard);
                }
            }

            return new ScrollViewer
            {
                Content = stackPanel,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto
            };
        }

        private Border CreateClinicCard(Clinic clinic)
        {
            var card = new Border
            {
                Style = (Style)FindResource("CardStyle"),
                Margin = new Thickness(0, 0, 0, 20)
            };

            var content = new StackPanel();

            // Заголовок клиники
            var header = new TextBlock
            {
                Text = $"🏢 {clinic.Name}",
                Style = (Style)FindResource("HeaderStyle")
            };
            content.Children.Add(header);

            // Адрес
            content.Children.Add(new TextBlock
            {
                Text = $"📍 Адрес: {clinic.Address}",
                Margin = new Thickness(0, 0, 0, 10)
            });

            // Прикрепленные пациенты
            var patients = _patientManager?.GetPatientsForClinic(clinic);
            int patientCount = patients?.Count ?? 0;

            var patientsPanel = new Border
            {
                Style = (Style)FindResource("PatientPanelStyle"),
                Margin = new Thickness(0, 10, 0, 10)
            };

            var patientsContent = new StackPanel();

            var patientsHeader = new TextBlock
            {
                Text = $"👤 Прикрепленные пациенты ({patientCount}):",
                FontWeight = FontWeights.SemiBold,
                Margin = new Thickness(0, 0, 0, 5)
            };
            patientsContent.Children.Add(patientsHeader);

            if (patients != null && patients.Any())
            {
                foreach (var patient in patients.Take(5)) // Показываем первых 5
                {
                    patientsContent.Children.Add(new TextBlock
                    {
                        Text = $"• {patient.Surname} {patient.Name} {patient.Patronymic}",
                        Margin = new Thickness(5, 1, 0, 1),
                        FontSize = 12
                    });
                }

                if (patients.Count > 5)
                {
                    patientsContent.Children.Add(new TextBlock
                    {
                        Text = $"... и еще {patients.Count - 5} пациентов",
                        FontStyle = FontStyles.Italic,
                        Foreground = Brushes.Gray,
                        Margin = new Thickness(5, 5, 0, 0)
                    });
                }
            }
            else
            {
                patientsContent.Children.Add(new TextBlock
                {
                    Text = "Нет прикрепленных пациентов",
                    FontStyle = FontStyles.Italic,
                    Foreground = Brushes.Gray
                });
            }

            patientsPanel.Child = patientsContent;
            content.Children.Add(patientsPanel);

            // Персонал клиники
            if (clinic.MedicalStaff != null && clinic.MedicalStaff.Any())
            {
                var staffPanel = new Border
                {
                    Style = (Style)FindResource("StaffPanelStyle"),
                    Margin = new Thickness(0, 0, 0, 10)
                };

                var staffContent = new StackPanel();

                var staffHeader = new TextBlock
                {
                    Text = $"👨‍⚕️ Персонал ({clinic.MedicalStaff.Count}):",
                    FontWeight = FontWeights.SemiBold,
                    Margin = new Thickness(0, 0, 0, 5)
                };
                staffContent.Children.Add(staffHeader);

                foreach (var staff in clinic.MedicalStaff)
                {
                    staffContent.Children.Add(new TextBlock
                    {
                        Text = $"• {staff.Surname} {staff.Name} {GetStaffPosition(staff)}",
                        Margin = new Thickness(5, 1, 0, 1),
                        FontSize = 12
                    });
                }

                staffPanel.Child = staffContent;
                content.Children.Add(staffPanel);
            }

            card.Child = content;
            return card;
        }

        private ScrollViewer CreateLaboratoriesContent()
        {
            var stackPanel = new StackPanel { Margin = new Thickness(10) };
            var labs = _manager.GetLaboratories();

            if (labs == null || !labs.Any())
            {
                stackPanel.Children.Add(new TextBlock
                {
                    Text = "Лаборатории не найдены",
                    FontStyle = FontStyles.Italic,
                    Foreground = Brushes.Gray,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Margin = new Thickness(0, 50, 0, 0)
                });
            }
            else
            {
                foreach (var lab in labs)
                {
                    var labCard = CreateLaboratoryCard(lab);
                    stackPanel.Children.Add(labCard);
                }
            }

            return new ScrollViewer
            {
                Content = stackPanel,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto
            };
        }

        private Border CreateLaboratoryCard(Laboratory laboratory)
        {
            var card = new Border
            {
                Style = (Style)FindResource("CardStyle"),
                Margin = new Thickness(0, 0, 0, 20)
            };

            var content = new StackPanel();

            // Заголовок лаборатории
            var header = new TextBlock
            {
                Text = $"🧪 {laboratory.Name} ({laboratory.ProfileType})",
                Style = (Style)FindResource("HeaderStyle")
            };
            content.Children.Add(header);

            // Адрес
            content.Children.Add(new TextBlock
            {
                Text = $"📍 Адрес: {laboratory.Address}",
                Margin = new Thickness(0, 0, 0, 10)
            });

            // Персонал лаборатории
            if (laboratory.Staff != null && laboratory.Staff.Any())
            {
                var staffPanel = new Border
                {
                    Style = (Style)FindResource("LabPanelStyle")
                };

                var staffContent = new StackPanel();

                var staffHeader = new TextBlock
                {
                    Text = $"🧪 Персонал ({laboratory.Staff.Count}):",
                    FontWeight = FontWeights.SemiBold,
                    Margin = new Thickness(0, 0, 0, 5)
                };
                staffContent.Children.Add(staffHeader);

                foreach (var staff in laboratory.Staff)
                {
                    staffContent.Children.Add(new TextBlock
                    {
                        Text = $"• {staff.Surname} {staff.Name} {GetStaffPosition(staff)}",
                        Margin = new Thickness(5, 1, 0, 1),
                        FontSize = 12
                    });
                }

                staffPanel.Child = staffContent;
                content.Children.Add(staffPanel);
            }

            card.Child = content;
            return card;
        }

        // ===== ОБРАБОТЧИКИ СОБЫТИЙ =====

        private void RefreshBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LoadAllData();
                StatusText.Text = "Данные обновлены вручную";
                LastUpdateTime.Text = DateTime.Now.ToString("HH:mm");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void PrintBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var printDialog = new PrintDialog();
                if (printDialog.ShowDialog() == true)
                {
                    // TODO: Реализовать печать
                    MessageBox.Show("Печать в разработке", "Информация",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка печати: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void QuickAdmitBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (QuickPatientCombo.SelectedItem == null || QuickHospitalCombo.SelectedItem == null)
                {
                    MessageBox.Show("Выберите пациента и больницу", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var patientItem = QuickPatientCombo.SelectedItem as ComboBoxItem;
                var hospitalItem = QuickHospitalCombo.SelectedItem as ComboBoxItem;

                // Используем старый синтаксис вместо "is not"
                if (!(patientItem?.Tag is Patient patient) || !(hospitalItem?.Tag is Hospital hospital))
                {
                    MessageBox.Show("Ошибка выбора данных", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Проверяем, не госпитализирован ли уже пациент
                foreach (var hosp in _manager.Hospitals)
                {
                    if (hosp.PatientService?.HasPatient(patient) == true)
                    {
                        MessageBox.Show($"Пациент уже госпитализирован в больницу: {hosp.Name}",
                                      "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }

                // Создаем простой диагноз для госпитализации
                var diagnosis = new Diagnosis(
                    "Z00.0",
                    "Общее медицинское обследование",
                    "Общее обследование состояния здоровья",
                    SpecializationDep.GeneralMedicineDep
                );

                try
                {
                    // Госпитализируем пациента
                    var placement = hospital.PatientService.AdmitPatient(patient, diagnosis);

                    if (placement != null)
                    {
                        MessageBox.Show($"✅ Пациент успешно госпитализирован!\n\n" +
                                      $"🏥 Больница: {hospital.Name}\n" +
                                      $"🏥 Отделение: {placement.Department.Name}\n" +
                                      $"🛏️ Палата: {placement.Ward.WardNumber}, Койка: {placement.BedNumber}\n" +
                                      $"👨‍⚕️ Врач: {placement.AttendingDoctor?.Surname ?? "Не назначен"}",
                                      "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                        // Обновляем данные
                        RefreshData();
                        StatusText.Text = $"Пациент {patient.Surname} госпитализирован";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка госпитализации: {ex.Message}\n\n" +
                                  "Возможно, нет свободных коек в подходящем отделении.",
                                  "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private void QuickAttachBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (QuickPatientClinicCombo.SelectedItem == null || QuickClinicCombo.SelectedItem == null)
                {
                    MessageBox.Show("Выберите пациента и клинику", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var patientItem = QuickPatientClinicCombo.SelectedItem as ComboBoxItem;
                var clinicItem = QuickClinicCombo.SelectedItem as ComboBoxItem;

                // Используем старый синтаксис вместо "is not"
                if (!(patientItem?.Tag is Patient patient) || !(clinicItem?.Tag is Clinic clinic))
                {
                    MessageBox.Show("Ошибка выбора данных", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Проверяем, прикреплен ли уже пациент
                var currentClinic = _patientManager.GetClinicForPatient(patient);
                if (currentClinic != null)
                {
                    var result = MessageBox.Show($"Пациент уже прикреплен к клинике: {currentClinic.Name}\n\n" +
                                               "Хотите переприкрепить к новой клинике?",
                                               "Подтверждение",
                                               MessageBoxButton.YesNo,
                                               MessageBoxImage.Question);

                    if (result == MessageBoxResult.No)
                    {
                        return;
                    }

                    // Открепляем от старой клиники
                    _patientManager.Detach(patient);
                }

                try
                {
                    // Прикрепляем к новой клинике
                    _patientManager.Attach(patient, clinic);

                    MessageBox.Show($"✅ Пациент успешно прикреплен!\n\n" +
                                  $"👤 Пациент: {patient.Surname} {patient.Name}\n" +
                                  $"🏢 Клиника: {clinic.Name}\n" +
                                  $"📍 Адрес: {clinic.Address}",
                                  "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Обновляем данные
                    RefreshData();
                    StatusText.Text = $"Пациент {patient.Surname} прикреплен к клинике";
                }
                catch (InvalidOperationException ex)
                {
                    MessageBox.Show($"Ошибка прикрепления: {ex.Message}", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void QuickAssignBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (QuickStaffCombo.SelectedItem == null || QuickDepartmentCombo.SelectedItem == null)
                {
                    MessageBox.Show("Выберите сотрудника и отделение", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var staffItem = QuickStaffCombo.SelectedItem as ComboBoxItem;
                var deptItem = QuickDepartmentCombo.SelectedItem as ComboBoxItem;

                // Получаем данные без dynamic
                if (!(staffItem?.Tag is IStaff staff) || !(deptItem?.Tag is DepartmentInfo deptInfo))
                {
                    MessageBox.Show("Ошибка выбора данных", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var department = deptInfo.Department as IDepartment;
                var hospital = deptInfo.Hospital as Hospital;

                if (department == null || hospital == null)
                {
                    MessageBox.Show("Ошибка данных отделения", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Проверяем, работает ли сотрудник в этой больнице
                bool staffWorksHere = false;
                var placements = hospital.StaffService?.GetActiveStaff();

                if (placements != null)
                {
                    staffWorksHere = placements.Any(p => p.Staff == staff);
                }

                if (!staffWorksHere)
                {
                    // Сначала нанимаем сотрудника в больницу
                    try
                    {
                        hospital.StaffService?.HireStaff(staff);
                    }
                    catch (InvalidOperationException)
                    {
                        // Сотрудник уже работает - игнорируем
                    }
                }

                // Назначаем в отделение
                try
                {
                    hospital.StaffService?.AssignStaffToDepartment(staff, department);

                    MessageBox.Show($"✅ Сотрудник успешно назначен!\n\n" +
                                  $"👨‍⚕️ Сотрудник: {staff.Surname} {staff.Name}\n" +
                                  $"🏥 Больница: {hospital.Name}\n" +
                                  $"🏥 Отделение: {department.Name} ({department.Specialization})\n" +
                                  $"📍 Адрес: {hospital.Address}",
                                  "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Обновляем данные
                    RefreshData();
                    StatusText.Text = $"{staff.Surname} назначен в {department.Name}";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка назначения: {ex.Message}", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Класс для хранения информации об отделении
        public class DepartmentInfo
        {
            public IDepartment Department { get; set; }
            public Hospital Hospital { get; set; }

            public DepartmentInfo(IDepartment department, Hospital hospital)
            {
                Department = department;
                Hospital = hospital;
            }
        }

        private void SearchBtn_Click(object sender, RoutedEventArgs e)
        {
            if (SearchTextBox.Text == "Поиск пациента или сотрудника..." ||
                string.IsNullOrWhiteSpace(SearchTextBox.Text))
            {
                MessageBox.Show("Введите текст для поиска", "Поиск",
                              MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            string searchText = SearchTextBox.Text.ToLower();
            var results = new List<string>();

            try
            {
                // Поиск пациентов
                // 1. Пациенты в больницах
                foreach (var hospital in _manager.Hospitals)
                {
                    var placements = hospital.PatientService?.GetActivePlacements();
                    if (placements != null)
                    {
                        foreach (var placement in placements)
                        {
                            if (placement.Patient.Surname.ToLower().Contains(searchText) ||
                                placement.Patient.Name.ToLower().Contains(searchText))
                            {
                                results.Add($"🏥 {placement.Patient.Surname} {placement.Patient.Name} - " +
                                           $"{hospital.Name}, {placement.Department.Name}, " +
                                           $"Палата {placement.Ward.WardNumber}");
                            }
                        }
                    }
                }

                // 2. Пациенты в клиниках
                var clinics = _manager.GetClinics();
                if (clinics != null)
                {
                    foreach (var clinic in clinics)
                    {
                        var patients = _patientManager?.GetPatientsForClinic(clinic);
                        if (patients != null)
                        {
                            foreach (var patient in patients)
                            {
                                if (patient.Surname.ToLower().Contains(searchText) ||
                                    patient.Name.ToLower().Contains(searchText))
                                {
                                    results.Add($"🏢 {patient.Surname} {patient.Name} - " +
                                               $"Клиника: {clinic.Name}");
                                }
                            }
                        }
                    }
                }

                // Поиск сотрудников
                // 1. Сотрудники в больницах
                foreach (var hospital in _manager.Hospitals)
                {
                    var placements = hospital.StaffService?.GetActiveStaff();
                    if (placements != null)
                    {
                        foreach (var placement in placements)
                        {
                            if (placement.Staff.Surname.ToLower().Contains(searchText) ||
                                placement.Staff.Name.ToLower().Contains(searchText))
                            {
                                results.Add($"👨‍⚕️ {placement.Staff.Surname} {placement.Staff.Name} - " +
                                           $"{GetStaffPosition(placement.Staff)} в {hospital.Name}, " +
                                           $"{placement.Department?.Name ?? "Не назначен"}");
                            }
                        }
                    }
                }

                // 2. Сотрудники в клиниках
                if (clinics != null)
                {
                    foreach (var clinic in clinics)
                    {
                        if (clinic.MedicalStaff != null)
                        {
                            foreach (var staff in clinic.MedicalStaff)
                            {
                                if (staff.Surname.ToLower().Contains(searchText) ||
                                    staff.Name.ToLower().Contains(searchText))
                                {
                                    results.Add($"👨‍⚕️ {staff.Surname} {staff.Name} - " +
                                               $"{GetStaffPosition(staff)} в клинике {clinic.Name}");
                                }
                            }
                        }
                    }
                }

                // 3. Сотрудники в лабораториях
                var labs = _manager.GetLaboratories();
                if (labs != null)
                {
                    foreach (var lab in labs)
                    {
                        if (lab.Staff != null)
                        {
                            foreach (var staff in lab.Staff)
                            {
                                if (staff.Surname.ToLower().Contains(searchText) ||
                                    staff.Name.ToLower().Contains(searchText))
                                {
                                    results.Add($"🧪 {staff.Surname} {staff.Name} - " +
                                               $"{GetStaffPosition(staff)} в лаборатории {lab.Name}");
                                }
                            }
                        }
                    }
                }

                // Показываем результаты
                if (results.Any())
                {
                    string resultText = $"Найдено {results.Count} результатов по запросу: '{SearchTextBox.Text}'\n\n";
                    resultText += string.Join("\n\n", results.Take(10)); // Показываем первые 10

                    if (results.Count > 10)
                    {
                        resultText += $"\n\n... и еще {results.Count - 10} результатов";
                    }

                    MessageBox.Show(resultText, "Результаты поиска",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show($"По запросу '{SearchTextBox.Text}' ничего не найдено.\n\n" +
                                  "Попробуйте изменить поисковый запрос.",
                                  "Результаты поиска",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка поиска: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SearchTextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (SearchTextBox.Text == "Поиск пациента или сотрудника...")
            {
                SearchTextBox.Text = "";
                SearchTextBox.Foreground = Brushes.Black;
            }
        }

        private void SearchTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SearchTextBox.Text))
            {
                SearchTextBox.Text = "Поиск пациента или сотрудника...";
                SearchTextBox.Foreground = Brushes.Gray;
            }
        }

        // Закрытие окна
        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (_updateTimer != null)
            {
                _updateTimer.Stop();
                _updateTimer = null;
            }
        }
    }
}
