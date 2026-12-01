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

namespace TutorApp
{
    /// <summary>
    /// Логика взаимодействия для окна просмотра отчетов
    /// </summary>
    public partial class ReportWindow : Window
    {
        /// <summary>
        /// Инициализирует окно отчета и выводит в него текст
        /// </summary>
        /// <param name="title">Заголовок отчета</param>
        /// <param name="content">Текст отчета</param>
        public ReportWindow(string title, string content)
        {
            InitializeComponent();
            ReportTitle.Text = title;
            ReportText.Text = content;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}