using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Windows.Media;
using System.Windows;
using System.Windows.Controls;
using WPFCourseWork.Enums;
using WPFCourseWork.Interfaces;
using WPFCourseWork.Models;
using WPFCourseWork.Services;

namespace WPFCourseWorkAgain
{
    public partial class PatientManagementWindow : Window
    {
        private MedicalSystemManager _manager;
        private PatientAttachmentManager _patientManager;
        private List<IPatient> _allPatients;
        private IPatient _selectedPatient;

        // Вспомогательные классы для отображения
        private class PatientDisplayItem
        {
            public IPatient Patient { get; set; }
            public string FullName => $"{Patient.Surname} {Patient.Name} {Patient.Patronymic}";
            public int Age => DateTime.Now.Year - Patient.BirthDate.Year;
            public string InstitutionName { get; set; }
        }

        public PatientManagementWindow()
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
            try
            {
                _manager = MedicalSystemManager.Instance;

                // Проверяем, инициализирован ли MedicalSystemManager
                if (_manager == null)
                {
                    throw new InvalidOperationException("MedicalSystemManager не инициализирован");
                }

                _patientManager = PatientAttachmentManager.Instance;

                // Проверяем, инициализирован ли PatientAttachmentManager
                if (_patientManager == null)
                {
                    throw new InvalidOperationException("PatientAttachmentManager не инициализирован");
                }

                LoadPatients();
                UpdateStatistics();
                StatusText.Text = "Система загружена";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации системы: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
                Close(); // Закрываем окно при критической ошибке
            }
        }

