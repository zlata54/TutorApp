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
    /// Логика взаимодействия для окна истории оплат
    /// </summary>
    public partial class PaymentsListWindow : Window
    {
        public PaymentsListWindow()
        {
            InitializeComponent();
            LoadPayments();
        }

        /// <summary>
        /// Загружает все оплаты текущего репетитора
        /// </summary>
        private void LoadPayments()
        {
            using (var db = new AppDbContext())
            {
                var myStudentIds = db.Students.Where(s => s.UserId == CurrentUser.Id).Select(s => s.Id).ToList();
                var payments = db.Payments.Include("Student")
                    .Where(p => myStudentIds.Contains(p.StudentId))
                    .OrderByDescending(p => p.Date)
                    .ToList();

                AllPaymentsGrid.ItemsSource = payments;
            }
        }

        /// <summary>
        /// Удаляет выбранную оплату
        /// </summary>
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedPayment = AllPaymentsGrid.SelectedItem as Payment;
            if (selectedPayment == null)
            {
                MessageBox.Show("Выберите оплату для удаления!", "Внимание");
                return;
            }

            if (MessageBox.Show($"Удалить оплату на сумму {selectedPayment.Amount} руб.?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                using (var db = new AppDbContext())
                {
                    var paymentToDelete = db.Payments.Find(selectedPayment.Id);
                    if (paymentToDelete != null)
                    {
                        db.Payments.Remove(paymentToDelete);
                        db.SaveChanges();
                    }
                }
                LoadPayments(); 
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
            this.Close();
        }
    }
}