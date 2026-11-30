using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TutorApp
{
    /// <summary>
    /// Класс для отображения финансовой сводки по ученику
    /// </summary>
    public class StudentBalance
    {
        public string StudentName { get; set; }
        public decimal TotalCharged { get; set; } 
        public decimal TotalPaid { get; set; } 
        public decimal Balance { get; set; } 
    }
}
