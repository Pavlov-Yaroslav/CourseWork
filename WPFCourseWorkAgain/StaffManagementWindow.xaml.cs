using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using WPFCourseWork.Enums;
using WPFCourseWork.Interfaces;
using WPFCourseWork.Models;
using WPFCourseWork.Services;

namespace WPFCourseWorkAgain
{
    public partial class StaffManagementWindow : Window
    {
        private MedicalSystemManager _manager;
        private List<IStaff> _allStaff = new List<IStaff>();
        private IStaff _selectedStaff;
        private Random _random = new Random();

        private class StaffDisplayItem
        {
            public IStaff Staff { get; set; }
            public string FullName => $"{Staff.Surname} {Staff.Name} {Staff.Patronymic}";
            public string Position { get; set; }
            public string Workplace { get; set; }
            public string Status => Staff.IsActive ? "✅ Активен" : "❌ Неактивен";
        }

        public StaffManagementWindow()
        {
            try
            {
                InitializeComponent();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка запуска: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            InitializeSystem();
        }

        private void InitializeSystem()
        {
            try
            {
                _manager = MedicalSystemManager.Instance;
                LoadInstitutionFilters();
                LoadStaff();
                UpdateStaffCount();
                StatusText.Text = "Система загружена";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadInstitutionFilters()
        {
            try
            {
                InstitutionFilterCombo.Items.Clear();
                // Добавляем пустой элемент для "Все учреждения"
                InstitutionFilterCombo.Items.Add(new
                {
                    Institution = (IMedInstitution)null,
                    DisplayText = "Все учреждения"
                });

                // Больницы
                if (_manager.Hospitals != null)
                {
                    foreach (var hospital in _manager.Hospitals)
                    {
                        if (hospital != null)
                        {
                            InstitutionFilterCombo.Items.Add(new
                            {
                                Institution = (IMedInstitution)hospital,
                                DisplayText = $"🏥 {hospital.Name}"
                            });
                        }
                    }
                }

                // Клиники
                var clinics = _manager.GetClinics();
                if (clinics != null)
                {
                    foreach (var clinic in clinics)
                    {
                        if (clinic != null)
                        {
                            InstitutionFilterCombo.Items.Add(new
                            {
                                Institution = (IMedInstitution)clinic,
                                DisplayText = $"🏢 {clinic.Name}"
                            });
                        }
                    }
                }

                // Лаборатории
                var labs = _manager.GetLaboratories();
                if (labs != null)
                {
                    foreach (var lab in labs)
                    {
                        if (lab != null)
                        {
                            InstitutionFilterCombo.Items.Add(new
                            {
                                Institution = (IMedInstitution)lab,
                                DisplayText = $"🧪 {lab.Name}"
                            });
                        }
                    }
                }

                InstitutionFilterCombo.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки фильтров: {ex.Message}");
            }
        }

        private void LoadStaff()
        {
            try
            {
                _allStaff.Clear();

                // Загружаем персонал из всех больниц
                foreach (var hospital in _manager.Hospitals)
                {
                    // Медицинский персонал
                    var medicalStaff = hospital.StaffService?.GetAllMedicalStaff();
                    if (medicalStaff != null)
                    {
                        foreach (var staff in medicalStaff)
                        {
                            if (staff != null && !_allStaff.Contains(staff))
                                _allStaff.Add(staff);
                        }
                    }

                    // Поддерживающий персонал
                    var supportStaff = hospital.StaffService?.GetAllSupportStaff();
                    if (supportStaff != null)
                    {
                        foreach (var staff in supportStaff)
                        {
                            if (staff != null && !_allStaff.Contains(staff))
                                _allStaff.Add(staff);
                        }
                    }

                    // Персонал с вредными условиями
                    var hazardStaff = hospital.StaffService?.GetAllHazardStaff();
                    if (hazardStaff != null)
                    {
                        foreach (var staff in hazardStaff)
                        {
                            if (staff != null && !_allStaff.Contains(staff))
                                _allStaff.Add(staff);
                        }
                    }
                }

                // Загружаем персонал из клиник
                foreach (var clinic in _manager.GetClinics())
                {
                    if (clinic?.MedicalStaff != null)
                    {
                        foreach (var staff in clinic.MedicalStaff)
                        {
                            if (staff != null && !_allStaff.Contains(staff))
                                _allStaff.Add(staff);
                        }
                    }
                }

                // Загружаем персонал из лабораторий
                foreach (var lab in _manager.GetLaboratories())
                {
                    if (lab?.Staff != null)
                    {
                        foreach (var staff in lab.Staff)
                        {
                            if (staff != null && !_allStaff.Contains(staff))
                                _allStaff.Add(staff);
                        }
                    }
                }

                UpdateStaffList(_allStaff);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки персонала: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateStaffList(List<IStaff> staffList)
        {
            try
            {
                StaffListView.Items.Clear();

                foreach (var staff in staffList)
                {
                    string position = GetStaffPosition(staff);
                    string workplace = GetStaffWorkplace(staff);

                    StaffListView.Items.Add(new StaffDisplayItem
                    {
                        Staff = staff,
                        Position = position,
                        Workplace = workplace
                    });
                }

                UpdateStaffCount();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка обновления списка: {ex.Message}");
            }
        }

        private string GetStaffPosition(IStaff staff)
        {
            if (staff is IMedicalStaff medicalStaff)
            {
                return medicalStaff.Specialization.ToString();
            }
            else if (staff is ISupportStaff supportStaff)
            {
                return supportStaff.Specialization.ToString();
            }
            else if (staff is LaboratoryAssistant)
            {
                return "Лаборант";
            }
            else if (staff is Radiologist)
            {
                return "Радиолог";
            }

            return "Сотрудник";
        }

        private string GetStaffWorkplace(IStaff staff)
        {
            if (staff.Workplaces != null && staff.Workplaces.Any())
            {
                var workplace = staff.Workplaces.FirstOrDefault();
                return workplace?.Name ?? "Не назначен";
            }

            return "Не назначен";
        }

        private void UpdateStaffCount()
        {
            int total = _allStaff.Count;
            int active = _allStaff.Count(s => s?.IsActive == true);
            int medical = _allStaff.Count(s => s is IMedicalStaff);
            int support = _allStaff.Count(s => s is ISupportStaff);

            StaffCountText.Text = $" ({total} всего, {active} активных)";
        }

        // ===== ОБРАБОТЧИКИ СОБЫТИЙ =====

        private void StaffTypeRadio_Checked(object sender, RoutedEventArgs e)
        {
            ApplyFilters();
        }

        private void InstitutionFilterCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded)
            {
                ApplyFilters();
            }
        }

        private void ApplyFilters()
        {
            try
            {
                var filteredStaff = _allStaff.AsEnumerable();

                // Фильтр по типу персонала
                if (MedicalStaffRadio.IsChecked == true)
                {
                    filteredStaff = filteredStaff.Where(s => s is IMedicalStaff);
                }
                else if (SupportStaffRadio.IsChecked == true)
                {
                    filteredStaff = filteredStaff.Where(s => s is ISupportStaff);
                }
                else if (LabStaffRadio.IsChecked == true)
                {
                    filteredStaff = filteredStaff.Where(s => s is LaboratoryAssistant);
                }
                else if (RadiologyStaffRadio.IsChecked == true)
                {
                    filteredStaff = filteredStaff.Where(s => s is Radiologist);
                }

                // Фильтр по учреждению
                if (InstitutionFilterCombo.SelectedIndex > 0 && InstitutionFilterCombo.SelectedItem != null)
                {
                    var selectedItem = InstitutionFilterCombo.SelectedItem;

                    // Используем рефлексию для безопасного получения свойства
                    var type = selectedItem.GetType();
                    var institutionProperty = type.GetProperty("Institution");

                    if (institutionProperty != null)
                    {
                        var institution = institutionProperty.GetValue(selectedItem) as IMedInstitution;

                        if (institution != null)
                        {
                            filteredStaff = filteredStaff.Where(s =>
                                s != null && s.Workplaces != null && s.Workplaces.Contains(institution));
                        }
                    }
                }

                UpdateStaffList(filteredStaff.Where(s => s != null).ToList());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка фильтрации: {ex.Message}");
                // Не показываем сообщение пользователю, чтобы не мешать работе
            }
        }


        private void StaffListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                var selectedItem = StaffListView.SelectedItem as StaffDisplayItem;
                _selectedStaff = selectedItem?.Staff;

                if (_selectedStaff == null)
                {
                    ShowNoStaffSelected();
                    return;
                }

                // ОБНОВЛЯЕМ ЗАГОЛОВОК с информацией о выбранном сотруднике
                StaffDetailsTitle.Text = $"{_selectedStaff.Surname} {_selectedStaff.Name} ({GetStaffPosition(_selectedStaff)})";

                ShowStaffDetails(_selectedStaff);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка выбора сотрудника: {ex.Message}");
            }
        }

        private void ShowStaffDetails(IStaff staff)
        {
            try
            {
                StaffDetailsTitle.Text = $"{staff.Surname} {staff.Name} {staff.Patronymic}";
                StaffDetailsPanel.Children.Clear();
                NoStaffSelectedText.Visibility = Visibility.Collapsed;

                var panel = new StackPanel();

                AddDetail(panel, "ID:", staff.ID);
                AddDetail(panel, "ФИО:", $"{staff.Surname} {staff.Name} {staff.Patronymic}");
                AddDetail(panel, "Статус:", staff.IsActive ? "✅ Активен" : "❌ Неактивен");
                AddDetail(panel, "Зарплата:", $"{staff.Salary:C}");
                AddDetail(panel, "Отпуск:", $"{staff.VacationDays} дней");

                // Специфичные данные для разных типов персонала
                if (staff is IMedicalStaff medicalStaff)
                {
                    AddSeparator(panel);
                    AddDetail(panel, "Специализация:", medicalStaff.Specialization.ToString());
                    AddDetail(panel, "Лицензия:", medicalStaff.LicenseNumber);
                    AddDetail(panel, "Ученая степень:", medicalStaff.AcademicDegree.ToString());
                    AddDetail(panel, "Ученое звание:", medicalStaff.AcademicTitle.ToString());

                    // Для хирургов и радиологов - статистика операций
                    if (staff is IOperatingStaff operatingStaff)
                    {
                        AddSeparator(panel);
                        AddDetail(panel, "Операций:", operatingStaff.CompletedOperations.ToString());
                        AddDetail(panel, "Неудачных:", operatingStaff.FatalOperations.ToString());
                        AddDetail(panel, "Успешность:", $"{operatingStaff.SuccessRate}%");
                    }

                    if (staff is Radiologist radiologist)
                    {
                        AddDetail(panel, "Вредные условия:", radiologist.HazardType.ToString());
                        AddDetail(panel, "Коэффициент:", radiologist.HazardCoefficient.ToString());
                    }
                }
                else if (staff is ISupportStaff supportStaff)
                {
                    AddSeparator(panel);
                    AddDetail(panel, "Специализация:", supportStaff.Specialization.ToString());
                    AddDetail(panel, "Квалификация:", supportStaff.Qualification);
                }
                else if (staff is LaboratoryAssistant labAssistant)
                {
                    AddSeparator(panel);
                    AddDetail(panel, "Должность:", "Лаборант");
                    AddDetail(panel, "Лицензия:", labAssistant.LicenseNumber);
                }

                // Места работы
                AddSeparator(panel);
                AddDetail(panel, "Мест работы:", staff.Workplaces?.Count.ToString() ?? "0");

                if (staff.Workplaces != null && staff.Workplaces.Any())
                {
                    var workplacesHeader = new TextBlock
                    {
                        Text = "Места работы:",
                        FontWeight = FontWeights.Bold,
                        Margin = new Thickness(0, 10, 0, 5)
                    };
                    panel.Children.Add(workplacesHeader);

                    foreach (var workplace in staff.Workplaces)
                    {
                        if (workplace != null)
                        {
                            var workplaceText = new TextBlock
                            {
                                Text = $"• {workplace.Name}",
                                Margin = new Thickness(10, 0, 0, 2)
                            };
                            panel.Children.Add(workplaceText);
                        }
                    }
                }

                StaffDetailsPanel.Children.Add(panel);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка отображения деталей: {ex.Message}");
            }
        }

        private void ShowNoStaffSelected()
        {
            StaffDetailsTitle.Text = "Детали сотрудника";
            StaffDetailsPanel.Children.Clear();
            NoStaffSelectedText.Visibility = Visibility.Visible;
        }

        private void AddDetail(StackPanel panel, string label, string value)
        {
            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(120) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            var labelText = new TextBlock
            {
                Text = label,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 2, 10, 2)
            };
            Grid.SetColumn(labelText, 0);

            var valueText = new TextBlock
            {
                Text = value,
                Margin = new Thickness(0, 2, 0, 2),
                TextWrapping = TextWrapping.Wrap
            };
            Grid.SetColumn(valueText, 1);

            grid.Children.Add(labelText);
            grid.Children.Add(valueText);
            panel.Children.Add(grid);
        }

