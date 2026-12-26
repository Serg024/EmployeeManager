using System.Globalization;
using EmployeeManager.Models;

namespace EmployeeManager.Services;

/// <summary>
/// Формирует текстовые строки списка сотрудников для печати.
/// Рисованием занимается форма — этот класс только готовит данные.
/// </summary>
public static class EmployeeTextPrinter
{
    public static List<string> GetPrintLines(IEnumerable<Employee> employees)
    {
        var lines = new List<string>
        {
            $"Список сотрудников — {DateTime.Now:dd.MM.yyyy}",
            ""
        };

        foreach (var e in employees)
        {
            lines.Add($"{e.Id}. {e.FullName} — {e.Position}, {FormatSalary(e.Salary)}, принят {e.HireDate:dd.MM.yyyy}");
            if (!string.IsNullOrWhiteSpace(e.Phone))
                lines.Add($"   Телефон: {e.Phone}");
        }

        return lines;
    }

    private static string FormatSalary(decimal salary) =>
        salary.ToString("N0", CultureInfo.GetCultureInfo("ru-RU")) + " ₽";
}

