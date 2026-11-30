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
using System.Windows.Shapes;
using TutorApp.Models;

namespace TutorApp
{
    /// <summary>
    /// Логика взаимодействия для окна добавления оплаты
    /// </summary>
    public partial class AddPaymentWindow : Window
    {
        /// <summary>
        /// Инициализирует окно и загружает список учеников
        /// </summary>
        public AddPaymentWindow()
        {
            InitializeComponent();
            dpDate.SelectedDate = DateTime.Today;
            LoadStudents();
        }

        /// <summary>
        /// Загружает список учеников текущего репетитора
        /// </summary>
        private void LoadStudents()
        {
            using (var db = new AppDbContext())
            {
                var students = db.Students.Where(s => s.UserId == CurrentUser.Id).ToList();
                cbStudents.ItemsSource = students;
            }
        }

        /// <summary>
        /// Сохраняет новую оплату в базу данных
        /// </summary>
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (cbStudents.SelectedItem == null || dpDate.SelectedDate == null || string.IsNullOrWhiteSpace(txtAmount.Text))
            {
                MessageBox.Show("Заполните обязательные поля (Ученик, Дата, Сумма)!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                decimal amount = decimal.Parse(txtAmount.Text);
                int lessonsCount = string.IsNullOrWhiteSpace(txtLessonsCount.Text) ? 0 : int.Parse(txtLessonsCount.Text);
                var selectedStudent = cbStudents.SelectedItem as Student;

                using (var db = new AppDbContext())
                {
                    var newPayment = new Payment
                    {
                        StudentId = selectedStudent.Id,
                        Date = dpDate.SelectedDate.Value,
                        Amount = amount,
                        LessonsCount = lessonsCount,
                        Comment = txtComment.Text.Trim()
                    };

                    db.Payments.Add(newPayment);
                    db.SaveChanges();
                }

                MessageBox.Show("Оплата добавлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка");
            }
        }
    }
}