        private void AddSeparator(StackPanel panel)
        {
            var separator = new Separator
            {
                Margin = new Thickness(0, 10, 0, 10)
            };
            panel.Children.Add(separator);
        }

        // ===== ОБРАБОТЧИКИ КНОПОК =====

        private void CreateTestStaffBtn_Click(object sender, RoutedEventArgs e)
        {
            CreateTestStaff();
            LoadStaff();
            StatusText.Text = "Тестовый персонал создан";
        }

        private void RefreshBtn_Click(object sender, RoutedEventArgs e)
        {
            LoadStaff();
            StatusText.Text = "Список обновлен";
        }

        private void AddStaffBtn_Click(object sender, RoutedEventArgs e)
        {
            ShowAddStaffForm();
        }

        private void ShowAddStaffForm()
        {
            try
            {
                var dialog = new Window
                {
                    Title = "Добавление нового сотрудника",
                    Width = 450,
                    Height = 550,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner,
                    Owner = this
                };

                var stackPanel = new StackPanel { Margin = new Thickness(15) };

                // Заголовок
                var header = new TextBlock
                {
                    Text = "Добавление нового сотрудника",
                    FontWeight = FontWeights.Bold,
                    FontSize = 16,
                    Margin = new Thickness(0, 0, 0, 15),
                    HorizontalAlignment = HorizontalAlignment.Center
                };
                stackPanel.Children.Add(header);

                var grid = new Grid();
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(140) });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

