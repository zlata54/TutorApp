using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using TutorApp.Models;
using System.Data.Entity;


namespace TutorApp
{
    /// <summary>
    /// Логика взаимодействия для Главного окна приложения
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Инициализирует новое Главное окно
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
            LoadStudents();
        }

        /// <summary>
        /// Создает резервную копию базы данных в папке "Документы" пользователя
        /// </summary>
        private void MenuBackup_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string sourceFile = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TutorDatabase.db");

                // Создаем папку для бэкапов в "Моих документах"
                string backupDir = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "TutorApp_Backups");

                if (!System.IO.Directory.Exists(backupDir))
                    System.IO.Directory.CreateDirectory(backupDir);

                // Имя файла с датой
                string backupFile = System.IO.Path.Combine(backupDir, $"Backup_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.db");

                System.IO.File.Copy(sourceFile, backupFile, true);
                MessageBox.Show($"Резервная копия успешно создана в папке Документы!\nПуть: {backupFile}", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании копии: {ex.Message}", "Ошибка");
            }
        }

        /// <summary>
        /// Восстанавливает базу данных из выбранной резервной копии
        /// </summary>
        private void MenuRestore_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog();
            dialog.Filter = "SQLite Database (*.db)|*.db";
            dialog.Title = "Выберите файл резервной копии";

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    string sourceFile = dialog.FileName;
                    string targetFile = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TutorDatabase.db");

                    if (MessageBox.Show("Восстановить базу данных? Текущие данные будут перезаписаны!", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                    {
                        System.IO.File.Copy(sourceFile, targetFile, true);
                        MessageBox.Show("База данных восстановлена! Пожалуйста, перезапустите программу.", "Успех");
                        Application.Current.Shutdown();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при восстановлении: {ex.Message}", "Ошибка");
                }
            }
        }

        private void MenuExit_Click(object sender, RoutedEventArgs e) { Application.Current.Shutdown(); }

        private void MenuReportGrades_Click(object sender, RoutedEventArgs e)
        {
            var facade = new ReportFacade();
            string report = facade.GenerateGradesReport();

            ReportWindow window = new ReportWindow("Отчет по успеваемости", report);
            window.ShowDialog();
        }

        private void MenuReportDebt_Click(object sender, RoutedEventArgs e)
        {
            var facade = new ReportFacade();
            string report = facade.GenerateDebtReport();

            ReportWindow window = new ReportWindow("Отчет по задолженностям", report);
            window.ShowDialog();
        }

        private void MenuAbout_Click(object sender, RoutedEventArgs e) { /* О программе */ }

        private void SearchStudent_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            if (StudentsDataGrid == null) return;

            string searchText = SearchStudentBox.Text.Trim();

            using (var db = new AppDbContext())
            {
                var allStudents = db.Students.Where(s => s.UserId == CurrentUser.Id).ToList();

                if (!string.IsNullOrEmpty(searchText))
                {
                    allStudents = allStudents.Where(s =>
                        (s.LastName != null && s.LastName.ToLower().Contains(searchText.ToLower())) ||
                        (s.FirstName != null && s.FirstName.ToLower().Contains(searchText.ToLower())) ||
                        (s.Subject != null && s.Subject.ToLower().Contains(searchText.ToLower()))
                    ).ToList();
                }

                StudentsDataGrid.ItemsSource = allStudents;
            }
        }

        private void AddStudent_Click(object sender, RoutedEventArgs e)
        {
            // Создаем окно добавления
            AddStudentWindow addWindow = new AddStudentWindow();

            if (addWindow.ShowDialog() == true)
            {
                LoadStudents();
            }
        }
        private void EditStudent_Click(object sender, RoutedEventArgs e)
        {
            // Получаем выбранного ученика из таблицы
            Student selectedStudent = StudentsDataGrid.SelectedItem as Student;

            if (selectedStudent == null)
            {
                MessageBox.Show("Выберите ученика для редактирования!", "Внимание");
                return;
            }

            // Открываем окно редактирования, передавая туда ученика
            EditStudentWindow editWindow = new EditStudentWindow(selectedStudent);

            if (editWindow.ShowDialog() == true)
            {
                LoadStudents(); 
            }
        }
        private void DeleteStudent_Click(object sender, RoutedEventArgs e)
        {
            // Получаем выбранного ученика
            Student selectedStudent = StudentsDataGrid.SelectedItem as Student;

            if (selectedStudent == null)
            {
                MessageBox.Show("Выберите ученика для удаления!", "Внимание");
                return;
            }

            // Подтверждение удаления
            MessageBoxResult result = MessageBox.Show($"Вы уверены, что хотите удалить ученика {selectedStudent.LastName} {selectedStudent.FirstName}?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    using (var db = new AppDbContext())
                    {
                        // Находим ученика в базе и удаляем
                        var studentToDelete = db.Students.Find(selectedStudent.Id);
                        if (studentToDelete != null)
                        {
                            db.Students.Remove(studentToDelete);
                            db.SaveChanges();
                        }
                    }
                    MessageBox.Show("Ученик удален!", "Успех");
                    LoadStudents(); 
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка");
                }
            }
        }


        private void AddLesson_Click(object sender, RoutedEventArgs e)
        {
            AddLessonWindow addWindow = new AddLessonWindow();
            if (addWindow.ShowDialog() == true)
            {
                LoadLessons(); 
            }
        }

        private void CompleteLesson_Click(object sender, RoutedEventArgs e) { /* Отметка о проведении */ }

        private void ShowStudentReport_Click(object sender, RoutedEventArgs e) { /* Отчет по ученику */ }

        /// <summary>
        /// Загружает список учеников текущего пользователя из базы данных в таблицу
        /// </summary>
        private void LoadStudents()
        {
            using (var db = new AppDbContext())
            {
                // Берем учеников только текущего репетитора
                var myStudents = db.Students.Where(s => s.UserId == CurrentUser.Id).ToList();
                StudentsDataGrid.ItemsSource = myStudents;
            }
        }

        /// <summary>
        /// Загружает расписание с учетом выбранных фильтров
        /// </summary>
        private void LoadLessons()
        {
            if (LessonsDataGrid == null || StatusFilterCombo == null) return;

            using (var db = new AppDbContext())
            {
                var myStudentIds = db.Students.Where(s => s.UserId == CurrentUser.Id).Select(s => s.Id).ToList();

                var allLessons = db.Lessons.Include("Student").Where(l => myStudentIds.Contains(l.StudentId)).ToList();

                if (ScheduleDatePicker != null && ScheduleDatePicker.SelectedDate.HasValue)
                {
                    DateTime filterDate = ScheduleDatePicker.SelectedDate.Value.Date;
                    allLessons = allLessons.Where(l => l.Date.Date == filterDate).ToList();
                }

                if (StatusFilterCombo.SelectedIndex == 1)
                    allLessons = allLessons.Where(l => l.Status == LessonStatus.Planned).ToList();
                else if (StatusFilterCombo.SelectedIndex == 2)
                    allLessons = allLessons.Where(l => l.Status == LessonStatus.Completed).ToList();
                else if (StatusFilterCombo.SelectedIndex == 3)
                    allLessons = allLessons.Where(l => l.Status == LessonStatus.Cancelled).ToList();

                LessonsDataGrid.ItemsSource = allLessons.OrderBy(l => l.Date).ToList();
            }
        }

        private void ScheduleDatePicker_SelectedDateChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (IsLoaded)
            {
                LoadLessons();
            }
        }

        private void StatusFilterCombo_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            LoadLessons();
        }

        private void EditLesson_Click(object sender, RoutedEventArgs e)
        {
            var selectedLesson = LessonsDataGrid.SelectedItem as Lesson;
            if (selectedLesson == null)
            {
                MessageBox.Show("Выберите занятие!", "Внимание");
                return;
            }

            LessonDetailsWindow detailsWindow = new LessonDetailsWindow(selectedLesson, true);
            if (detailsWindow.ShowDialog() == true)
            {
                LoadLessons();
            }
        }

        private void ChangeLessonStatus_Click(object sender, RoutedEventArgs e)
        {
            var selectedLesson = LessonsDataGrid.SelectedItem as Lesson;
            if (selectedLesson == null)
            {
                MessageBox.Show("Выберите занятие!", "Внимание");
                return;
            }

            LessonDetailsWindow detailsWindow = new LessonDetailsWindow(selectedLesson, false);
            if (detailsWindow.ShowDialog() == true)
            {
                LoadLessons();
            }
        }

        private void DeleteLesson_Click(object sender, RoutedEventArgs e)
        {
            var selectedLesson = LessonsDataGrid.SelectedItem as Lesson;
            if (selectedLesson == null)
            {
                MessageBox.Show("Выберите занятие для удаления!", "Внимание");
                return;
            }

            if (MessageBox.Show($"Удалить занятие '{selectedLesson.Topic}'?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                using (var db = new AppDbContext())
                {
                    var lessonToDelete = db.Lessons.Find(selectedLesson.Id);
                    if (lessonToDelete != null)
                    {
                        db.Lessons.Remove(lessonToDelete);
                        db.SaveChanges();
                    }
                }
                LoadLessons();
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadLessons();
            LoadBalances();
        }

        /// <summary>
        /// Загружает финансовую сводку по ученикам и общий баланс
        /// </summary>
        private void LoadBalances()
        {
            if (BalancesDataGrid == null) return;

            var facade = new ReportFacade();

            // Получаем сводку по каждому ученику
            var summary = facade.GetBalancesSummary();
            BalancesDataGrid.ItemsSource = summary;

            // Считаем общий баланс
            decimal totalBalance = summary.Sum(s => s.Balance);

            if (totalBalance < 0)
            {
                TotalDebtText.Text = $"{Math.Abs(totalBalance):N0} руб. (долг)";
                TotalDebtText.Foreground = System.Windows.Media.Brushes.Red;
            }
            else if (totalBalance > 0)
            {
                TotalDebtText.Text = $"{totalBalance:N0} руб. (аванс)";
                TotalDebtText.Foreground = System.Windows.Media.Brushes.Green;
            }
            else
            {
                TotalDebtText.Text = "0 руб.";
                TotalDebtText.Foreground = System.Windows.Media.Brushes.Gray;
            }
        }

        private void AddPayment_Click(object sender, RoutedEventArgs e)
        {
            AddPaymentWindow addWindow = new AddPaymentWindow();
            if (addWindow.ShowDialog() == true)
            {
                LoadBalances();
            }
        }

        private void DeletePayment_Click(object sender, RoutedEventArgs e)
        {
            PaymentsListWindow listWindow = new PaymentsListWindow();
            listWindow.ShowDialog();

            LoadBalances();
        }
    }
}