        private void LoadPatients()
        {
            try
            {
                // Проверяем, что менеджер инициализирован
                if (_manager == null)
                {
                    MessageBox.Show("Системный менеджер не инициализирован", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                _allPatients = new List<IPatient>();

                // Создаем тестовых пациентов
                CreateTestPatients();

                // Заполняем список пациентов
                UpdatePatientsList(_allPatients);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пациентов: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CreateTestPatients()
        {
            try
            {
                // Проверяем менеджер
                if (_manager == null || _patientManager == null)
                {
                    return;
                }

                // Создаем тестовых пациентов
                var patient1 = new Patient("PAT001", "Иванов", "Иван", "Иванович",
                                          new DateTime(1980, 5, 15), "INS001");
                var patient2 = new Patient("PAT002", "Петрова", "Мария", "Сергеевна",
                                          new DateTime(1990, 8, 22), "INS002");
                var patient3 = new Patient("PAT003", "Сидоров", "Алексей", "Петрович",
                                          new DateTime(1975, 3, 10), "INS003");

                _allPatients.Add(patient1);
                _allPatients.Add(patient2);
                _allPatients.Add(patient3);

                // Получаем учреждения с проверкой на null
                var hospitals = _manager.Hospitals;
                var clinics = _manager.GetClinics();

                // Создаем тестовые истории болезней только если есть учреждения
                if (hospitals != null && hospitals.Any())
                {
                    var hospital = hospitals.FirstOrDefault();
                    if (hospital != null)
                    {
                        GenerateTestTreatmentRecord(patient1, hospital);
                    }
                }

                if (clinics != null && clinics.Any())
                {
                    var clinic = clinics.FirstOrDefault();
                    if (clinic != null)
                    {
                        try
                        {
                            _patientManager.Attach(patient2, clinic);
                        }
                        catch (Exception ex)
                        {
                            // Логируем ошибку, но не прерываем работу
                            Console.WriteLine($"Ошибка прикрепления пациента: {ex.Message}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания тестовых пациентов: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void GenerateTestTreatmentRecord(IPatient patient, Hospital hospital)
        {
            try
            {
                // Создаем тестовый диагноз
                var diagnosis = new Diagnosis("J10.1", "Грипп", "Грипп с другими респираторными проявлениями",
                                            SpecializationDep.GeneralMedicineDep);

                // Генерируем историю болезни
                var record = TreatmentRecordGenerator.GenerateTreatmentRecord(
                    patient: patient,
                    institution: hospital as IMedInstitution,
                    diagnosis: diagnosis,
                    doctors: new List<IMedicalStaff>(), // Пока пусто, добавим врачей позже
                    daysInTreatment: 7
                );

                patient.TreatmentHistory.Add(record);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания истории болезни: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdatePatientsList(List<IPatient> patients)
        {
            try
            {
                PatientsList.Items.Clear();

                if (patients == null || !patients.Any())
                {
                    return;
                }

                foreach (var patient in patients)
                {
                    if (patient == null) continue;

                    string institutionName = "Не прикреплен";

                    // Проверяем наличие менеджера перед использованием
                    if (_patientManager != null)
                    {
                        try
                        {
                            var clinic = _patientManager.GetClinicForPatient(patient);
                            if (clinic != null)
                            {
                                institutionName = clinic.Name;
                            }
                        }
                        catch
                        {
                            // Игнорируем ошибки при получении клиники
                        }
                    }

                    // Проверяем наличие больниц перед использованием
                    if (_manager?.Hospitals != null)
                    {
                        foreach (var hospital in _manager.Hospitals)
                        {
                            if (hospital?.PatientService?.HasPatient(patient) == true)
                            {
                                institutionName = $"🏥 {hospital.Name}";
                                break;
                            }
                        }
                    }

                    PatientsList.Items.Add(new PatientDisplayItem
                    {
                        Patient = patient,
                        InstitutionName = institutionName
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка обновления списка пациентов: {ex.Message}");
            }
        }

        private void UpdateStatistics()
        {
            try
            {
                TotalPatientsCount.Text = _allPatients.Count.ToString();

                // Считаем госпитализированных
                int hospitalized = 0;
                foreach (var hospital in _manager.Hospitals)
                {
                    hospitalized += hospital.PatientService?.GetActivePlacements()?.Count ?? 0;
                }
                HospitalizedCount.Text = hospitalized.ToString();

                // Считаем прикрепленных к клиникам через PatientAttachmentManager
                int clinicPatients = 0;
                foreach (var patient in _allPatients)
                {
                    if (_patientManager.GetClinicForPatient(patient) != null)
                    {
                        clinicPatients++;
                    }
                }
                ClinicPatientsCount.Text = clinicPatients.ToString();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка обновления статистики: {ex.Message}");
            }
        }

        // ===== ОБРАБОТЧИКИ СОБЫТИЙ =====

        private void PatientsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                var selectedItem = PatientsList.SelectedItem as PatientDisplayItem;
                _selectedPatient = selectedItem?.Patient;

                if (_selectedPatient == null)
                {
                    ShowNoPatientSelected();
                    return;
                }

                ShowPatientDetails(_selectedPatient);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ShowPatientDetails(IPatient patient)
        {
            PatientInfoTitle.Text = $"Пациент: {patient.Surname} {patient.Name}";

            // Основная информация
            ShowBasicInfo(patient);

            // Диагнозы (новая вкладка)
            ShowDiagnosesTab(patient);

            // История болезни
            ShowMedicalHistory(patient);

            // Анализы
            ShowAnalyses(patient);

            // Назначения
            ShowPrescriptions(patient);

            // Процедуры
            ShowProcedures(patient);
        }

        private void ShowBasicInfo(IPatient patient)
        {
            BasicInfoPanel.Children.Clear();
            NoPatientSelectedText.Visibility = Visibility.Collapsed;

            var panel = new StackPanel();

            AddDetail(panel, "ID:", patient.ID);
            AddDetail(panel, "ФИО:", $"{patient.Surname} {patient.Name} {patient.Patronymic}");
            AddDetail(panel, "Дата рождения:", patient.BirthDate.ToString("dd.MM.yyyy"));
            AddDetail(panel, "Возраст:", (DateTime.Now.Year - patient.BirthDate.Year).ToString());
            AddDetail(panel, "Страховой номер:", patient.InsuranceNumber);

            // Информация о прикреплении к клинике
            var clinic = _patientManager.GetClinicForPatient(patient);
            if (clinic != null)
            {
                AddDetail(panel, "Прикреплен к клинике:", $"🏢 {clinic.Name}");
                AddDetail(panel, "Адрес клиники:", clinic.Address);

                // Кнопка для открепления
                var detachButton = new Button
                {
                    Content = "🚫 Открепить от клиники",
                    Margin = new Thickness(0, 10, 0, 0),
                    Height = 30,
                    Background = Brushes.LightCoral
                };
                detachButton.Click += (s, e) =>
                {
                    try
                    {
                        var result = MessageBox.Show(
                            $"Вы уверены, что хотите открепить пациента от клиники '{clinic.Name}'?",
                            "Подтверждение открепления",
                            MessageBoxButton.YesNo,
                            MessageBoxImage.Warning);

                        if (result == MessageBoxResult.Yes)
                        {
                            _patientManager.Detach(patient);
                            ShowBasicInfo(patient); // Обновляем информацию
                            UpdatePatientsList(_allPatients);
                            UpdateStatistics();
                            StatusText.Text = "Пациент откреплен от клиники";
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка открепления: {ex.Message}", "Ошибка",
                                      MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                };
                panel.Children.Add(detachButton);
            }
            else
            {
                AddDetail(panel, "Прикреплен к клинике:", "Не прикреплен");

                // Кнопка для прикрепления
                var attachButton = new Button
                {
                    Content = "🏢 Прикрепить к клинике",
                    Margin = new Thickness(0, 10, 0, 0),
                    Height = 30,
                    Background = Brushes.LightGreen
                };
                attachButton.Click += (s, e) =>
                {
                    ShowClinicAttachmentForm();
                };
                panel.Children.Add(attachButton);
            }

            // Разделитель
            var separator = new Separator
            {
                Margin = new Thickness(0, 10, 0, 10)
            };
            panel.Children.Add(separator);

            // Информация о госпитализации (если есть)
            bool isHospitalized = false;
            foreach (var hospital in _manager.Hospitals)
            {
                if (hospital.PatientService?.HasPatient(patient) == true)
                {
                    AddDetail(panel, "Находится в больнице:", $"🏥 {hospital.Name}");
                    isHospitalized = true;
                    break;
                }
            }

            if (!isHospitalized)
            {
                AddDetail(panel, "Статус госпитализации:", "Не госпитализирован");
            }

            BasicInfoPanel.Children.Add(panel);
        }

        private void ShowMedicalHistory(IPatient patient)
        {
            MedicalHistoryPanel.Children.Clear();

            if (patient.TreatmentHistory == null || !patient.TreatmentHistory.Any())
            {
                var noHistoryText = new TextBlock
                {
                    Text = "История болезни отсутствует",
                    FontStyle = FontStyles.Italic,
                    Foreground = Brushes.Gray,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Margin = new Thickness(0, 20, 0, 0)
                };
                MedicalHistoryPanel.Children.Add(noHistoryText);
                return;
            }

            // Заголовок с количеством записей
            var header = new TextBlock
            {
                Text = $"Записей в истории болезни: {patient.TreatmentHistory.Count}",
                FontWeight = FontWeights.Bold,
                FontSize = 14,
                Margin = new Thickness(0, 0, 0, 10)
            };
            MedicalHistoryPanel.Children.Add(header);

            foreach (var record in patient.TreatmentHistory)
            {
                var recordPanel = new Border
                {
                    BorderBrush = Brushes.LightGray,
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(5),
                    Margin = new Thickness(0, 0, 0, 10),
                    Padding = new Thickness(10),
                    Background = Brushes.White
                };

                var content = new StackPanel();

                // Заголовок записи
                var recordHeader = new TextBlock
                {
                    Text = $"📋 Запись от {record.StartDate:dd.MM.yyyy}",
                    FontWeight = FontWeights.Bold,
                    Margin = new Thickness(0, 0, 0, 5)
                };
                content.Children.Add(recordHeader);

                // Учреждение
                AddDetail(content, "Учреждение:", record.MedInstitution?.Name ?? "Не указано");

                // Диагнозы (главная информация)
                if (record.Diagnoses.Any())
                {
                    var diagnosesHeader = new TextBlock
                    {
                        Text = "Диагнозы:",
                        FontWeight = FontWeights.Bold,
                        Margin = new Thickness(0, 5, 0, 2)
                    };
                    content.Children.Add(diagnosesHeader);

                    foreach (var diagnosis in record.Diagnoses)
                    {
                        var diagnosisText = new TextBlock
                        {
                            Text = $"• {diagnosis.Code} - {diagnosis.Name}",
                            Margin = new Thickness(10, 0, 0, 2),
                            TextWrapping = TextWrapping.Wrap
                        };
                        content.Children.Add(diagnosisText);

                        if (!string.IsNullOrEmpty(diagnosis.Description))
                        {
                            var descText = new TextBlock
                            {
                                Text = $"  Описание: {diagnosis.Description}",
                                FontStyle = FontStyles.Italic,
                                Margin = new Thickness(15, 0, 0, 2),
                                Foreground = Brushes.DarkGray,
                                TextWrapping = TextWrapping.Wrap
                            };
                            content.Children.Add(descText);
                        }
                    }
                }

                // Статистика
                var separator = new Separator { Margin = new Thickness(0, 10, 0, 5) };
                content.Children.Add(separator);

                var statsGrid = new Grid();
                statsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                statsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                statsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

                var prescriptionsText = new TextBlock
                {
                    Text = $"💊 {record.Prescriptions.Count}",
                    HorizontalAlignment = HorizontalAlignment.Center
                };
                Grid.SetColumn(prescriptionsText, 0);

                var proceduresText = new TextBlock
                {
                    Text = $"⚕️ {record.Procedures.Count}",
                    HorizontalAlignment = HorizontalAlignment.Center
                };
                Grid.SetColumn(proceduresText, 1);

                var analysesText = new TextBlock
                {
                    Text = $"🧪 {record.Analyses.Count}",
                    HorizontalAlignment = HorizontalAlignment.Center
                };
                Grid.SetColumn(analysesText, 2);

                statsGrid.Children.Add(prescriptionsText);
                statsGrid.Children.Add(proceduresText);
                statsGrid.Children.Add(analysesText);

                content.Children.Add(statsGrid);

                recordPanel.Child = content;
                MedicalHistoryPanel.Children.Add(recordPanel);
            }
        }

        private void ShowAnalyses(IPatient patient)
        {
            AnalysesPanel.Children.Clear();

            // Собираем все анализы из истории болезни
            var allAnalyses = new List<IAnalysis>();
            foreach (var record in patient.TreatmentHistory)
            {
                allAnalyses.AddRange(record.Analyses);
            }

            if (!allAnalyses.Any())
            {
                var noAnalysesText = new TextBlock
                {
                    Text = "Анализы отсутствуют",
                    FontStyle = FontStyles.Italic,
                    Foreground = Brushes.Gray,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Margin = new Thickness(0, 20, 0, 0)
                };
                AnalysesPanel.Children.Add(noAnalysesText);
                return;
            }

            foreach (var analysis in allAnalyses)
            {
                var analysisPanel = new Border
                {
                    BorderBrush = Brushes.LightBlue,
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(5),
                    Margin = new Thickness(0, 0, 0, 10),
                    Padding = new Thickness(10),
                    Background = Brushes.AliceBlue
                };

                var content = new StackPanel();

                AddDetail(content, "Анализ:", analysis.Name);
                AddDetail(content, "Тип:", analysis.Type.ToString());
                AddDetail(content, "Дата заказа:", analysis.OrderDate.ToString("dd.MM.yyyy"));
                AddDetail(content, "Дата результата:", analysis.ResultDate?.ToString("dd.MM.yyyy") ?? "Не готов");
                AddDetail(content, "Результат:", analysis.Results);

                analysisPanel.Child = content;
                AnalysesPanel.Children.Add(analysisPanel);
            }
        }

        private void ShowPrescriptions(IPatient patient)
        {
            PrescriptionsPanel.Children.Clear();

            // Собираем все назначения из истории болезни
            var allPrescriptions = new List<IPrescription>();
            foreach (var record in patient.TreatmentHistory)
            {
                allPrescriptions.AddRange(record.Prescriptions);
            }

            if (!allPrescriptions.Any())
            {
                var noPrescriptionsText = new TextBlock
                {
                    Text = "Назначения отсутствуют",
                    FontStyle = FontStyles.Italic,
                    Foreground = Brushes.Gray,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Margin = new Thickness(0, 20, 0, 0)
                };
                PrescriptionsPanel.Children.Add(noPrescriptionsText);
                return;
            }

            foreach (var prescription in allPrescriptions)
            {
                var prescriptionPanel = new Border
                {
                    BorderBrush = Brushes.LightGreen,
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(5),
                    Margin = new Thickness(0, 0, 0, 10),
                    Padding = new Thickness(10),
                    Background = Brushes.Honeydew
                };

                var content = new StackPanel();

                AddDetail(content, "Лекарство:", prescription.Medication);
                AddDetail(content, "Дозировка:", prescription.Dosage);
                AddDetail(content, "Инструкция:", prescription.Instructions);
                AddDetail(content, "Дата:", prescription.Date.ToString("dd.MM.yyyy"));
                AddDetail(content, "Врач:", $"{prescription.Doctor?.Surname} {prescription.Doctor?.Name}");

                prescriptionPanel.Child = content;
                PrescriptionsPanel.Children.Add(prescriptionPanel);
            }
        }

        private void ShowProcedures(IPatient patient)
        {
            ProceduresPanel.Children.Clear();

            // Собираем все процедуры из истории болезни
            var allProcedures = new List<IProcedure>();
            foreach (var record in patient.TreatmentHistory)
            {
                allProcedures.AddRange(record.Procedures);
            }

            if (!allProcedures.Any())
            {
                var noProceduresText = new TextBlock
                {
                    Text = "Процедуры отсутствуют",
                    FontStyle = FontStyles.Italic,
                    Foreground = Brushes.Gray,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Margin = new Thickness(0, 20, 0, 0)
                };
                ProceduresPanel.Children.Add(noProceduresText);
                return;
            }

            foreach (var procedure in allProcedures)
            {
                var procedurePanel = new Border
                {
                    BorderBrush = Brushes.LightGoldenrodYellow,
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(5),
                    Margin = new Thickness(0, 0, 0, 10),
                    Padding = new Thickness(10),
                    Background = Brushes.LemonChiffon
                };

                var content = new StackPanel();

                AddDetail(content, "Описание:", procedure.Description);
                AddDetail(content, "Результат:", procedure.Result);
                AddDetail(content, "Дата:", procedure.Date.ToString("dd.MM.yyyy"));
                AddDetail(content, "Врач:", $"{procedure.PerformingDoctor?.Surname} {procedure.PerformingDoctor?.Name}");

                procedurePanel.Child = content;
                ProceduresPanel.Children.Add(procedurePanel);
            }
        }

        private void ShowNoPatientSelected()
        {
            PatientInfoTitle.Text = "Выберите пациента";
            BasicInfoPanel.Children.Clear();
            MedicalHistoryPanel.Children.Clear();
            AnalysesPanel.Children.Clear();
            PrescriptionsPanel.Children.Clear();
            ProceduresPanel.Children.Clear();

            NoPatientSelectedText.Visibility = Visibility.Visible;
        }

        // Вспомогательный метод для добавления деталей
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
                Margin = new Thickness(0, 2, 0, 2),
                TextWrapping = TextWrapping.Wrap
            };
            Grid.SetColumn(valueText, 1);

            grid.Children.Add(labelText);
            grid.Children.Add(valueText);
            panel.Children.Add(grid);
        }

        // ===== ОБРАБОТЧИКИ КНОПОК =====

        private void AddPatientBtn_Click(object sender, RoutedEventArgs e)
        {
            ShowAddForm("Пациент", new[] { "ID", "Фамилия", "Имя", "Отчество", "ДатаРождения", "СтраховойНомер" }, null);
        }

        private void AttachToHospitalBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedPatient == null)
            {
                MessageBox.Show("Выберите пациента", "Внимание",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Показываем форму для выбора больницы и диагноза
            ShowHospitalAdmissionForm();
        }

        private void AttachToClinicBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedPatient == null)
            {
                MessageBox.Show("Выберите пациента", "Внимание",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            ShowClinicAttachmentForm();
        }

        private void AddDiagnosisBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedPatient == null)
            {
                MessageBox.Show("Выберите пациента", "Внимание",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            ShowAddDiagnosisForm();
        }

        private void ShowAddDiagnosisForm()
        {
            try
            {
                AddFormPanel.Visibility = Visibility.Visible;
                AddFormTitle.Text = "Добавить диагноз пациенту";

                // ИСПРАВЛЕНО: Создаем кортеж
                AddFormPanel.Tag = Tuple.Create("ДиагнозПациенту", (object)null, _selectedPatient);

                AddFormFields.Children.Clear();

                // Поле выбора диагноза из существующих
                var diagnosisLabel = new TextBlock
                {
                    Text = "Диагноз:",
                    FontWeight = FontWeights.Bold,
                    Margin = new Thickness(0, 5, 0, 2)
                };
                AddFormFields.Children.Add(diagnosisLabel);

                var diagnosisComboBox = new ComboBox
                {
                    Margin = new Thickness(0, 0, 0, 10),
                    Height = 25,
                    Tag = "Диагноз",
                    DisplayMemberPath = "DisplayName"
                };

                // Загружаем существующие диагнозы
                var diagnoses = GetAvailableDiagnoses();
                foreach (var diagnosis in diagnoses)
                {
                    diagnosisComboBox.Items.Add(new
                    {
                        Diagnosis = diagnosis,
                        DisplayName = $"{diagnosis.Code} - {diagnosis.Name}"
                    });
                }

                if (diagnosisComboBox.Items.Count > 0)
                {
                    diagnosisComboBox.SelectedIndex = 0;
                }

                AddFormFields.Children.Add(diagnosisComboBox);

                // Дополнительные поля
                var dateLabel = new TextBlock
                {
                    Text = "Дата установления диагноза:",
                    FontWeight = FontWeights.Bold,
                    Margin = new Thickness(0, 10, 0, 2)
                };
                AddFormFields.Children.Add(dateLabel);

                var datePicker = new DatePicker
                {
                    SelectedDate = DateTime.Now,
                    Margin = new Thickness(0, 0, 0, 10),
                    Height = 25,
                    Tag = "ДатаДиагноза"
                };
                AddFormFields.Children.Add(datePicker);

                var descriptionLabel = new TextBlock
                {
                    Text = "Дополнительные заметки:",
                    FontWeight = FontWeights.Bold,
                    Margin = new Thickness(0, 5, 0, 2)
                };
                AddFormFields.Children.Add(descriptionLabel);

                var descriptionTextBox = new TextBox
                {
                    Margin = new Thickness(0, 0, 0, 10),
                    Height = 60,
                    Tag = "Заметки",
                    TextWrapping = TextWrapping.Wrap,
                    AcceptsReturn = true,
                    VerticalScrollBarVisibility = ScrollBarVisibility.Auto
                };
                AddFormFields.Children.Add(descriptionTextBox);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания формы: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private List<IDiagnosis> GetAvailableDiagnoses()
        {
            // Возвращаем разнообразные диагнозы из вашей системы
            return new List<IDiagnosis>
    {
        new Diagnosis("J10.1", "Грипп", "Грипп с другими респираторными проявлениями",
                    SpecializationDep.GeneralMedicineDep),
        new Diagnosis("J18.9", "Пневмония", "Пневмония неуточненная",
                    SpecializationDep.GeneralMedicineDep),
        new Diagnosis("J06.9", "ОРВИ", "Острая инфекция верхних дыхательных путей",
                    SpecializationDep.GeneralMedicineDep),
        new Diagnosis("I10", "Гипертония", "Эссенциальная (первичная) гипертензия",
                    SpecializationDep.CardiologyDep),
        new Diagnosis("I20.9", "Стенокардия", "Стенокардия неуточненная",
                    SpecializationDep.CardiologyDep),
        new Diagnosis("K35.9", "Аппендицит", "Острый аппендицит неуточненный",
                    SpecializationDep.SurgicalDep),
        new Diagnosis("M54.5", "Боль в пояснице", "Боль внизу спины",
                    SpecializationDep.GeneralMedicineDep),
        new Diagnosis("E11.9", "Диабет 2 типа", "Инсулиннезависимый сахарный диабет",
                    SpecializationDep.GeneralMedicineDep),
        new Diagnosis("G43.9", "Мигрень", "Мигрень неуточненная",
                    SpecializationDep.GeneralMedicineDep),
        new Diagnosis("N39.0", "Инфекция мочевых путей", "Инфекция мочевыводящих путей",
                    SpecializationDep.GeneralMedicineDep)
    };
        }

        private void GenerateTreatmentRecordBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedPatient == null)
            {
                MessageBox.Show("Выберите пациента", "Внимание",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Получаем список всех диагнозов
            var availableDiagnoses = GetAvailableDiagnoses();
            if (!availableDiagnoses.Any())
            {
                MessageBox.Show("Нет доступных диагнозов для генерации истории", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Выбираем случайный диагноз
            var randomDiagnosis = availableDiagnoses[_random.Next(availableDiagnoses.Count)];

            // Выбираем случайное медицинское учреждение
            IMedInstitution institution = null;
            var hospitals = _manager.Hospitals;
            var clinics = _manager.GetClinics();

            // Случайно выбираем больницу или клинику
            if (_random.Next(2) == 0 && hospitals.Any())
            {
                institution = hospitals[_random.Next(hospitals.Count)] as IMedInstitution;
            }
            else if (clinics.Any())
            {
                institution = clinics[_random.Next(clinics.Count)] as IMedInstitution;
            }

            if (institution == null)
            {
                MessageBox.Show("Нет доступных медицинских учреждений", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Создаем список врачей из выбранного учреждения
            var doctors = new List<IMedicalStaff>();

            if (institution is Hospital hospital)
            {
                var hospitalStaff = hospital.StaffService?.GetAllMedicalStaff();
                if (hospitalStaff != null && hospitalStaff.Any())
                {
                    // Выбираем 1-3 случайных врача
                    int doctorCount = Math.Min(_random.Next(1, 4), hospitalStaff.Count);
                    for (int i = 0; i < doctorCount; i++)
                    {
                        doctors.Add(hospitalStaff[_random.Next(hospitalStaff.Count)]);
                    }
                }
            }
            else if (institution is Clinic clinic)
            {
                // Для клиники можно добавить врачей, если есть свойство MedicalStaff
                // doctors = clinic.MedicalStaff.Cast<IMedicalStaff>().ToList();
            }

            // Генерируем историю болезни с использованием вашего TreatmentRecordGenerator
            var record = TreatmentRecordGenerator.GenerateTreatmentRecord(
                _selectedPatient,
                institution,
                randomDiagnosis,
                doctors,
                _random.Next(3, 21) // Случайная длительность лечения 3-20 дней
            );

            _selectedPatient.TreatmentHistory.Add(record);

            // Обновляем отображение
            ShowPatientDetails(_selectedPatient);

            // Показать вкладку с историей болезни
            var tabControl = FindVisualChild<TabControl>(this);
            if (tabControl != null && tabControl.Items.Count > 2)
            {
                tabControl.SelectedIndex = 2; // Переключиться на вкладку "История болезни"
            }

            StatusText.Text = "История болезни создана";
            MessageBox.Show($"История болезни успешно создана!\nДиагноз: {randomDiagnosis.Name}\nУчреждение: {institution.Name}\nВрачей: {doctors.Count}",
                          "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // Добавьте это поле в класс PatientManagementWindow
        private Random _random = new Random();

        private void SearchTextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (SearchTextBox.Text == "Поиск пациента...")
            {
                SearchTextBox.Text = "";
                SearchTextBox.Foreground = System.Windows.Media.Brushes.Black;
            }
        }

        private void SearchTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SearchTextBox.Text))
            {
                SearchTextBox.Text = "Поиск пациента...";
                SearchTextBox.Foreground = System.Windows.Media.Brushes.Gray;
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (SearchTextBox.Text != "Поиск пациента..." && !string.IsNullOrWhiteSpace(SearchTextBox.Text))
            {
                var searchText = SearchTextBox.Text.ToLower();
                var filteredPatients = _allPatients.Where(p =>
                    p.Surname.ToLower().Contains(searchText) ||
                    p.Name.ToLower().Contains(searchText) ||
                    p.Patronymic.ToLower().Contains(searchText) ||
                    p.ID.ToLower().Contains(searchText)
                ).ToList();

                UpdatePatientsList(filteredPatients);
            }
            else
            {
                UpdatePatientsList(_allPatients);
            }
        }

        private void ShowAddForm(string type, string[] fields, object parentItem)
        {
            AddFormPanel.Visibility = Visibility.Visible;
            AddFormTitle.Text = $"Добавить {type.ToLower()}";

            // ИСПРАВЛЕНО: Создаем кортеж вместо анонимного типа
            AddFormPanel.Tag = Tuple.Create(type, parentItem, _selectedPatient);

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
                else if (field == "ДатаРождения")
                {
                    var datePicker = new DatePicker
                    {
                        Margin = new Thickness(0, 0, 0, 10),
                        Height = 25,
                        Tag = field,
                        SelectedDate = DateTime.Now.AddYears(-30)
                    };
                    inputControl = datePicker;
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

        private void ConfirmAddBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Получаем данные из Tag как кортеж
                var formTag = AddFormPanel.Tag as Tuple<string, object, IPatient>;

                if (formTag == null)
                {
                    MessageBox.Show("Ошибка: данные формы не найдены", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                string type = formTag.Item1;
                object parent = formTag.Item2;
                IPatient patient = formTag.Item3;

                var formData = new Dictionary<string, string>();
                Clinic clinicSelection = null;
                IDiagnosis selectedDiagnosis = null;
                DateTime diagnosisDate = DateTime.Now;
                string notes = ""; // Добавляем переменную для заметок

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
                            string value = "";
                            if (input is TextBox textBox)
                            {
                                value = textBox.Text;
                                // Сохраняем заметки отдельно
                                if (fieldName == "Заметки")
                                {
                                    notes = value;
                                }
                            }
                            else if (input is ComboBox combo)
                            {
                                if (combo.SelectedItem != null)
                                {
                                    if (type == "ДиагнозПациенту" || type == "Диагноз")
                                    {
                                        // Получаем выбранный диагноз
                                        var item = combo.SelectedItem;
                                        var property = item.GetType().GetProperty("Diagnosis");
                                        if (property != null)
                                        {
                                            selectedDiagnosis = property.GetValue(item) as IDiagnosis;
                                            value = selectedDiagnosis?.Name ?? "";
                                        }
                                        else
                                        {
                                            value = combo.SelectedItem?.ToString() ?? "";
                                        }
                                    }
                                    else if (combo.SelectedItem is Clinic selectedClinic)
                                    {
                                        clinicSelection = selectedClinic;
                                        value = selectedClinic.Name;
                                    }
                                    else
                                    {
                                        value = combo.SelectedItem?.ToString() ?? "";
                                    }
                                }
                            }
                            else if (input is DatePicker datePicker)
                            {
                                if (type == "ДиагнозПациенту")
                                {
                                    diagnosisDate = datePicker.SelectedDate ?? DateTime.Now;
                                    value = diagnosisDate.ToString("yyyy-MM-dd");
                                }
                                else
                                {
                                    value = datePicker.SelectedDate?.ToString("yyyy-MM-dd") ?? "";
                                }
                            }

                            formData[fieldName] = value;
                        }
                    }
                }

                switch (type)
                {
                    case "Пациент":
                        if (DateTime.TryParse(formData["ДатаРождения"], out DateTime birthDate))
                        {
                            var newPatient = new Patient(
                                formData["ID"],
                                formData["Фамилия"],
                                formData["Имя"],
                                formData["Отчество"],
                                birthDate,
                                formData["СтраховойНомер"]
                            );
                            _allPatients.Add(newPatient);
                            UpdatePatientsList(_allPatients);
                            UpdateStatistics();

                            MessageBox.Show($"Пациент {newPatient.Surname} {newPatient.Name} успешно добавлен",
                                          "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                        break;

                    case "ПрикреплениеКлинике":
                        if (patient != null && clinicSelection != null)
                        {
                            try
                            {
                                // Проверяем, прикреплен ли уже пациент к другой клинике
                                var currentClinic = _patientManager.GetClinicForPatient(patient);
                                if (currentClinic != null)
                                {
                                    var result = MessageBox.Show(
                                        $"Пациент уже прикреплен к клинике '{currentClinic.Name}'. Хотите переприкрепить?",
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

                                // Прикрепляем к новой клинике
                                _patientManager.Attach(patient, clinicSelection);

                                UpdatePatientsList(_allPatients);
                                UpdateStatistics();

                                MessageBox.Show($"Пациент успешно прикреплен к клинике '{clinicSelection.Name}'",
                                              "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                            }
                            catch (InvalidOperationException ex)
                            {
                                MessageBox.Show(ex.Message, "Ошибка прикрепления",
                                              MessageBoxButton.OK, MessageBoxImage.Error);
                                return;
                            }
                        }
                        else
                        {
                            MessageBox.Show("Не выбрана клиника для прикрепления", "Ошибка",
                                          MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }
                        break;

                    case "ДиагнозПациенту":
                        if (patient != null && selectedDiagnosis != null)  // <- ЗДЕСЬ selectedDiagnosis из внешней области
                        {
                            // ИСПРАВЛЕНО: используем переменную notes вместо formData["Заметки"]
                            AddDiagnosisToPatient(patient, selectedDiagnosis, diagnosisDate, notes);

                            // Обновляем отображение
                            ShowPatientDetails(patient);

                            // Показать вкладку с диагнозами
                            var tabControl = FindVisualChild<TabControl>(this);
                            if (tabControl != null && tabControl.Items.Count > 1)
                            {
                                tabControl.SelectedIndex = 1; // Переключиться на вкладку "Диагнозы"
                            }

                            MessageBox.Show($"Диагноз '{selectedDiagnosis.Name}' добавлен пациенту",
                                          "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                        break;

                    case "Госпитализация":
                        if (patient != null)
                        {
                            // Получаем выбранную больницу
                            Hospital selectedHospital = null;
                            IDiagnosis selectedDiagnosisForHospital = null;  // <- ИЗМЕНИТЕ ИМЯ ЗДЕСЬ
                            DateTime admissionDate = DateTime.Now;

                            // Проходим по всем полям формы
                            foreach (var child in AddFormFields.Children)
                            {
                                if (child is TextBlock label && label.Text.EndsWith(":"))
                                {
                                    string fieldName = label.Text.TrimEnd(':');
                                    var input = AddFormFields.Children
                                        .OfType<Control>()
                                        .FirstOrDefault(c => c.Tag?.ToString() == fieldName);

                                    if (input is ComboBox combo && combo.SelectedItem != null)
                                    {
                                        if (fieldName == "Больница" && combo.SelectedItem is Hospital hospital)
                                        {
                                            selectedHospital = hospital;
                                        }
                                        else if (fieldName == "Диагноз")
                                        {
                                            var item = combo.SelectedItem;
                                            var property = item.GetType().GetProperty("Diagnosis");
                                            if (property != null)
                                            {
                                                selectedDiagnosisForHospital = property.GetValue(item) as IDiagnosis;  // <- ИЗМЕНИТЕ ЗДЕСЬ
                                            }
                                        }
                                    }
                                    else if (input is DatePicker datePicker && fieldName == "ДатаГоспитализации")
                                    {
                                        admissionDate = datePicker.SelectedDate ?? DateTime.Now;
                                    }
                                }
                            }

                            if (selectedHospital != null && selectedDiagnosisForHospital != null)  // <- ИЗМЕНИТЕ ЗДЕСЬ
                            {
                                // Используем метод ProcessHospitalAdmission
                                ProcessHospitalAdmission(selectedHospital, selectedDiagnosisForHospital, admissionDate);  // <- ИЗМЕНИТЕ ЗДЕСЬ

                                // Закрываем форму
                                AddFormPanel.Visibility = Visibility.Collapsed;
                                StatusText.Text = "Пациент госпитализирован";
                            }
                            else
                            {
                                MessageBox.Show("Не выбрана больница или диагноз", "Ошибка",
                                              MessageBoxButton.OK, MessageBoxImage.Error);
                            }
                        }
                        break;

                }

                AddFormPanel.Visibility = Visibility.Collapsed;
                StatusText.Text = $"{type} успешно выполнен";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Вспомогательный метод для поиска TabControl
        private T FindVisualChild<T>(DependencyObject depObj) where T : DependencyObject
        {
            if (depObj == null) return null;

            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(depObj); i++)
            {
                var child = VisualTreeHelper.GetChild(depObj, i);
                if (child != null && child is T)
                    return (T)child;

                var childItem = FindVisualChild<T>(child);
                if (childItem != null)
                    return childItem;
            }
            return null;
        }

        private void AddDiagnosisToPatient(IPatient patient, IDiagnosis diagnosis, DateTime date, string notes)
        {
            try
            {
                var hospital = _manager.Hospitals.FirstOrDefault();
                if (hospital == null)
                {
                    // Если нет больниц, создаем простую запись
                    AddSimpleDiagnosisRecord(patient, diagnosis, date, notes);
                    return;
                }

                // Создаем список врачей
                var doctors = new List<IMedicalStaff>();

                // Получаем медицинский персонал из больницы
                var hospitalStaff = hospital.StaffService?.GetAllMedicalStaff();
                if (hospitalStaff != null && hospitalStaff.Any())
                {
                    // Выбираем случайного врача подходящей специализации
                    var suitableDoctors = hospitalStaff
                        .Where(d => d.Specialization.ToString().Contains(diagnosis.RequiredSpecialization.ToString().Replace("Dep", "")) ||
                                   diagnosis.RequiredSpecialization == SpecializationDep.GeneralMedicineDep)
                        .ToList();

                    if (suitableDoctors.Any())
                    {
                        doctors.Add(suitableDoctors[_random.Next(suitableDoctors.Count)]);
                    }
                    else if (hospitalStaff.Any())
                    {
                        // Если нет подходящего врача, берем любого
                        doctors.Add(hospitalStaff[_random.Next(hospitalStaff.Count)]);
                    }
                }

                // Генерируем историю болезни с использованием вашего TreatmentRecordGenerator
                var record = TreatmentRecordGenerator.GenerateTreatmentRecord(
                    patient: patient,
                    institution: hospital as IMedInstitution,
                    diagnosis: diagnosis,
                    doctors: doctors,
                    daysInTreatment: _random.Next(3, 14) // Случайная длительность лечения 3-14 дней
                );

                // Добавляем заметки как дополнительную процедуру, если они есть
                if (!string.IsNullOrWhiteSpace(notes))
                {
                    // ПРИВЕДЕНИЕ К ПРАВИЛЬНОМУ ТИПУ
                    if (record is TreatmentRecord treatmentRecord)
                    {
                        var procedure = TreatmentRecordGenerator.CreateProcedure(
                            doctors.FirstOrDefault(),
                            "Особые указания/заметки по диагнозу",
                            notes
                        );
                        treatmentRecord.AddProcedure(procedure);
                    }
                }

                patient.TreatmentHistory.Add(record);

                // Обновляем статистику
                UpdateStatistics();

                MessageBox.Show($"Диагноз '{diagnosis.Name}' добавлен пациенту\nВрач: {(doctors.Any() ? doctors.First().Surname : "не назначен")}",
                              "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                // Если генератор не работает, создаем простую запись
                AddSimpleDiagnosisRecord(patient, diagnosis, date, notes);

                Console.WriteLine($"Ошибка добавления диагноза: {ex.Message}");
            }
        }

        // Вспомогательный метод для создания простой записи
        private void AddSimpleDiagnosisRecord(IPatient patient, IDiagnosis diagnosis, DateTime date, string notes)
        {
            try
            {
                var recordId = IdGenerator.GenerateTreatmentRecordId();
                var institution = GetCurrentInstitution(patient);

                // Используем КЛАСС TreatmentRecord, а не интерфейс
                var record = new TreatmentRecord(recordId, patient, institution, date);
                record.AddDiagnosis(diagnosis);

                if (!string.IsNullOrWhiteSpace(notes))
                {
                    // Используем TreatmentRecordGenerator для создания процедуры
                    var procedure = TreatmentRecordGenerator.CreateProcedure(
                        null, // Врач
                        "Особые указания/заметки по диагнозу",
                        notes
                    );
                    record.AddProcedure(procedure);
                }

                record.CompleteRecord(date);
                patient.TreatmentHistory.Add(record);
            }
            catch (Exception ex)
            {
                // Если и это не работает, создаем максимально простую запись
                Console.WriteLine($"Ошибка создания простой записи: {ex.Message}");
            }
        }

        private IMedInstitution GetCurrentInstitution(IPatient patient)
        {
            // Возвращаем текущее учреждение пациента
            var clinic = _patientManager.GetClinicForPatient(patient);
            if (clinic != null) return clinic as IMedInstitution;

            // Или больницу, если пациент госпитализирован
            foreach (var hospital in _manager.Hospitals)
            {
                if (hospital.PatientService?.HasPatient(patient) == true)
                {
                    return hospital as IMedInstitution;
                }
            }

            // Если нигде не закреплен, возвращаем первую клинику или больницу
            var firstClinic = _manager.GetClinics()?.FirstOrDefault();
            if (firstClinic != null) return firstClinic as IMedInstitution;

            return _manager.Hospitals.FirstOrDefault() as IMedInstitution;
        }


        private void CancelAddBtn_Click(object sender, RoutedEventArgs e)
        {
            AddFormPanel.Visibility = Visibility.Collapsed;
        }

        // Остальные обработчики кнопок (заглушки)
        private void DetachBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedPatient == null)
            {
                MessageBox.Show("Выберите пациента", "Внимание",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var clinic = _patientManager.GetClinicForPatient(_selectedPatient);
            if (clinic == null)
            {
                MessageBox.Show("Пациент не прикреплен к клинике", "Информация",
                              MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show(
                $"Вы уверены, что хотите открепить пациента {_selectedPatient.Surname} {_selectedPatient.Name} от клиники '{clinic.Name}'?",
                "Подтверждение открепления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _patientManager.Detach(_selectedPatient);

                    // Обновляем отображение
                    ShowBasicInfo(_selectedPatient);
                    UpdatePatientsList(_allPatients);
                    UpdateStatistics();

                    StatusText.Text = "Пациент откреплен от клиники";
                    MessageBox.Show("Пациент успешно откреплен", "Успех",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка открепления: {ex.Message}", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void AddPrescriptionBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedPatient == null)
            {
                MessageBox.Show("Выберите пациента", "Внимание",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // Проверяем, есть ли история болезни
                var lastRecord = _selectedPatient.TreatmentHistory.LastOrDefault();
                if (lastRecord == null)
                {
                    MessageBox.Show("Сначала создайте историю болезни или добавьте диагноз",
                                  "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // ИСПОЛЬЗУЕМ ВАШ МЕТОД ДЛЯ ГЕНЕРАЦИИ НАЗНАЧЕНИЙ
                var diagnosis = lastRecord.Diagnoses.LastOrDefault();
                var specialization = diagnosis?.RequiredSpecialization ?? SpecializationDep.GeneralMedicineDep;

                // Генерируем назначение без врача (можно добавить позже)
                var prescription = TreatmentRecordGenerator.GeneratePrescription(null, specialization);

                // Приводим к правильному типу для добавления
                if (lastRecord is TreatmentRecord treatmentRecord)
                {
                    treatmentRecord.AddPrescription(prescription);

                    MessageBox.Show($"Назначение добавлено:\n{prescription.Medication} {prescription.Dosage}\nИнструкция: {prescription.Instructions}",
                                  "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Обновляем отображение
                    ShowPrescriptions(_selectedPatient);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления назначения: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddProcedureBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedPatient == null)
            {
                MessageBox.Show("Выберите пациента", "Внимание",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var lastRecord = _selectedPatient.TreatmentHistory.LastOrDefault();
                if (lastRecord == null)
                {
                    MessageBox.Show("Сначала создайте историю болезни или добавьте диагноз",
                                  "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // ИСПОЛЬЗУЕМ ВАШ МЕТОД ДЛЯ ГЕНЕРАЦИИ ПРОЦЕДУР
                var diagnosis = lastRecord.Diagnoses.LastOrDefault();
                var specialization = diagnosis?.RequiredSpecialization ?? SpecializationDep.GeneralMedicineDep;

                var procedure = TreatmentRecordGenerator.GenerateProcedure(null, specialization);

                if (lastRecord is TreatmentRecord treatmentRecord)
                {
                    treatmentRecord.AddProcedure(procedure);

                    MessageBox.Show($"Процедура добавлена:\n{procedure.Description}\nРезультат: {procedure.Result}",
                                  "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Обновляем отображение
                    ShowProcedures(_selectedPatient);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления процедуры: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddAnalysisBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedPatient == null)
            {
                MessageBox.Show("Выберите пациента", "Внимание",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var lastRecord = _selectedPatient.TreatmentHistory.LastOrDefault();
                if (lastRecord == null)
                {
                    MessageBox.Show("Сначала создайте историю болезни или добавьте диагноз",
                                  "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // ИСПОЛЬЗУЕМ ВАШ МЕТОД ДЛЯ ГЕНЕРАЦИИ АНАЛИЗОВ
                var diagnosis = lastRecord.Diagnoses.LastOrDefault();
                var specialization = diagnosis?.RequiredSpecialization ?? SpecializationDep.GeneralMedicineDep;

                var analysis = TreatmentRecordGenerator.GenerateAnalysis(specialization);

                if (lastRecord is TreatmentRecord treatmentRecord)
                {
                    treatmentRecord.AddAnalysis(analysis);

                    MessageBox.Show($"Анализ добавлен:\n{analysis.Name} ({analysis.Type})\nРезультат: {analysis.Results}",
                                  "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Обновляем отображение
                    ShowAnalyses(_selectedPatient);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления анализа: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AdmitToHospitalBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedPatient == null)
            {
                MessageBox.Show("Выберите пациента", "Внимание",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            ShowHospitalAdmissionForm();
        }

        private void DischargeBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedPatient == null)
            {
                MessageBox.Show("Выберите пациента", "Внимание",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DischargePatientFromHospital();
        }

        private void ShowHospitalAdmissionForm()
        {
            try
            {
                if (_selectedPatient == null) return;

                // Проверяем, что есть больницы
                if (!_manager.Hospitals.Any())
                {
                    MessageBox.Show("В системе нет больниц", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Проверяем, не госпитализирован ли уже пациент
                foreach (var hospital in _manager.Hospitals)
                {
                    if (hospital.PatientService?.HasPatient(_selectedPatient) == true)
                    {
                        MessageBox.Show($"Пациент уже госпитализирован в больницу: {hospital.Name}",
                                      "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }

                // Создаем форму госпитализации
                AddFormPanel.Visibility = Visibility.Visible;
                AddFormTitle.Text = "Госпитализация пациента";
                AddFormPanel.Tag = Tuple.Create("Госпитализация", (object)null, _selectedPatient);
                AddFormFields.Children.Clear();

                // 1. Выбор больницы
                var hospitalLabel = new TextBlock
                {
                    Text = "Больница:",
                    FontWeight = FontWeights.Bold,
                    Margin = new Thickness(0, 5, 0, 2)
                };
                AddFormFields.Children.Add(hospitalLabel);

                var hospitalComboBox = new ComboBox
                {
                    Margin = new Thickness(0, 0, 0, 10),
                    Height = 25,
                    Tag = "Больница",
                    DisplayMemberPath = "Name"
                };

                foreach (var hospital in _manager.Hospitals.Where(h => h.IsActive))
                {
                    hospitalComboBox.Items.Add(hospital);
                }

                if (hospitalComboBox.Items.Count > 0)
                {
                    hospitalComboBox.SelectedIndex = 0;
                }

                AddFormFields.Children.Add(hospitalComboBox);

                // 2. Выбор диагноза
                var diagnosisLabel = new TextBlock
                {
                    Text = "Диагноз:",
                    FontWeight = FontWeights.Bold,
                    Margin = new Thickness(0, 5, 0, 2)
                };
                AddFormFields.Children.Add(diagnosisLabel);

                var diagnosisComboBox = new ComboBox
                {
                    Margin = new Thickness(0, 0, 0, 10),
                    Height = 25,
                    Tag = "Диагноз",
                    DisplayMemberPath = "DisplayName"
                };

                var diagnoses = GetAvailableDiagnoses();
                foreach (var diagnosis in diagnoses)
                {
                    diagnosisComboBox.Items.Add(new
                    {
                        Diagnosis = diagnosis,
                        DisplayName = $"{diagnosis.Code} - {diagnosis.Name}"
                    });
                }

                if (diagnosisComboBox.Items.Count > 0)
                {
                    diagnosisComboBox.SelectedIndex = 0;
                }

                AddFormFields.Children.Add(diagnosisComboBox);

                // 3. Дата госпитализации
                var dateLabel = new TextBlock
                {
                    Text = "Дата госпитализации:",
                    FontWeight = FontWeights.Bold,
                    Margin = new Thickness(0, 5, 0, 2)
                };
                AddFormFields.Children.Add(dateLabel);

                var datePicker = new DatePicker
                {
                    SelectedDate = DateTime.Now,
                    Margin = new Thickness(0, 0, 0, 10),
                    Height = 25,
                    Tag = "ДатаГоспитализации"
                };
                AddFormFields.Children.Add(datePicker);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания формы: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessHospitalAdmission(Hospital hospital, IDiagnosis diagnosis, DateTime admissionDate)
        {
            try
            {
                // Используем PatientManagementService больницы для госпитализации
                var placement = hospital.PatientService.AdmitPatient(_selectedPatient, diagnosis);

                if (placement != null)
                {
                    // НЕ создаем историю болезни при госпитализации - только при выписке!
                    // Просто создаем запись о поступлении
                    var admissionNote = new Procedure(
                        $"ADM{DateTime.Now:yyyyMMddHHmmss}",
                        admissionDate,
                        placement.AttendingDoctor,
                        "Поступление в стационар",
                        $"Принят в отделение: {placement.Department.Name}, Палата: {placement.Ward.WardNumber}, Койка: {placement.BedNumber}"
                    );

                    // Можно сохранить эту процедуру в временный список или добавить как простую запись
                    // Но не создаем полноценную TreatmentRecord

                    MessageBox.Show($"Пациент успешно госпитализирован!\n" +
                                  $"Больница: {hospital.Name}\n" +
                                  $"Отделение: {placement.Department.Name}\n" +
                                  $"Палата: {placement.Ward.WardNumber}, Койка: {placement.BedNumber}\n" +
                                  $"Лечащий врач: {(placement.AttendingDoctor != null ? placement.AttendingDoctor.Surname : "не назначен")}",
                                  "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Обновляем отображение и статистику
                    ShowBasicInfo(_selectedPatient);
                    UpdatePatientsList(_allPatients);
                    UpdateStatistics();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка госпитализации: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DischargePatientFromHospital()
        {
            try
            {
                if (_selectedPatient == null)
                {
                    MessageBox.Show("Выберите пациента", "Внимание",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Ищем больницу, где находится пациент
                Hospital patientHospital = null;
                IPatientPlacement placement = null;

                foreach (var hospital in _manager.Hospitals)
                {
                    placement = hospital.PatientService?.GetPatientPlacement(_selectedPatient);
                    if (placement != null && placement.IsActive)
                    {
                        patientHospital = hospital;
                        break;
                    }
                }

                if (patientHospital == null || placement == null)
                {
                    MessageBox.Show("Пациент не госпитализирован", "Информация",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var result = MessageBox.Show($"Вы уверены, что хотите выписать пациента из больницы '{patientHospital.Name}'?\n" +
                                           $"Отделение: {placement.Department.Name}\n" +
                                           $"Палата: {placement.Ward.WardNumber}, Койка: {placement.BedNumber}",
                                           "Подтверждение выписки",
                                           MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    // Получаем финальный диагноз
                    var finalDiagnosis = placement.Diagnosis;

                    // ВЫПИСЫВАЕМ пациента - история создастся в методе DischargePatient
                    bool discharged = patientHospital.PatientService.DischargePatient(_selectedPatient, finalDiagnosis);

                    if (discharged)
                    {
                        // Рассчитываем длительность лечения
                        var daysInTreatment = (DateTime.Now - placement.AdmissionDate).Days;
                        if (daysInTreatment < 1) daysInTreatment = 1;

                        MessageBox.Show($"✅ Пациент успешно выписан из больницы!\n\n" +
                                      $"📋 История болезни сформирована автоматически.\n" +
                                      $"• Длительность лечения: {daysInTreatment} дней\n" +
                                      $"• Больница: {patientHospital.Name}\n" +
                                      $"• Отделение: {placement.Department.Name}",
                                      "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                        // Обновляем отображение
                        ShowPatientDetails(_selectedPatient);
                        UpdatePatientsList(_allPatients);
                        UpdateStatistics();

                        // Показать вкладку с историей болезни
                        var tabControl = FindVisualChild<TabControl>(this);
                        if (tabControl != null && tabControl.Items.Count > 2)
                        {
                            tabControl.SelectedIndex = 2; // Переключиться на вкладку "История болезни"
                        }
                    }
                    else
                    {
                        MessageBox.Show("Ошибка при выписке пациента", "Ошибка",
                                      MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка выписки: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ShowClinicAttachmentForm()
        {
            try
            {
                if (_selectedPatient == null)
                {
                    MessageBox.Show("Выберите пациента", "Внимание",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Получаем список доступных клиник
                var clinics = _manager.GetClinics();
                if (clinics == null || !clinics.Any())
                {
                    MessageBox.Show("Нет доступных клиник для прикрепления", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Создаем форму выбора клиники
                AddFormPanel.Visibility = Visibility.Visible;
                AddFormTitle.Text = "Прикрепить к клинике";

                // ИСПРАВЛЕНО: Создаем кортеж вместо анонимного типа
                AddFormPanel.Tag = Tuple.Create("ПрикреплениеКлинике", (object)null, _selectedPatient);

                AddFormFields.Children.Clear();

                // Поле выбора клиники
                var clinicLabel = new TextBlock
                {
                    Text = "Клиника:",
                    FontWeight = FontWeights.Bold,
                    Margin = new Thickness(0, 5, 0, 2)
                };
                AddFormFields.Children.Add(clinicLabel);

                var clinicComboBox = new ComboBox
                {
                    Margin = new Thickness(0, 0, 0, 10),
                    Height = 25,
                    Tag = "Клиника",
                    DisplayMemberPath = "Name"
                };

                // Заполняем список клиник
                foreach (var clinic in clinics)
                {
                    clinicComboBox.Items.Add(clinic);
                }

                // Выбираем первую клинику по умолчанию
                if (clinicComboBox.Items.Count > 0)
                {
                    clinicComboBox.SelectedIndex = 0;
                }

                AddFormFields.Children.Add(clinicComboBox);

                // Кнопка отмены прикрепления, если пациент уже прикреплен
                var currentClinic = _patientManager.GetClinicForPatient(_selectedPatient);
                if (currentClinic != null)
                {
                    var detachButton = new Button
                    {
                        Content = "🚫 Открепить от текущей клиники",
                        Height = 30,
                        Margin = new Thickness(0, 10, 0, 0),
                        Background = Brushes.LightCoral
                    };
                    detachButton.Click += (s, e) =>
                    {
                        try
                        {
                            _patientManager.Detach(_selectedPatient);
                            AddFormPanel.Visibility = Visibility.Collapsed;
                            UpdatePatientsList(_allPatients);
                            UpdateStatistics();
                            StatusText.Text = $"Пациент откреплен от клиники";
                            MessageBox.Show("Пациент успешно откреплен", "Успех",
                                          MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Ошибка открепления: {ex.Message}", "Ошибка",
                                          MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    };
                    AddFormFields.Children.Add(detachButton);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания формы: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddDiagnosisToPatientBtn_Click(object sender, RoutedEventArgs e)
        {
            AddDiagnosisBtn_Click(sender, e); // Используем существующий обработчик
        }

        private void ShowDiagnosesTab(IPatient patient)
        {
            PatientDiagnosesPanel.Children.Clear();

            if (patient == null || patient.TreatmentHistory == null)
                return;

            // Собираем все диагнозы пациента из всех записей
            var allDiagnoses = new List<IDiagnosis>();
            foreach (var record in patient.TreatmentHistory)
            {
                allDiagnoses.AddRange(record.Diagnoses);
            }

            if (!allDiagnoses.Any())
            {
                var noDiagnosesText = new TextBlock
                {
                    Text = "У пациента нет установленных диагнозов",
                    FontStyle = FontStyles.Italic,
                    Foreground = Brushes.Gray,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Margin = new Thickness(0, 20, 0, 0)
                };
                PatientDiagnosesPanel.Children.Add(noDiagnosesText);
                return;
            }

            // Группируем диагнозы по дате
            var groupedDiagnoses = new Dictionary<DateTime, List<IDiagnosis>>();

            foreach (var record in patient.TreatmentHistory)
            {
                if (record.Diagnoses.Any())
                {
                    groupedDiagnoses[record.StartDate] = record.Diagnoses.ToList();
                }
            }

            foreach (var group in groupedDiagnoses.OrderByDescending(g => g.Key))
            {
                var datePanel = new Border
                {
                    BorderBrush = Brushes.LightBlue,
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(5),
                    Margin = new Thickness(0, 0, 0, 15),
                    Padding = new Thickness(10),
                    Background = Brushes.AliceBlue
                };

                var content = new StackPanel();

                // Дата установления диагнозов
                var dateText = new TextBlock
                {
                    Text = $"📅 {group.Key:dd.MM.yyyy}",
                    FontWeight = FontWeights.Bold,
                    Margin = new Thickness(0, 0, 0, 5)
                };
                content.Children.Add(dateText);

                // Список диагнозов на эту дату
                foreach (var diagnosis in group.Value)
                {
                    var diagnosisPanel = new Border
                    {
                        BorderBrush = Brushes.LightGray,
                        BorderThickness = new Thickness(1),
                        CornerRadius = new CornerRadius(3),
                        Margin = new Thickness(0, 0, 0, 5),
                        Padding = new Thickness(8),
                        Background = Brushes.White
                    };

                    var diagnosisContent = new StackPanel();

                    var diagnosisName = new TextBlock
                    {
                        Text = $"🩺 {diagnosis.Code} - {diagnosis.Name}",
                        FontWeight = FontWeights.SemiBold,
                        TextWrapping = TextWrapping.Wrap
                    };
                    diagnosisContent.Children.Add(diagnosisName);

                    if (!string.IsNullOrEmpty(diagnosis.Description))
                    {
                        var description = new TextBlock
                        {
                            Text = diagnosis.Description,
                            FontStyle = FontStyles.Italic,
                            Margin = new Thickness(5, 2, 0, 0),
                            Foreground = Brushes.DarkGray,
                            TextWrapping = TextWrapping.Wrap
                        };
                        diagnosisContent.Children.Add(description);
                    }

                    var specialization = new TextBlock
                    {
                        Text = $"Специализация: {diagnosis.RequiredSpecialization}",
                        Margin = new Thickness(5, 2, 0, 0),
                        FontSize = 12,
                        Foreground = Brushes.DarkSlateGray
                    };
                    diagnosisContent.Children.Add(specialization);

                    diagnosisPanel.Child = diagnosisContent;
                    content.Children.Add(diagnosisPanel);
                }

                datePanel.Child = content;
                PatientDiagnosesPanel.Children.Add(datePanel);
            }
        }

        private void AddPrescriptionToPatient(IPatient patient, IMedicalStaff doctor)
        {
            try
            {
                if (patient == null || doctor == null) return;

                // Получаем последнюю запись истории болезни
                var lastRecord = patient.TreatmentHistory.LastOrDefault();
                if (lastRecord == null)
                {
                    MessageBox.Show("Сначала создайте историю болезни или добавьте диагноз",
                                  "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // ИСПОЛЬЗУЕМ ВАШ МЕТОД ДЛЯ ГЕНЕРАЦИИ НАЗНАЧЕНИЙ
                var diagnosis = lastRecord.Diagnoses.LastOrDefault();
                var specialization = diagnosis?.RequiredSpecialization ?? SpecializationDep.GeneralMedicineDep;

                var prescription = TreatmentRecordGenerator.GeneratePrescription(doctor, specialization);

                // Приводим к правильному типу для добавления
                if (lastRecord is TreatmentRecord treatmentRecord)
                {
                    treatmentRecord.AddPrescription(prescription);

                    MessageBox.Show($"Назначение добавлено:\n{prescription.Medication} {prescription.Dosage}\nИнструкция: {prescription.Instructions}",
                                  "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Обновляем отображение
                    ShowPrescriptions(patient);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления назначения: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddProcedureToPatient(IPatient patient, IMedicalStaff doctor)
        {
            try
            {
                if (patient == null || doctor == null) return;

                var lastRecord = patient.TreatmentHistory.LastOrDefault();
                if (lastRecord == null)
                {
                    MessageBox.Show("Сначала создайте историю болезни или добавьте диагноз",
                                  "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // ИСПОЛЬЗУЕМ ВАШ МЕТОД ДЛЯ ГЕНЕРАЦИИ ПРОЦЕДУР
                var diagnosis = lastRecord.Diagnoses.LastOrDefault();
                var specialization = diagnosis?.RequiredSpecialization ?? SpecializationDep.GeneralMedicineDep;

                var procedure = TreatmentRecordGenerator.GenerateProcedure(doctor, specialization);

                if (lastRecord is TreatmentRecord treatmentRecord)
                {
                    treatmentRecord.AddProcedure(procedure);

                    MessageBox.Show($"Процедура добавлена:\n{procedure.Description}\nРезультат: {procedure.Result}",
                                  "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Обновляем отображение
                    ShowProcedures(patient);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления процедуры: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddAnalysisToPatient(IPatient patient)
        {
            try
            {
                if (patient == null) return;

                var lastRecord = patient.TreatmentHistory.LastOrDefault();
                if (lastRecord == null)
                {
                    MessageBox.Show("Сначала создайте историю болезни или добавьте диагноз",
                                  "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // ИСПОЛЬЗУЕМ ВАШ МЕТОД ДЛЯ ГЕНЕРАЦИИ АНАЛИЗОВ
                var diagnosis = lastRecord.Diagnoses.LastOrDefault();
                var specialization = diagnosis?.RequiredSpecialization ?? SpecializationDep.GeneralMedicineDep;

                var analysis = TreatmentRecordGenerator.GenerateAnalysis(specialization);

                if (lastRecord is TreatmentRecord treatmentRecord)
                {
                    treatmentRecord.AddAnalysis(analysis);

                    MessageBox.Show($"Анализ добавлен:\n{analysis.Name} ({analysis.Type})\nРезультат: {analysis.Results}",
                                  "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Обновляем отображение
                    ShowAnalyses(patient);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления анализа: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