                // Добавляем строки
                for (int i = 0; i < 10; i++)
                {
                    grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(35) });
                }

                int row = 0;

                // Тип сотрудника
                var typeLabel = new TextBlock
                {
                    Text = "Тип сотрудника:",
                    VerticalAlignment = VerticalAlignment.Center,
                    FontWeight = FontWeights.Bold
                };
                Grid.SetColumn(typeLabel, 0);
                Grid.SetRow(typeLabel, row);

                var typeComboBox = new ComboBox
                {
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(5, 0, 0, 0)
                };
                typeComboBox.Items.Add("Хирург");
                typeComboBox.Items.Add("Терапевт");
                typeComboBox.Items.Add("Радиолог");
                typeComboBox.Items.Add("Медсестра");
                typeComboBox.Items.Add("Лаборант");
                typeComboBox.SelectedIndex = 0;
                Grid.SetColumn(typeComboBox, 1);
                Grid.SetRow(typeComboBox, row);

                row++;

                // ID
                var idLabel = new TextBlock
                {
                    Text = "ID сотрудника:",
                    VerticalAlignment = VerticalAlignment.Center,
                    FontWeight = FontWeights.Bold
                };
                Grid.SetColumn(idLabel, 0);
                Grid.SetRow(idLabel, row);

                var idTextBox = new TextBox
                {
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(5, 0, 0, 0)
                };
                Grid.SetColumn(idTextBox, 1);
                Grid.SetRow(idTextBox, row);

                row++;

                // Фамилия
                var surnameLabel = new TextBlock
                {
                    Text = "Фамилия:",
                    VerticalAlignment = VerticalAlignment.Center,
                    FontWeight = FontWeights.Bold
                };
                Grid.SetColumn(surnameLabel, 0);
                Grid.SetRow(surnameLabel, row);

                var surnameTextBox = new TextBox
                {
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(5, 0, 0, 0)
                };
                Grid.SetColumn(surnameTextBox, 1);
                Grid.SetRow(surnameTextBox, row);

                row++;

                // Имя
                var nameLabel = new TextBlock
                {
                    Text = "Имя:",
                    VerticalAlignment = VerticalAlignment.Center,
                    FontWeight = FontWeights.Bold
                };
                Grid.SetColumn(nameLabel, 0);
                Grid.SetRow(nameLabel, row);

                var nameTextBox = new TextBox
                {
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(5, 0, 0, 0)
                };
                Grid.SetColumn(nameTextBox, 1);
                Grid.SetRow(nameTextBox, row);

                row++;

                // Отчество
                var patronymicLabel = new TextBlock
                {
                    Text = "Отчество:",
                    VerticalAlignment = VerticalAlignment.Center,
                    FontWeight = FontWeights.Bold
                };
                Grid.SetColumn(patronymicLabel, 0);
                Grid.SetRow(patronymicLabel, row);

                var patronymicTextBox = new TextBox
                {
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(5, 0, 0, 0)
                };
                Grid.SetColumn(patronymicTextBox, 1);
                Grid.SetRow(patronymicTextBox, row);

                row++;

                // Лицензия (для врачей и лаборантов)
                var licenseLabel = new TextBlock
                {
                    Text = "Номер лицензии:",
                    VerticalAlignment = VerticalAlignment.Center,
                    FontWeight = FontWeights.Bold
                };
                Grid.SetColumn(licenseLabel, 0);
                Grid.SetRow(licenseLabel, row);

                var licenseTextBox = new TextBox
                {
                    Text = "LIC-001",
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(5, 0, 0, 0)
                };
                Grid.SetColumn(licenseTextBox, 1);
                Grid.SetRow(licenseTextBox, row);

                row++;

                // Зарплата
                var salaryLabel = new TextBlock
                {
                    Text = "Зарплата:",
                    VerticalAlignment = VerticalAlignment.Center,
                    FontWeight = FontWeights.Bold
                };
                Grid.SetColumn(salaryLabel, 0);
                Grid.SetRow(salaryLabel, row);

                var salaryTextBox = new TextBox
                {
                    Text = "50000",
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(5, 0, 0, 0)
                };
                Grid.SetColumn(salaryTextBox, 1);
                Grid.SetRow(salaryTextBox, row);

                row++;

                // Квалификация (для медсестер)
                var qualificationLabel = new TextBlock
                {
                    Text = "Квалификация:",
                    VerticalAlignment = VerticalAlignment.Center,
                    FontWeight = FontWeights.Bold
                };
                Grid.SetColumn(qualificationLabel, 0);
                Grid.SetRow(qualificationLabel, row);

                var qualificationTextBox = new TextBox
                {
                    Text = "Первая категория",
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(5, 0, 0, 0)
                };
                Grid.SetColumn(qualificationTextBox, 1);
                Grid.SetRow(qualificationTextBox, row);

                // Добавляем все элементы в Grid
                grid.Children.Add(typeLabel);
                grid.Children.Add(typeComboBox);
                grid.Children.Add(idLabel);
                grid.Children.Add(idTextBox);
                grid.Children.Add(surnameLabel);
                grid.Children.Add(surnameTextBox);
                grid.Children.Add(nameLabel);
                grid.Children.Add(nameTextBox);
                grid.Children.Add(patronymicLabel);
                grid.Children.Add(patronymicTextBox);
                grid.Children.Add(licenseLabel);
                grid.Children.Add(licenseTextBox);
                grid.Children.Add(salaryLabel);
                grid.Children.Add(salaryTextBox);
                grid.Children.Add(qualificationLabel);
                grid.Children.Add(qualificationTextBox);

                stackPanel.Children.Add(grid);

                // Кнопки
                var buttonPanel = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    HorizontalAlignment = HorizontalAlignment.Right,
                    Margin = new Thickness(0, 20, 0, 0)
                };

                var cancelButton = new Button
                {
                    Content = "Отмена",
                    Width = 80,
                    Margin = new Thickness(0, 0, 10, 0)
                };
                cancelButton.Click += (s, e) => dialog.Close();

                var createButton = new Button
                {
                    Content = "Создать",
                    Width = 80,
                    Background = Brushes.LightGreen
                };
                createButton.Click += (s, e) =>
                {
                    CreateNewStaff(typeComboBox.SelectedItem.ToString(),
                                  idTextBox.Text,
                                  surnameTextBox.Text,
                                  nameTextBox.Text,
                                  patronymicTextBox.Text,
                                  licenseTextBox.Text,
                                  salaryTextBox.Text,
                                  qualificationTextBox.Text,
                                  dialog);
                };

                buttonPanel.Children.Add(cancelButton);
                buttonPanel.Children.Add(createButton);
                stackPanel.Children.Add(buttonPanel);

                dialog.Content = stackPanel;
                dialog.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия формы добавления: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CreateNewStaff(string staffType, string id, string surname, string name,
                          string patronymic, string license, string salaryText,
                          string qualification, Window dialog)
        {
            try
            {
                // Проверка обязательных полей
                if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(surname) ||
                    string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(license))
                {
                    MessageBox.Show("Заполните все обязательные поля", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!decimal.TryParse(salaryText, out decimal salary))
                {
                    MessageBox.Show("Некорректное значение зарплаты", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                IStaff newStaff = null;

                // Создаем сотрудника в зависимости от типа
                switch (staffType)
                {
                    case "Хирург":
                        newStaff = new Surgeon(id, surname, name, patronymic, license, salary);
                        break;

                    case "Терапевт":
                        newStaff = new Therapist(id, surname, name, patronymic, license, salary);
                        break;

                    case "Радиолог":
                        newStaff = new Radiologist(id, surname, name, patronymic, license, salary);
                        break;

                    case "Медсестра":
                        newStaff = new Nurse(id, surname, name, patronymic, qualification, salary);
                        break;

                    case "Лаборант":
                        newStaff = new LaboratoryAssistant(id, surname, name, patronymic, license, salary);
                        break;

                    default:
                        MessageBox.Show("Неизвестный тип сотрудника", "Ошибка",
                                      MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                }

                // Добавляем в общий список
                _allStaff.Add(newStaff);

                // Обновляем отображение
                UpdateStaffList(_allStaff);

                dialog.Close();
                StatusText.Text = $"Сотрудник {surname} {name} добавлен";
                MessageBox.Show($"Сотрудник успешно добавлен!\n" +
                              $"Тип: {staffType}\n" +
                              $"ФИО: {surname} {name} {patronymic}\n" +
                              $"Зарплата: {salary:C}",
                              "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания сотрудника: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AssignToWorkplaceBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedStaff == null)
            {
                MessageBox.Show("Выберите сотрудника", "Внимание",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            ShowWorkplaceAssignmentForm(_selectedStaff);
        }

        private void ShowWorkplaceAssignmentForm(IStaff staff)
        {
            try
            {
                var dialog = new Window
                {
                    Title = $"Назначение на место работы: {staff.Surname} {staff.Name}",
                    Width = 450,
                    Height = 400,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner,
                    Owner = this
                };

                var stackPanel = new StackPanel { Margin = new Thickness(15) };

                // Заголовок
                var header = new TextBlock
                {
                    Text = $"Назначение сотрудника:\n{staff.Surname} {staff.Name} {staff.Patronymic}",
                    FontWeight = FontWeights.Bold,
                    FontSize = 14,
                    Margin = new Thickness(0, 0, 0, 15),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    TextWrapping = TextWrapping.Wrap
                };
                stackPanel.Children.Add(header);

                // Текущие места работы
                var currentLabel = new TextBlock
                {
                    Text = "Текущие места работы:",
                    FontWeight = FontWeights.Bold,
                    Margin = new Thickness(0, 0, 0, 5)
                };
                stackPanel.Children.Add(currentLabel);

                var currentListBox = new ListBox
                {
                    Height = 80,
                    Margin = new Thickness(0, 0, 0, 10)
                };

                if (staff.Workplaces != null && staff.Workplaces.Any())
                {
                    foreach (var workplace in staff.Workplaces)
                    {
                        currentListBox.Items.Add($"{workplace.Name} ({workplace.GetType().Name})");
                    }
                }
                else
                {
                    currentListBox.Items.Add("Нет назначенных мест работы");
                }

                stackPanel.Children.Add(currentListBox);

                // Выбор нового места работы
                var newLabel = new TextBlock
                {
                    Text = "Добавить место работы:",
                    FontWeight = FontWeights.Bold,
                    Margin = new Thickness(0, 0, 0, 5)
                };
                stackPanel.Children.Add(newLabel);

                var institutionComboBox = new ComboBox
                {
                    Height = 25,
                    Margin = new Thickness(0, 0, 0, 10),
                    DisplayMemberPath = "DisplayText"
                };

                // Загружаем все учреждения
                var allInstitutions = new List<object>();

                // Больницы
                foreach (var hospital in _manager.Hospitals)
                {
                    allInstitutions.Add(new
                    {
                        Institution = (IMedInstitution)hospital,
                        DisplayText = $"🏥 {hospital.Name} (Больница)"
                    });
                }

                // Клиники
                foreach (var clinic in _manager.GetClinics())
                {
                    allInstitutions.Add(new
                    {
                        Institution = (IMedInstitution)clinic,
                        DisplayText = $"🏢 {clinic.Name} (Клиника)"
                    });
                }

                // Лаборатории
                foreach (var lab in _manager.GetLaboratories())
                {
                    allInstitutions.Add(new
                    {
                        Institution = (IMedInstitution)lab,
                        DisplayText = $"🧪 {lab.Name} (Лаборатория)"
                    });
                }

                institutionComboBox.ItemsSource = allInstitutions;

                if (institutionComboBox.Items.Count > 0)
                {
                    institutionComboBox.SelectedIndex = 0;
                }

                stackPanel.Children.Add(institutionComboBox);

                // Кнопка удаления текущего места работы
                if (staff.Workplaces != null && staff.Workplaces.Any())
                {
                    var removeButton = new Button
                    {
                        Content = "❌ Удалить выбранное место работы",
                        Height = 30,
                        Margin = new Thickness(0, 0, 0, 10),
                        Background = Brushes.LightCoral
                    };

                    var removeComboBox = new ComboBox
                    {
                        Height = 25,
                        Margin = new Thickness(0, 0, 0, 5),
                        DisplayMemberPath = "Name"
                    };

                    foreach (var workplace in staff.Workplaces)
                    {
                        removeComboBox.Items.Add(workplace);
                    }

                    if (removeComboBox.Items.Count > 0)
                    {
                        removeComboBox.SelectedIndex = 0;
                    }

                    removeButton.Click += (s, e) =>
                    {
                        if (removeComboBox.SelectedItem is IMedInstitution workplaceToRemove)
                        {
                            staff.RemoveWorkplace(workplaceToRemove);

                            // Обновляем список текущих мест
                            currentListBox.Items.Clear();
                            if (staff.Workplaces.Any())
                            {
                                foreach (var wp in staff.Workplaces)
                                {
                                    currentListBox.Items.Add($"{wp.Name} ({wp.GetType().Name})");
                                }
                            }
                            else
                            {
                                currentListBox.Items.Add("Нет назначенных мест работы");
                            }

                            // Обновляем комбобокс для удаления
                            removeComboBox.Items.Clear();
                            foreach (var wp in staff.Workplaces)
                            {
                                removeComboBox.Items.Add(wp);
                            }

                            if (removeComboBox.Items.Count > 0)
                            {
                                removeComboBox.SelectedIndex = 0;
                            }

                            StatusText.Text = "Место работы удалено";
                        }
                    };

                    stackPanel.Children.Add(removeComboBox);
                    stackPanel.Children.Add(removeButton);
                }

                // Кнопки
                var buttonPanel = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    HorizontalAlignment = HorizontalAlignment.Right,
                    Margin = new Thickness(0, 10, 0, 0)
                };

                var cancelButton = new Button
                {
                    Content = "Отмена",
                    Width = 80,
                    Margin = new Thickness(0, 0, 10, 0)
                };
                cancelButton.Click += (s, e) => dialog.Close();

                var addButton = new Button
                {
                    Content = "Добавить",
                    Width = 80,
                    Background = Brushes.LightGreen
                };
                addButton.Click += (s, e) =>
                {
                    if (institutionComboBox.SelectedItem != null)
                    {
                        var selectedItem = institutionComboBox.SelectedItem;
                        var type = selectedItem.GetType();
                        var institutionProperty = type.GetProperty("Institution");

                        if (institutionProperty != null)
                        {
                            var institution = institutionProperty.GetValue(selectedItem) as IMedInstitution;

                            if (institution != null)
                            {
                                // Проверяем, не назначен ли уже на это место
                                if (staff.Workplaces != null && staff.Workplaces.Contains(institution))
                                {
                                    MessageBox.Show("Сотрудник уже назначен на это место работы", "Внимание",
                                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                                    return;
                                }

                                // Добавляем место работы
                                staff.AddWorkplace(institution);

                                // Обновляем списки
                                currentListBox.Items.Clear();
                                foreach (var wp in staff.Workplaces)
                                {
                                    currentListBox.Items.Add($"{wp.Name} ({wp.GetType().Name})");
                                }

                                StatusText.Text = "Место работы добавлено";

                                // Если есть кнопка удаления, обновляем ее комбобокс
                                var removeComboBox = stackPanel.Children
                                    .OfType<ComboBox>()
                                    .FirstOrDefault(c => c != institutionComboBox);

                                if (removeComboBox != null)
                                {
                                    removeComboBox.Items.Clear();
                                    foreach (var wp in staff.Workplaces)
                                    {
                                        removeComboBox.Items.Add(wp);
                                    }

                                    if (removeComboBox.Items.Count > 0)
                                    {
                                        removeComboBox.SelectedIndex = 0;
                                    }
                                }

                                MessageBox.Show($"Сотрудник назначен на:\n{institution.Name}", "Успех",
                                              MessageBoxButton.OK, MessageBoxImage.Information);
                            }
                        }
                    }
                };

                buttonPanel.Children.Add(cancelButton);
                buttonPanel.Children.Add(addButton);
                stackPanel.Children.Add(buttonPanel);

                dialog.Content = stackPanel;
                dialog.ShowDialog();

                // После закрытия диалога обновляем основной интерфейс
                ShowStaffDetails(staff);
                UpdateStaffList(_allStaff);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка назначения на место работы: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateStatsBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedStaff == null)
            {
                MessageBox.Show("Выберите сотрудника", "Внимание",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_selectedStaff is IOperatingStaff operatingStaff)
            {
                MessageBox.Show($"Статистика операций:\n" +
                              $"Выполнено: {operatingStaff.CompletedOperations}\n" +
                              $"Неудачных: {operatingStaff.FatalOperations}\n" +
                              $"Успешность: {operatingStaff.SuccessRate}%",
                              "Статистика", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Статистика операций доступна только для хирургов и радиологов",
                              "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void EditStaffBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedStaff == null)
            {
                MessageBox.Show("Выберите сотрудника", "Внимание",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            ShowEditStaffForm(_selectedStaff);
        }

        private void ShowEditStaffForm(IStaff staff)
        {
            try
            {
                var dialog = new Window
                {
                    Title = $"Редактирование сотрудника: {staff.Surname} {staff.Name}",
                    Width = 400,
                    Height = 500,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner,
                    Owner = this
                };

                var stackPanel = new StackPanel { Margin = new Thickness(15) };

                // Заголовок
                var header = new TextBlock
                {
                    Text = $"Редактирование: {staff.Surname} {staff.Name}",
                    FontWeight = FontWeights.Bold,
                    FontSize = 16,
                    Margin = new Thickness(0, 0, 0, 15),
                    HorizontalAlignment = HorizontalAlignment.Center
                };
                stackPanel.Children.Add(header);

                // Основная информация
                var grid = new Grid();
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(120) });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

                // Добавляем базовые строки
                grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(35) });
                grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(35) });

                // Зарплата
                var salaryLabel = new TextBlock
                {
                    Text = "Зарплата:",
                    VerticalAlignment = VerticalAlignment.Center,
                    FontWeight = FontWeights.Bold
                };
                Grid.SetColumn(salaryLabel, 0);
                Grid.SetRow(salaryLabel, 0);

                var salaryTextBox = new TextBox
                {
                    Text = staff.Salary.ToString(),
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(5, 0, 0, 0)
                };
                Grid.SetColumn(salaryTextBox, 1);
                Grid.SetRow(salaryTextBox, 0);

                // Дни отпуска
                var vacationLabel = new TextBlock
                {
                    Text = "Дни отпуска:",
                    VerticalAlignment = VerticalAlignment.Center,
                    FontWeight = FontWeights.Bold
                };
                Grid.SetColumn(vacationLabel, 0);
                Grid.SetRow(vacationLabel, 1);

                var vacationTextBox = new TextBox
                {
                    Text = staff.VacationDays.ToString(),
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(5, 0, 0, 0)
                };
                Grid.SetColumn(vacationTextBox, 1);
                Grid.SetRow(vacationTextBox, 1);

                grid.Children.Add(salaryLabel);
                grid.Children.Add(salaryTextBox);
                grid.Children.Add(vacationLabel);
                grid.Children.Add(vacationTextBox);

                // Для медицинского персонала - ученая степень и звание
                ComboBox degreeComboBox = null;
                ComboBox titleComboBox = null;
                TextBox completedTextBox = null;
                TextBox fatalTextBox = null;

                if (staff is IMedicalStaff medicalStaff)
                {
                    // Добавляем строки для ученых степеней
                    grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(35) });
                    grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(35) });

                    // Ученая степень
                    var degreeLabel = new TextBlock
                    {
                        Text = "Ученая степень:",
                        VerticalAlignment = VerticalAlignment.Center,
                        FontWeight = FontWeights.Bold
                    };
                    Grid.SetColumn(degreeLabel, 0);
                    Grid.SetRow(degreeLabel, 2);

                    degreeComboBox = new ComboBox
                    {
                        VerticalAlignment = VerticalAlignment.Center,
                        Margin = new Thickness(5, 0, 0, 0)
                    };
                    foreach (AcademicDegree degree in Enum.GetValues(typeof(AcademicDegree)))
                    {
                        degreeComboBox.Items.Add(degree);
                    }
                    degreeComboBox.SelectedItem = medicalStaff.AcademicDegree;
                    Grid.SetColumn(degreeComboBox, 1);
                    Grid.SetRow(degreeComboBox, 2);

                    // Ученое звание
                    var titleLabel = new TextBlock
                    {
                        Text = "Ученое звание:",
                        VerticalAlignment = VerticalAlignment.Center,
                        FontWeight = FontWeights.Bold
                    };
                    Grid.SetColumn(titleLabel, 0);
                    Grid.SetRow(titleLabel, 3);

                    titleComboBox = new ComboBox
                    {
                        VerticalAlignment = VerticalAlignment.Center,
                        Margin = new Thickness(5, 0, 0, 0)
                    };
                    foreach (AcademicTitle title in Enum.GetValues(typeof(AcademicTitle)))
                    {
                        titleComboBox.Items.Add(title);
                    }
                    titleComboBox.SelectedItem = medicalStaff.AcademicTitle;
                    Grid.SetColumn(titleComboBox, 1);
                    Grid.SetRow(titleComboBox, 3);

                    grid.Children.Add(degreeLabel);
                    grid.Children.Add(degreeComboBox);
                    grid.Children.Add(titleLabel);
                    grid.Children.Add(titleComboBox);

                    // Для хирургов и радиологов - статистика операций
                    if (staff is IOperatingStaff operatingStaff)
                    {
                        // Добавляем строки для статистики операций
                        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(35) });
                        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(35) });

                        // Выполненные операции
                        var completedLabel = new TextBlock
                        {
                            Text = "Выполнено операций:",
                            VerticalAlignment = VerticalAlignment.Center,
                            FontWeight = FontWeights.Bold
                        };
                        Grid.SetColumn(completedLabel, 0);
                        Grid.SetRow(completedLabel, 4);

                        completedTextBox = new TextBox
                        {
                            Name = "CompletedOperations",  // ДОБАВЛЯЕМ ИМЯ!
                            Text = operatingStaff.CompletedOperations.ToString(),
                            VerticalAlignment = VerticalAlignment.Center,
                            Margin = new Thickness(5, 0, 0, 0)
                        };
                        Grid.SetColumn(completedTextBox, 1);
                        Grid.SetRow(completedTextBox, 4);

                        // Неудачные операции
                        var fatalLabel = new TextBlock
                        {
                            Text = "Неудачных операций:",
                            VerticalAlignment = VerticalAlignment.Center,
                            FontWeight = FontWeights.Bold
                        };
                        Grid.SetColumn(fatalLabel, 0);
                        Grid.SetRow(fatalLabel, 5);

                        fatalTextBox = new TextBox
                        {
                            Name = "FatalOperations",  // ДОБАВЛЯЕМ ИМЯ!
                            Text = operatingStaff.FatalOperations.ToString(),
                            VerticalAlignment = VerticalAlignment.Center,
                            Margin = new Thickness(5, 0, 0, 0)
                        };
                        Grid.SetColumn(fatalTextBox, 1);
                        Grid.SetRow(fatalTextBox, 5);

                        grid.Children.Add(completedLabel);
                        grid.Children.Add(completedTextBox);
                        grid.Children.Add(fatalLabel);
                        grid.Children.Add(fatalTextBox);
                    }
                }

                stackPanel.Children.Add(grid);

                // Кнопки
                var buttonPanel = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    HorizontalAlignment = HorizontalAlignment.Right,
                    Margin = new Thickness(0, 20, 0, 0)
                };

                var cancelButton = new Button
                {
                    Content = "Отмена",
                    Width = 80,
                    Margin = new Thickness(0, 0, 10, 0)
                };
                cancelButton.Click += (s, e) => dialog.Close();

                var saveButton = new Button
                {
                    Content = "Сохранить",
                    Width = 80,
                    Background = Brushes.LightGreen
                };
                saveButton.Click += (s, e) =>
                {
                    // Передаем все необходимые элементы в метод сохранения
                    SaveStaffChanges(staff, salaryTextBox.Text, vacationTextBox.Text,
                                   degreeComboBox, titleComboBox,
                                   completedTextBox, fatalTextBox, dialog);
                };

                buttonPanel.Children.Add(cancelButton);
                buttonPanel.Children.Add(saveButton);
                stackPanel.Children.Add(buttonPanel);

                dialog.Content = stackPanel;
                dialog.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия формы редактирования: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private void SaveStaffChanges(IStaff staff, string salaryText, string vacationText,
                        ComboBox degreeComboBox, ComboBox titleComboBox,
                        TextBox completedTextBox, TextBox fatalTextBox, Window dialog)
        {
            try
            {
                // 1. Проверка и сохранение зарплаты
                if (decimal.TryParse(salaryText, out decimal newSalary))
                {
                    staff.UpdateSalary(newSalary);
                }
                else
                {
                    MessageBox.Show("Некорректное значение зарплаты", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // 2. Проверка и сохранение дней отпуска
                if (int.TryParse(vacationText, out int newVacationDays))
                {
                    staff.UpdateVacationDays(newVacationDays);
                }
                else
                {
                    MessageBox.Show("Некорректное значение дней отпуска", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // 3. Обработка ученых степеней и званий для медицинского персонала
                if (staff is IMedicalStaff medicalStaff)
                {
                    if (degreeComboBox != null && degreeComboBox.SelectedItem is AcademicDegree selectedDegree)
                    {
                        // Устанавливаем ученую степень через метод, который включает проверки
                        if (staff is Surgeon surgeon)
                        {
                            surgeon.SetAcademicDegree(selectedDegree);
                        }
                        else if (staff is Therapist therapist)
                        {
                            therapist.SetAcademicDegree(selectedDegree);
                        }
                        else if (staff is Radiologist radiologist)
                        {
                            radiologist.SetAcademicDegree(selectedDegree);
                        }
                        else if (staff is LaboratoryAssistant labAssistant)
                        {
                            labAssistant.SetAcademicDegree(selectedDegree);
                        }
                    }

                    if (titleComboBox != null && titleComboBox.SelectedItem is AcademicTitle selectedTitle)
                    {
                        // Устанавливаем ученое звание через метод, который включает проверки
                        if (staff is Surgeon surgeon)
                        {
                            surgeon.SetAcademicTitle(selectedTitle);
                        }
                        else if (staff is Therapist therapist)
                        {
                            therapist.SetAcademicTitle(selectedTitle);
                        }
                        else if (staff is Radiologist radiologist)
                        {
                            radiologist.SetAcademicTitle(selectedTitle);
                        }
                        else if (staff is LaboratoryAssistant labAssistant)
                        {
                            labAssistant.SetAcademicTitle(selectedTitle);
                        }
                    }
                }

                // 4. ОБРАБОТКА СТАТИСТИКИ ОПЕРАЦИЙ (НОВЫЙ ФУНКЦИОНАЛ)
                if (staff is IOperatingStaff operatingStaff &&
                    completedTextBox != null && fatalTextBox != null)
                {
                    if (int.TryParse(completedTextBox.Text, out int newCompleted) &&
                        int.TryParse(fatalTextBox.Text, out int newFatal))
                    {
                        // Проверяем корректность данных
                        if (newCompleted < 0 || newFatal < 0)
                        {
                            MessageBox.Show("Количество операций не может быть отрицательным",
                                          "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }

                        if (newFatal > newCompleted)
                        {
                            MessageBox.Show("Количество неудачных операций не может быть больше общего количества",
                                          "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }

                        // Пытаемся использовать новый метод SetOpStats если он существует
                        var staffType = staff.GetType();
                        var setOpStatsMethod = staffType.GetMethod("SetOpStats");

                        if (setOpStatsMethod != null)
                        {
                            // ВЫЗЫВАЕМ НОВЫЙ МЕТОД ДЛЯ УСТАНОВКИ ЗНАЧЕНИЙ
                            try
                            {
                                setOpStatsMethod.Invoke(staff, new object[] { newCompleted, newFatal });
                            }
                            catch (Exception ex)
                            {
                                // Если метод выбросил исключение, показываем ошибку
                                MessageBox.Show($"Ошибка при установке статистики: {ex.InnerException?.Message ?? ex.Message}",
                                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                                return;
                            }
                        }
                        else
                        {
                            // Если нового метода нет, используем старый UpdateOpStats с вычислением разницы
                            int completedDiff = newCompleted - operatingStaff.CompletedOperations;
                            int fatalDiff = newFatal - operatingStaff.FatalOperations;

                            // Проверяем, не пытаемся ли уменьшить значения
                            if (completedDiff < 0 || fatalDiff < 0)
                            {
                                MessageBox.Show("Нельзя уменьшить количество операций. Текущая версия поддерживает только увеличение.",
                                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                                return;
                            }

                            // Обновляем через старый метод (добавляет разницу)
                            operatingStaff.UpdateOpStats(completedDiff, fatalDiff);
                        }
                    }
                }

                // 5. Обновление отображения
                ShowStaffDetails(staff);
                UpdateStaffList(_allStaff);

                // 6. Закрытие диалога и вывод сообщения
                dialog.Close();
                StatusText.Text = "Данные сотрудника обновлены";
                MessageBox.Show("Изменения сохранены успешно", "Успех",
                              MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Вспомогательный метод для поиска элементов в диалоговом окне
        private T FindVisualChild<T>(DependencyObject parent, string name) where T : FrameworkElement
        {
            if (parent == null) return null;

            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);

                if (child is T element && element.Name == name)
                    return element;

                var foundChild = FindVisualChild<T>(child, name);
                if (foundChild != null)
                    return foundChild;
            }

            return null;
        }

        private void DeleteStaffBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedStaff == null)
            {
                MessageBox.Show("Выберите сотрудника для удаления", "Внимание",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Вы уверены, что хотите удалить сотрудника:\n" +
                                       $"{_selectedStaff.Surname} {_selectedStaff.Name} {_selectedStaff.Patronymic}?",
                                       "Подтверждение удаления",
                                       MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    // Удаляем из всех учреждений
                    foreach (var hospital in _manager.Hospitals)
                    {
                        hospital.StaffService?.DismissStaff(_selectedStaff);
                    }

                    // Удаляем из клиник
                    foreach (var clinic in _manager.GetClinics())
                    {
                        if (clinic is Clinic clinicObj && clinicObj.MedicalStaff.Contains(_selectedStaff))
                        {
                            clinicObj.RemoveStaff(_selectedStaff);
                        }
                    }

                    // Удаляем из лабораторий
                    foreach (var lab in _manager.GetLaboratories())
                    {
                        if (lab is Laboratory labObj && labObj.Staff.Contains(_selectedStaff))
                        {
                            labObj.RemoveStaff(_selectedStaff);
                        }
                    }

                    // Удаляем из общего списка
                    _allStaff.Remove(_selectedStaff);

                    // Обновляем список
                    UpdateStaffList(_allStaff);
                    ShowNoStaffSelected();

                    StatusText.Text = "Сотрудник удален";
                    MessageBox.Show("Сотрудник успешно удален", "Успех",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ToggleActiveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedStaff == null)
            {
                MessageBox.Show("Выберите сотрудника", "Внимание",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _selectedStaff.IsActive = !_selectedStaff.IsActive;

            // Обновляем отображение
            ShowStaffDetails(_selectedStaff);
            UpdateStaffList(_allStaff);

            StatusText.Text = $"Статус изменен на: {(_selectedStaff.IsActive ? "Активен" : "Неактивен")}";
            MessageBox.Show($"Статус сотрудника изменен на: {(_selectedStaff.IsActive ? "✅ Активен" : "❌ Неактивен")}",
                          "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // ===== СОЗДАНИЕ ТЕСТОВОГО ПЕРСОНАЛА =====

        private void CreateTestStaff()
        {
            try
            {
                // Проверяем наличие учреждений
                var hospitals = _manager.Hospitals;
                var clinics = _manager.GetClinics();
                var laboratories = _manager.GetLaboratories();

                if (!hospitals.Any() && (clinics == null || !clinics.Any()) && (laboratories == null || !laboratories.Any()))
                {
                    MessageBox.Show("Сначала создайте учреждения во вкладке 'Учреждения'", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Получаем первое учреждение каждого типа
                var hospital = hospitals.FirstOrDefault();
                var clinic = clinics?.FirstOrDefault();
                var laboratory = laboratories?.FirstOrDefault();

                // 1. СОЗДАЕМ ВРАЧЕЙ

                // Хирург
                var surgeon = new Surgeon(
                    "SUR001",
                    "Петров",
                    "Александр",
                    "Сергеевич",
                    "LIC-SUR-001",
                    120000m
                );
                surgeon.SetAcademicDegree(AcademicDegree.CandidateOfMedicalSciences);
                surgeon.UpdateOpStats(150, 3);
                if (hospital != null) surgeon.AddWorkplace(hospital);
                _allStaff.Add(surgeon);

                // Терапевт
                var therapist = new Therapist(
                    "THER001",
                    "Иванова",
                    "Мария",
                    "Владимировна",
                    "LIC-THER-001",
                    80000m
                );
                therapist.SetAcademicTitle(AcademicTitle.AssistantProfessor);
                if (hospital != null) therapist.AddWorkplace(hospital);
                if (clinic != null) therapist.AddWorkplace(clinic);
                _allStaff.Add(therapist);

                // Радиолог
                var radiologist = new Radiologist(
                    "RAD001",
                    "Сидоров",
                    "Дмитрий",
                    "Алексеевич",
                    "LIC-RAD-001",
                    140000m
                );
                radiologist.UpdateOpStats(500, 2);
                if (hospital != null) radiologist.AddWorkplace(hospital);
                _allStaff.Add(radiologist);

                // 2. СОЗДАЕМ МЕДСЕСТЕР

                var nurse1 = new Nurse(
                    "NUR001",
                    "Козлова",
                    "Ольга",
                    "Ивановна",
                    "Высшая категория",
                    45000m
                );
                if (hospital != null) nurse1.AddWorkplace(hospital);
                _allStaff.Add(nurse1);

                var nurse2 = new Nurse(
                    "NUR002",
                    "Смирнова",
                    "Елена",
                    "Петровна",
                    "Первая категория",
                    40000m
                );
                if (clinic != null) nurse2.AddWorkplace(clinic);
                _allStaff.Add(nurse2);

                // 3. СОЗДАЕМ ЛАБОРАНТОВ

                var labAssistant = new LaboratoryAssistant(
                    "LAB001",
                    "Федоров",
                    "Андрей",
                    "Михайлович",
                    "LIC-LAB-001",
                    60000m
                );
                if (laboratory != null) labAssistant.AddWorkplace(laboratory);
                _allStaff.Add(labAssistant);

                // 4. ДОБАВЛЯЕМ ПЕРСОНАЛ В УЧРЕЖДЕНИЯ

                if (hospital != null)
                {
                    hospital.StaffService?.HireStaff(surgeon);
                    hospital.StaffService?.HireStaff(therapist);
                    hospital.StaffService?.HireStaff(radiologist);
                    hospital.StaffService?.HireStaff(nurse1);
                }

                if (clinic != null && clinic is Clinic clinicObj)
                {
                    clinicObj.AddStaff(therapist);
                    clinicObj.AddStaff(nurse2);
                }

                if (laboratory != null && laboratory is Laboratory labObj)
                {
                    labObj.AddStaff(labAssistant);
                }

                MessageBox.Show($"Создано 6 тестовых сотрудников:\n" +
                              "• Хирург\n• Терапевт\n• Радиолог\n" +
                              "• 2 медсестры\n• Лаборант",
                              "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания персонала: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
