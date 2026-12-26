using ClosedXML.Excel;
using EmployeeManager.Models;

namespace EmployeeManager.Services;

/// <summary>
/// Экспорт списка сотрудников в файл Excel (.xlsx).
/// </summary>
public static class ExcelExporter
{
    public static void Export(IEnumerable<Employee> employees, string filePath)
    {
        using var workbook = new XLWorkbook();
        var ws = workbook.Worksheets.Add("Сотрудники");

        // Заголовки
        ws.Cell(1, 1).Value = "Id";
        ws.Cell(1, 2).Value = "ФИО";
        ws.Cell(1, 3).Value = "Должность";
        ws.Cell(1, 4).Value = "Зарплата";
        ws.Cell(1, 5).Value = "Дата приёма";
        ws.Cell(1, 6).Value = "Телефон";
        ws.Cell(1, 7).Value = "Адрес";

        // Данные — со второй строки
        int row = 2;
        foreach (var e in employees)
        {
            ws.Cell(row, 1).Value = e.Id;
            ws.Cell(row, 2).Value = e.FullName;
            ws.Cell(row, 3).Value = e.Position;
            ws.Cell(row, 4).Value = e.Salary;      // числом — в Excel можно суммировать
            ws.Cell(row, 5).Value = e.HireDate;    // датой — сортируется и форматируется
            ws.Cell(row, 6).Value = e.Phone;
            ws.Cell(row, 7).Value = e.Address;
            row++;
        }

        // Ширина колонок — по самому длинному содержимому
        ws.Columns().AdjustToContents();

        workbook.SaveAs(filePath);
    }
}
