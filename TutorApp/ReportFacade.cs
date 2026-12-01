using System;
using System.Collections.Generic;
using System.Linq;
using TutorApp.Models;

namespace TutorApp
{
    /// <summary>
    /// Паттерн "Фасад" для расчета финансовых показателей и формирования отчетов
    /// </summary>
    public class ReportFacade
    {
        /// <summary>
        /// Рассчитывает задолженность конкретного ученика (Стоимость проведенных уроков минус оплаты)
        /// </summary>
        /// <param name="studentId">ID ученика</param>
        /// <returns>Сумма задолженности</returns>
        public decimal CalculateStudentDebt(int studentId)
        {
            using (var db = new AppDbContext())
            {
                var completedLessons = db.Lessons
                    .Where(l => l.StudentId == studentId && l.Status == LessonStatus.Completed)
                    .ToList();

                decimal totalCost = completedLessons.Sum(l => l.Price);

                var totalPaid = db.Payments
                    .Where(p => p.StudentId == studentId)
                    .Sum(p => (decimal?)p.Amount) ?? 0;

                return totalCost - totalPaid;
            }
        }

        /// <summary>
        /// Рассчитывает общую задолженность по всем ученикам текущего репетитора
        /// </summary>
        /// <returns>Общая сумма задолженности</returns>
        public decimal CalculateTotalDebt()
        {
            using (var db = new AppDbContext())
            {
                var myStudentIds = db.Students.Where(s => s.UserId == CurrentUser.Id).Select(s => s.Id).ToList();

                decimal totalDebt = 0;
                foreach (var id in myStudentIds)
                {
                    totalDebt += CalculateStudentDebt(id);
                }
                return totalDebt;
            }
        }

        /// <summary>
        /// Формирует финансовую сводку по всем ученикам текущего репетитора
        /// </summary>
        /// <returns>Список объектов StudentBalance</returns>
        public List<StudentBalance> GetBalancesSummary()
        {
            using (var db = new AppDbContext())
            {
                var result = new List<StudentBalance>();
                var myStudents = db.Students.Where(s => s.UserId == CurrentUser.Id).ToList();

                foreach (var student in myStudents)
                {
                    var completedLessons = db.Lessons
                        .Where(l => l.StudentId == student.Id && l.Status == LessonStatus.Completed)
                        .ToList();

                    decimal charged = completedLessons.Sum(l => l.Price);

                    var paid = db.Payments
                        .Where(p => p.StudentId == student.Id)
                        .Sum(p => (decimal?)p.Amount) ?? 0;

                    result.Add(new StudentBalance
                    {
                        StudentName = $"{student.LastName} {student.FirstName}",
                        TotalCharged = charged,
                        TotalPaid = paid,
                        Balance = paid - charged // Если с минусом — долг, если с плюсом — аванс
                    });
                }
                return result;
            }
        }

        /// <summary>
        /// Формирует текстовый отчет по задолженностям всех учеников
        /// </summary>
        public string GenerateDebtReport()
        {
            var summary = GetBalancesSummary();
            var report = new System.Text.StringBuilder();
            report.AppendLine("=== ОТЧЕТ ПО ЗАДОЛЖЕННОСТЯМ ===");
            report.AppendLine();

            foreach (var item in summary)
            {
                if (item.Balance < 0)
                    report.AppendLine($"{item.StudentName}: долг {Math.Abs(item.Balance):N0} руб.");
                else if (item.Balance > 0)
                    report.AppendLine($"{item.StudentName}: аванс {item.Balance:N0} руб.");
                else
                    report.AppendLine($"{item.StudentName}: нет задолженности (0 руб.)");
            }

            report.AppendLine();
            decimal total = summary.Sum(s => s.Balance);
            report.AppendLine($"ИТОГО: {(total < 0 ? $"общий долг {Math.Abs(total):N0} руб." : $"общий аванс {total:N0} руб.")}");

            return report.ToString();
        }

        /// <summary>
        /// Формирует текстовый отчет по успеваемости (оценкам) всех учеников
        /// </summary>
        public string GenerateGradesReport()
        {
            var report = new System.Text.StringBuilder();
            report.AppendLine("=== ОТЧЕТ ПО УСПЕВАЕМОСТИ ===");
            report.AppendLine();

            using (var db = new AppDbContext())
            {
                var myStudentIds = db.Students.Where(s => s.UserId == CurrentUser.Id).Select(s => s.Id).ToList();

                var lessons = db.Lessons.Include("Student")
                    .Where(l => myStudentIds.Contains(l.StudentId) && l.Status == LessonStatus.Completed && l.Grade != null)
                    .OrderBy(l => l.Student.LastName)
                    .ToList();

                if (!lessons.Any())
                {
                    return "Нет данных об оценках. Проведите занятия и выставьте оценки.";
                }

                var grouped = lessons.GroupBy(l => l.Student);
                foreach (var group in grouped)
                {
                    report.AppendLine($"Ученик: {group.Key.LastName} {group.Key.FirstName}");
                    foreach (var lesson in group)
                    {
                        report.AppendLine($"  - {lesson.Date:dd.MM.yyyy}: Оценка {lesson.Grade} (Тема: {lesson.Topic})");
                    }
                    report.AppendLine($"  Средний балл: {group.Average(l => l.Grade):F1}");
                    report.AppendLine();
                }
            }
            return report.ToString();
        }
    }
}