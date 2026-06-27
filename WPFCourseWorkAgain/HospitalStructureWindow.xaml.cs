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
    public partial class HospitalStructureWindow : Window
    {
        private MedicalSystemManager _manager;
        private object _selectedItem;

        public HospitalStructureWindow()
        {
            try
            {
                InitializeComponent();
                InitializeSystem();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка запуска: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void InitializeSystem()
        {
            _manager = MedicalSystemManager.Instance;
            LoadTreeData();
            UpdateStatistics();
            StatusText.Text = "Система загружена";
        }

        private void LoadTreeData()
        {
            try
            {
                InstitutionTree.Items.Clear();

                // Добавляем больницы в дерево
                foreach (var hospital in _manager.Hospitals)
                {
                    var hospitalNode = new TreeViewItem
                    {
                        Header = CreateHospitalHeader(hospital),
                        Tag = hospital,
                        Foreground = Brushes.Black
                    };

                    // Добавляем корпуса больницы
                    foreach (var building in hospital.Buildings)
                    {
                        var buildingNode = new TreeViewItem
                        {
                            Header = CreateBuildingHeader(building),
                            Tag = building,
                            Foreground = Brushes.DarkBlue
                        };

                        // Добавляем отделения корпуса
                        foreach (var department in building.Departments)
                        {
                            var departmentNode = new TreeViewItem
                            {
                                Header = CreateDepartmentHeader(department),
                                Tag = department,
                                Foreground = Brushes.DarkGreen
                            };

                            buildingNode.Items.Add(departmentNode);
                        }

                        hospitalNode.Items.Add(buildingNode);
                    }

                    InstitutionTree.Items.Add(hospitalNode);
                }

                // ДОБАВЬТЕ ЭТОТ КОД - клиники
                foreach (var clinic in _manager.GetClinics())
                {
                    var clinicNode = new TreeViewItem
                    {
                        Header = CreateClinicHeader(clinic),
                        Tag = clinic,
                        Foreground = Brushes.DarkOrange
                    };
                    InstitutionTree.Items.Add(clinicNode);
                }

                // ДОБАВЬТЕ ЭТОТ КОД - лаборатории
                foreach (var laboratory in _manager.GetLaboratories())
                {
                    var labNode = new TreeViewItem
                    {
                        Header = CreateLaboratoryHeader(laboratory),
                        Tag = laboratory,
                        Foreground = Brushes.Purple
                    };
                    InstitutionTree.Items.Add(labNode);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки дерева: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private StackPanel CreateHospitalHeader(Hospital hospital)
        {
            var panel = new StackPanel { Orientation = Orientation.Horizontal };
            panel.Children.Add(new TextBlock { Text = "🏥 ", FontSize = 14 });
            panel.Children.Add(new TextBlock
            {
                Text = hospital.Name,
                FontWeight = FontWeights.Bold,
                FontSize = 14
            });
            panel.Children.Add(new TextBlock
            {
                Text = $" ({hospital.Buildings.Count} корп.)",
                Foreground = Brushes.Gray,
                FontSize = 12
            });
            return panel;
        }

        private StackPanel CreateBuildingHeader(Building building)
        {
            var panel = new StackPanel { Orientation = Orientation.Horizontal };
            panel.Children.Add(new TextBlock { Text = "🏢 ", FontSize = 14 });
            panel.Children.Add(new TextBlock
            {
                Text = building.Name,
                FontSize = 14
            });
            panel.Children.Add(new TextBlock
            {
                Text = $" ({building.Departments.Count} отд.)",
                Foreground = Brushes.Gray,
                FontSize = 12
            });
            return panel;
        }

        private StackPanel CreateDepartmentHeader(IDepartment department)
        {
            var panel = new StackPanel { Orientation = Orientation.Horizontal };
            panel.Children.Add(new TextBlock { Text = "🏥 ", FontSize = 14 });
            panel.Children.Add(new TextBlock
            {
                Text = department.Name,
                FontSize = 14
            });
            var wardCount = department.GetWards()?.Count ?? 0;
            panel.Children.Add(new TextBlock
            {
                Text = $" ({wardCount} пал.)",
                Foreground = Brushes.Gray,
                FontSize = 12
            });
            return panel;
        }

        private void UpdateStatistics()
        {
            HospitalCount.Text = _manager.Hospitals.Count.ToString();
            BuildingCount.Text = _manager.Buildings.Count.ToString();
            DepartmentCount.Text = _manager.GetTotalDepartments().ToString();
        }

        private void InstitutionTree_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            try
            {
                var selectedItem = (e.NewValue as TreeViewItem)?.Tag;
                _selectedItem = selectedItem;

                if (selectedItem == null)
                {
                    ShowNoSelection();
                    return;
                }

                DetailsPanel.Children.Clear();
                NoSelectionText.Visibility = Visibility.Collapsed;

                if (selectedItem is Hospital hospital)
                    ShowHospitalDetails(hospital);
                else if (selectedItem is Building building)
                    ShowBuildingDetails(building);
                else if (selectedItem is Department department)
                    ShowDepartmentDetails(department);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ShowHospitalDetails(Hospital hospital)
        {
            DetailsTitle.Text = $"Больница: {hospital.Name}";

            var panel = new StackPanel();
            AddDetail(panel, "ID:", hospital.ID);
            AddDetail(panel, "Адрес:", hospital.Address);
            AddDetail(panel, "Статус:", hospital.IsActive ? "Активна ✅" : "Неактивна ❌");

            int totalDepartments = hospital.Buildings.Sum(b => b.Departments.Count);
            int totalWards = hospital.Buildings.Sum(b =>
                b.Departments.Sum(d => d.GetWards().Count));
            int totalBeds = hospital.Buildings.Sum(b =>
                b.Departments.Sum(d => d.GetWards().Sum(w => w.TotalBeds)));

            AddSeparator(panel);
            AddDetail(panel, "Корпусов:", hospital.Buildings.Count.ToString());
            AddDetail(panel, "Отделений:", totalDepartments.ToString());
            AddDetail(panel, "Палат:", totalWards.ToString());
            AddDetail(panel, "Всего коек:", totalBeds.ToString());

            AddSeparator(panel);
            var buildingsHeader = new TextBlock
            {
                Text = "Корпуса:",
                FontWeight = FontWeights.Bold,
                FontSize = 14,
                Margin = new Thickness(0, 10, 0, 5)
            };
            panel.Children.Add(buildingsHeader);

            foreach (var building in hospital.Buildings)
            {
                var deptCount = building.Departments.Count;
                var buildingText = new TextBlock
                {
                    Text = $"• {building.Name} ({deptCount} отделений)",
                    Margin = new Thickness(10, 0, 0, 2)
                };
                panel.Children.Add(buildingText);
            }

            DetailsPanel.Children.Add(panel);
        }

        private void ShowBuildingDetails(Building building)
        {
            DetailsTitle.Text = $"Корпус: {building.Name}";

            var panel = new StackPanel();
            AddDetail(panel, "ID:", building.ID);
            AddDetail(panel, "Адрес:", building.Address);
            AddDetail(panel, "Статус:", building.IsActive ? "Активен ✅" : "Неактивен ❌");

            int totalWards = building.Departments.Sum(d => d.GetWards().Count);
            int totalBeds = building.Departments.Sum(d => d.GetWards().Sum(w => w.TotalBeds));

            AddSeparator(panel);
            AddDetail(panel, "Отделений:", building.Departments.Count.ToString());
            AddDetail(panel, "Палат:", totalWards.ToString());
            AddDetail(panel, "Всего коек:", totalBeds.ToString());

            AddSeparator(panel);
            var deptHeader = new TextBlock
            {
                Text = "Отделения:",
                FontWeight = FontWeights.Bold,
                FontSize = 14,
                Margin = new Thickness(0, 10, 0, 5)
            };
            panel.Children.Add(deptHeader);

            foreach (var dept in building.Departments)
            {
                var wardCount = dept.GetWards()?.Count ?? 0;
                var deptText = new TextBlock
                {
                    Text = $"• {dept.Name} ({dept.Specialization}) - {wardCount} палат",
                    Margin = new Thickness(10, 0, 0, 2)
                };
                panel.Children.Add(deptText);
            }

            DetailsPanel.Children.Add(panel);
        }

        private void ShowDepartmentDetails(IDepartment department)
        {
            DetailsTitle.Text = $"Отделение: {department.Name}";

            var panel = new StackPanel();
            AddDetail(panel, "ID:", department.ID);
            AddDetail(panel, "Специализация:", department.Specialization.ToString());
            AddDetail(panel, "Статус:", department.IsActive ? "Активно ✅" : "Неактивно ❌");

            var wards = department.GetWards();
            int totalBeds = wards?.Sum(w => w.TotalBeds) ?? 0;
            int occupiedBeds = wards?.Sum(w => w.BedOccupancy.Count(b => b.Value)) ?? 0;

            AddSeparator(panel);
            AddDetail(panel, "Палат:", wards?.Count.ToString() ?? "0");
            AddDetail(panel, "Всего коек:", totalBeds.ToString());
            AddDetail(panel, "Занято коек:", occupiedBeds.ToString());
            AddDetail(panel, "Свободно коек:", (totalBeds - occupiedBeds).ToString());

            if (wards != null && wards.Any())
            {
                AddSeparator(panel);
                var wardsHeader = new TextBlock
                {
                    Text = "Палаты:",
                    FontWeight = FontWeights.Bold,
                    FontSize = 14,
                    Margin = new Thickness(0, 10, 0, 5)
                };
                panel.Children.Add(wardsHeader);

                foreach (var ward in wards)
                {
                    var occupied = ward.BedOccupancy.Count(b => b.Value);
                    var free = ward.TotalBeds - occupied;
                    var wardText = new TextBlock
                    {
                        Text = $"• Палата {ward.WardNumber}: {ward.TotalBeds} коек ({occupied} занято, {free} свободно)",
                        Margin = new Thickness(10, 0, 0, 2)
                    };
                    panel.Children.Add(wardText);
                }
            }

            DetailsPanel.Children.Add(panel);
        }

        private void ShowNoSelection()
        {
            DetailsTitle.Text = "Выберите элемент";
            DetailsPanel.Children.Clear();
            NoSelectionText.Visibility = Visibility.Visible;
        }

        private void AddDetail(StackPanel panel, string label, string value)
        {
            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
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
                Margin = new Thickness(0, 2, 0, 2)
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

        private void LoadDataBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _manager.LoadData();
                LoadTreeData();
                UpdateStatistics();
                StatusText.Text = "Данные загружены";
                MessageBox.Show("Данные успешно загружены", "Успех",
                              MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                StatusText.Text = $"Ошибка загрузки: {ex.Message}";
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SaveDataBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _manager.SaveData();
                StatusText.Text = "Данные сохранены";
                MessageBox.Show("Данные успешно сохранены", "Успех",
                              MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                StatusText.Text = $"Ошибка сохранения: {ex.Message}";
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void TestDataBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _manager.CreateTestData();
                LoadTreeData();
                UpdateStatistics();
                StatusText.Text = "Тестовые данные созданы";
                MessageBox.Show("Тестовые данные успешно созданы", "Успех",
                              MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                StatusText.Text = $"Ошибка: {ex.Message}";
                MessageBox.Show($"Ошибка создания тестовых данных: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddHospitalBtn_Click(object sender, RoutedEventArgs e)
        {
            ShowAddForm("Больница", new[] { "ID", "Название", "Адрес" }, null);
        }

        private void AddBuildingBtn_Click(object sender, RoutedEventArgs e)
        {
            // Корпус можно добавить только к выбранной больнице
            if (_selectedItem == null || !(_selectedItem is Hospital))
            {
                MessageBox.Show("Выберите больницу, к которой нужно добавить корпус",
                              "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            ShowAddForm("Корпус", new[] { "ID", "Название", "Адрес" }, _selectedItem);
        }

        private void AddDepartmentBtn_Click(object sender, RoutedEventArgs e)
        {
            // Отделение можно добавить только к выбранному корпусу
            if (_selectedItem == null || !(_selectedItem is Building))
            {
                MessageBox.Show("Выберите корпус, в который нужно добавить отделение",
                              "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            ShowAddForm("Отделение", new[] { "ID", "Название", "Специализация" }, _selectedItem);
        }

        private void AddWardBtn_Click(object sender, RoutedEventArgs e)
        {
            // Палату можно добавить только к выбранному отделению
            if (_selectedItem == null || !(_selectedItem is IDepartment))
            {
                MessageBox.Show("Выберите отделение, в которое нужно добавить палату",
                              "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            ShowAddForm("Палата", new[] { "НомерПалаты", "КоличествоКоек" }, _selectedItem);
        }

        private void AddClinicBtn_Click(object sender, RoutedEventArgs e)
        {
            // Клинику можно добавить в корень (не зависит от выбора)
            ShowAddForm("Клиника", new[] { "ID", "Название", "Адрес" }, null);
        }

        private void AddLaboratoryBtn_Click(object sender, RoutedEventArgs e)
        {
            // Лабораторию можно добавить в корень
            ShowAddForm("Лаборатория", new[] { "ID", "Название", "Адрес", "ТипЛаборатории" }, null);
        }

        private void EditSelectedBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedItem == null)
            {
                MessageBox.Show("Выберите элемент для редактирования", "Внимание",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            ShowEditForm(_selectedItem);
        }

        private void DeleteSelectedBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedItem == null)
            {
                MessageBox.Show("Выберите элемент для удаления", "Внимание",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Вы уверены, что хотите удалить выбранный элемент?",
                                       "Подтверждение удаления",
                                       MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                DeleteSelectedItem(_selectedItem);
            }
        }

        private void ShowAddForm(string type, string[] fields, object parentItem)
        {
            AddFormPanel.Visibility = Visibility.Visible;
            AddFormTitle.Text = $"Добавить {type.ToLower()}";
            AddFormPanel.Tag = new { Type = type, Parent = parentItem };
            AddFormFields.Children.Clear();

            foreach (var field in fields)
            {
                var label = new TextBlock
                {
                    Text = field + ":",
                    FontWeight = FontWeights.Bold,
                    Margin = new Thickness(0, 5, 0, 2)
                };
                AddFormFields.Children.Add(label);

                Control inputControl;

                if (field == "Специализация")
                {
                    var comboBox = new ComboBox
                    {
                        Margin = new Thickness(0, 0, 0, 10),
                        Height = 25,
                        Tag = field
                    };
                    foreach (var spec in Enum.GetValues(typeof(SpecializationDep)))
                    {
                        comboBox.Items.Add(spec.ToString());
                    }
                    comboBox.SelectedIndex = 0;
                    inputControl = comboBox;
                }
                else if (field == "ТипЛаборатории")
                {
                    var comboBox = new ComboBox
                    {
                        Margin = new Thickness(0, 0, 0, 10),
                        Height = 25,
                        Tag = field
                    };
                    foreach (var labType in Enum.GetValues(typeof(LabProfileType)))
                    {
                        comboBox.Items.Add(labType.ToString());
                    }
                    comboBox.SelectedIndex = 0;
                    inputControl = comboBox;
                }
                else
                {
                    inputControl = new TextBox
                    {
                        Margin = new Thickness(0, 0, 0, 10),
                        Height = 25,
                        Tag = field
                    };
                }

                AddFormFields.Children.Add(inputControl);
            }
        }

        private bool ValidateFormData(Dictionary<string, string> formData, string type)
        {
            foreach (var field in formData)
            {
                if (string.IsNullOrWhiteSpace(field.Value))
                {
                    MessageBox.Show($"Поле '{field.Key}' не может быть пустым",
                                  "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
            }

            // Специфичные проверки для каждого типа
            switch (type)
            {
                case "Палата":
                    if (!int.TryParse(formData["НомерПалаты"], out int wardNumber) || wardNumber <= 0)
                    {
                        MessageBox.Show("Номер палаты должен быть положительным числом",
                                      "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                        return false;
                    }
                    if (!int.TryParse(formData["КоличествоКоек"], out int bedCount) || bedCount <= 0)
                    {
                        MessageBox.Show("Количество коек должно быть положительным числом",
                                      "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                        return false;
                    }
                    break;

                case "Лаборатория":
                    if (!Enum.TryParse(formData["ТипЛаборатории"], out LabProfileType labType))
                    {
                        MessageBox.Show("Неверный тип лаборатории",
                                      "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                        return false;
                    }
                    break;

                case "Отделение":
                    if (!Enum.TryParse(formData["Специализация"], out SpecializationDep specialization))
                    {
                        MessageBox.Show("Неверная специализация отделения",
                                      "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                        return false;
                    }
                    break;
            }

            return true;
        }

        private void ConfirmAddBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var formInfo = AddFormPanel.Tag as dynamic;
                string type = formInfo.Type;
                object parent = formInfo.Parent;

                var formData = new Dictionary<string, string>();
                foreach (var child in AddFormFields.Children)
                {
                    if (child is TextBlock label && label.Text.EndsWith(":"))
                    {
                        string fieldName = label.Text.TrimEnd(':');
                        var input = AddFormFields.Children
                            .OfType<Control>()
                            .FirstOrDefault(c => c.Tag?.ToString() == fieldName);

                        if (input != null)
                        {
                            string value = input is TextBox textBox ? textBox.Text
                                         : input is ComboBox combo ? combo.SelectedItem?.ToString()
                                         : "";
                            formData[fieldName] = value;
                        }
                    }
                }

                // ВАЛИДАЦИЯ ДАННЫХ
                if (!ValidateFormData(formData, type))
                {
                    return; // Если валидация не прошла, прерываем операцию
                }

                switch (type)
                {
                    case "Больница":
                        var hospital = new Hospital(
                            formData["ID"],
                            formData["Название"],
                            formData["Адрес"]
                        );
                        _manager.AddHospital(hospital);
                        break;

                    case "Клиника":
                        var clinic = new Clinic(
                            formData["ID"],
                            formData["Название"],
                            formData["Адрес"]
                        );
                        _manager.AddClinic(clinic);
                        break;

                    case "Лаборатория":
                        // ИСПРАВЛЕНО: Используем правильное имя поля
                        if (Enum.TryParse(formData["ТипЛаборатории"], out LabProfileType labType))
                        {
                            var laboratory = new Laboratory(
                                formData["ID"],
                                formData["Название"],
                                formData["Адрес"],
                                labType
                            );
                            _manager.AddLaboratory(laboratory);
                        }
                        else
                        {
                            MessageBox.Show("Ошибка: неверный тип лаборатории", "Ошибка",
                                          MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }
                        break;

                    case "Корпус":
                        if (parent is Hospital parentHospital)
                        {
                            var building = new Building(
                                formData["ID"],
                                formData["Название"],
                                formData["Адрес"]
                            );
                            parentHospital.AddBuilding(building);
                            _manager.AddBuilding(building);
                        }
                        else
                        {
                            MessageBox.Show("Ошибка: нельзя добавить корпус к этому элементу", "Ошибка",
                                          MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }
                        break;

                    case "Отделение":
                        if (parent is Building parentBuilding)
                        {
                            if (Enum.TryParse(formData["Специализация"], out SpecializationDep specialization))
                            {
                                var department = new Department(
                                    formData["ID"],
                                    formData["Название"],
                                    specialization
                                );
                                parentBuilding.AddDepartment(department);
                            }
                            else
                            {
                                MessageBox.Show("Ошибка: неверная специализация", "Ошибка",
                                              MessageBoxButton.OK, MessageBoxImage.Error);
                                return;
                            }
                        }
                        else
                        {
                            MessageBox.Show("Ошибка: нельзя добавить отделение к этому элементу", "Ошибка",
                                          MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }
                        break;

                    case "Палата":
                        if (parent is IDepartment parentDepartment)
                        {
                            if (int.TryParse(formData["НомерПалаты"], out int wardNumber) &&
                                int.TryParse(formData["КоличествоКоек"], out int totalBeds))
                            {
                                var ward = new Ward(wardNumber, totalBeds);
                                parentDepartment.AddWard(ward);
                            }
                            else
                            {
                                MessageBox.Show("Ошибка: неверный номер палаты или количество коек", "Ошибка",
                                              MessageBoxButton.OK, MessageBoxImage.Error);
                                return;
                            }
                        }
                        else
                        {
                            MessageBox.Show("Ошибка: нельзя добавить палату к этому элементу", "Ошибка",
                                          MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }
                        break;
                }

                LoadTreeData();
                UpdateStatistics();
                AddFormPanel.Visibility = Visibility.Collapsed;
                StatusText.Text = $"{type} успешно добавлена";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelAddBtn_Click(object sender, RoutedEventArgs e)
        {
            AddFormPanel.Visibility = Visibility.Collapsed;
        }

        private void DeleteSelectedItem(object itemToDelete)
        {
            try
            {
                if (itemToDelete is Hospital hospitalToDelete)
                {
                    _manager.Hospitals.Remove(hospitalToDelete);
                }
                else if (itemToDelete is Clinic clinicToDelete)
                {
                    // Удалить клинику
                    var clinics = _manager.GetClinics();
                    clinics?.Remove(clinicToDelete);
                }
                else if (itemToDelete is Laboratory laboratoryToDelete)
                {
                    // Удалить лабораторию
                    var laboratories = _manager.GetLaboratories();
                    laboratories?.Remove(laboratoryToDelete);
                }
                else if (itemToDelete is Building buildingToDelete)
                {
                    _manager.Buildings.Remove(buildingToDelete);
                    // Также удалить из всех больниц
                    foreach (var hosp in _manager.Hospitals)
                    {
                        hosp.RemoveBuilding(buildingToDelete);
                    }
                }
                else if (itemToDelete is Department departmentToDelete)
                {
                    // Найти корпус, содержащий это отделение
                    foreach (var building in _manager.Buildings)
                    {
                        if (building.Departments.Contains(departmentToDelete))
                        {
                            building.Departments.Remove(departmentToDelete);
                            break;
                        }
                    }
                }
                else if (itemToDelete is Ward wardToDelete)
                {
                    // Найти отделение, содержащее эту палату
                    foreach (var building in _manager.Buildings)
                    {
                        foreach (var department in building.Departments)
                        {
                            var wards = department.GetWards();
                            if (wards.Contains(wardToDelete))
                            {
                                wards.Remove(wardToDelete);
                                break;
                            }
                        }
                    }
                }

                LoadTreeData();
                UpdateStatistics();
                StatusText.Text = "Элемент успешно удалён";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ShowEditForm(object itemToEdit)
        {
            AddFormPanel.Visibility = Visibility.Visible;
            AddFormFields.Children.Clear();

            if (itemToEdit is Hospital hospitalToEdit)
            {
                AddFormTitle.Text = $"Редактировать больницу: {hospitalToEdit.Name}";
                AddFormPanel.Tag = new { Type = "Больница", Item = hospitalToEdit };

                AddFormField("Название", hospitalToEdit.Name);
                AddFormField("Адрес", hospitalToEdit.Address);
            }
            else if (itemToEdit is Clinic clinicToEdit)
            {
                AddFormTitle.Text = $"Редактировать клинику: {clinicToEdit.Name}";
                AddFormPanel.Tag = new { Type = "Клиника", Item = clinicToEdit };

                AddFormField("Название", clinicToEdit.Name);
                AddFormField("Адрес", clinicToEdit.Address);
            }
            else if (itemToEdit is Laboratory laboratoryToEdit)
            {
                AddFormTitle.Text = $"Редактировать лабораторию: {laboratoryToEdit.Name}";
                AddFormPanel.Tag = new { Type = "Лаборатория", Item = laboratoryToEdit };

                AddFormField("Название", laboratoryToEdit.Name);
                AddFormField("Адрес", laboratoryToEdit.Address);

                // Для типа лаборатории нужен ComboBox
                var label = new TextBlock
                {
                    Text = "Тип лаборатории:",
                    FontWeight = FontWeights.Bold,
                    Margin = new Thickness(0, 5, 0, 2)
                };
                AddFormFields.Children.Add(label);

                var comboBox = new ComboBox
                {
                    Margin = new Thickness(0, 0, 0, 10),
                    Height = 25,
                    Tag = "Тип лаборатории"
                };
                foreach (var labType in Enum.GetValues(typeof(LabProfileType)))
                {
                    comboBox.Items.Add(labType.ToString());
                }
                comboBox.SelectedItem = laboratoryToEdit.ProfileType.ToString();
                AddFormFields.Children.Add(comboBox);
            }
            else if (itemToEdit is Building buildingToEdit)
            {
                AddFormTitle.Text = $"Редактировать корпус: {buildingToEdit.Name}";
                AddFormPanel.Tag = new { Type = "Корпус", Item = buildingToEdit };

                AddFormField("Название", buildingToEdit.Name);
                AddFormField("Адрес", buildingToEdit.Address);
            }
            else if (itemToEdit is Department departmentToEdit)
            {
                AddFormTitle.Text = $"Редактировать отделение: {departmentToEdit.Name}";
                AddFormPanel.Tag = new { Type = "Отделение", Item = departmentToEdit };

                AddFormField("Название", departmentToEdit.Name);

                // Для специализации нужен ComboBox
                var label = new TextBlock
                {
                    Text = "Специализация:",
                    FontWeight = FontWeights.Bold,
                    Margin = new Thickness(0, 5, 0, 2)
                };
                AddFormFields.Children.Add(label);

                var comboBox = new ComboBox
                {
                    Margin = new Thickness(0, 0, 0, 10),
                    Height = 25,
                    Tag = "Специализация"
                };
                foreach (var spec in Enum.GetValues(typeof(SpecializationDep)))
                {
                    comboBox.Items.Add(spec.ToString());
                }
                comboBox.SelectedItem = departmentToEdit.Specialization.ToString();
                AddFormFields.Children.Add(comboBox);
            }
            else if (itemToEdit is Ward wardToEdit)
            {
                AddFormTitle.Text = $"Редактировать палату №{wardToEdit.WardNumber}";
                AddFormPanel.Tag = new { Type = "Палата", Item = wardToEdit };

                AddFormField("Номер палаты", wardToEdit.WardNumber.ToString());
                AddFormField("Количество коек", wardToEdit.TotalBeds.ToString());
            }

            // Изменим кнопку подтверждения на "Сохранить"
            ConfirmAddBtn.Content = "Сохранить";
        }

        private void AddFormField(string labelText, string defaultValue)
        {
            var label = new TextBlock
            {
                Text = labelText + ":",
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 5, 0, 2)
            };
            AddFormFields.Children.Add(label);

            var textBox = new TextBox
            {
                Text = defaultValue,
                Margin = new Thickness(0, 0, 0, 10),
                Height = 25,
                Tag = labelText
            };
            AddFormFields.Children.Add(textBox);
        }

        private StackPanel CreateClinicHeader(Clinic clinic)
        {
            var panel = new StackPanel { Orientation = Orientation.Horizontal };
            panel.Children.Add(new TextBlock { Text = "🏢 ", FontSize = 14 });
            panel.Children.Add(new TextBlock
            {
                Text = clinic.Name,
                FontWeight = FontWeights.Bold,
                FontSize = 14
            });
            panel.Children.Add(new TextBlock
            {
                Text = $" ({clinic.MedicalStaff.Count} персонал)",
                Foreground = Brushes.Gray,
                FontSize = 12
            });
            return panel;
        }

        private StackPanel CreateLaboratoryHeader(Laboratory laboratory)
        {
            var panel = new StackPanel { Orientation = Orientation.Horizontal };
            panel.Children.Add(new TextBlock { Text = "🧪 ", FontSize = 14 });
            panel.Children.Add(new TextBlock
            {
                Text = laboratory.Name,
                FontWeight = FontWeights.Bold,
                FontSize = 14
            });
            panel.Children.Add(new TextBlock
            {
                Text = $" ({laboratory.ProfileType})",
                Foreground = Brushes.Gray,
                FontSize = 12
            });
            return panel;
        }
    }
}
