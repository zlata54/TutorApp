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
    }
}