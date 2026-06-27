using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using WPFCourseWork.Models;
using WPFCourseWork.Services;
using WPFCourseWork.Enums;

namespace WPFCourseWorkAgain
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            StatusText.Text = "Добро пожаловать в медицинскую систему";
        }

        private void HospitalStructureBtn_Click(object sender, RoutedEventArgs e)
        {
            var window = new HospitalStructureWindow();
            window.Show();
            this.Hide();

            window.Closed += (s, args) =>
            {
                this.Show();
                StatusText.Text = "Вы вернулись в главное меню";
            };
        }

        private void PatientsBtn_Click(object sender, RoutedEventArgs e)
        {
            var window = new PatientManagementWindow();
            window.Show();
            this.Hide();

            window.Closed += (s, args) =>
            {
                this.Show();
                StatusText.Text = "Вы вернулись в главное меню";
            };
        }

        private void StaffBtn_Click(object sender, RoutedEventArgs e)
        {
            var window = new StaffManagementWindow();
            window.Show();
            this.Hide();

            window.Closed += (s, args) =>
            {
                this.Show();
                StatusText.Text = "Вы вернулись в главное меню";
            };
        }
        private void PlacementBtn_Click(object sender, RoutedEventArgs e)
        {
            var window = new PlacementOverviewWindow();
            window.Show();
            this.Hide();

            window.Closed += (s, args) =>
            {
                this.Show();
                StatusText.Text = "Вы вернулись в главное меню";
            };
        }

        private void AnalyticsBtn_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Модуль аналитики в разработке", "Информация",
                          MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void SettingsBtn_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Настройки в разработке", "Информация",
                          MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}