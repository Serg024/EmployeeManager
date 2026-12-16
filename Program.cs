using EmployeeManager.Repositories;
using EmployeeManager.Services;

Console.OutputEncoding = System.Text.Encoding.UTF8;

const string dataFile = "employees.csv";
var repository = new FileEmployeeRepository(dataFile);
var service = new EmployeeService(repository);

while (true)
{
    Console.WriteLine();
    Console.WriteLine("=== Учёт сотрудников ===");
    Console.WriteLine("1. Показать всех");
    Console.WriteLine("2. Добавить сотрудника");
    Console.WriteLine("3. Найти по Id");
    Console.WriteLine("4. Удалить по Id");
    Console.WriteLine("5. Средняя зарплата");
    Console.WriteLine("0. Выход");
    Console.Write("Выберите пункт: ");

    var choice = Console.ReadLine();
    try
    {
        switch (choice)
        {
            case "1":
                {
                    var employees = service.GetAllEmployees();
                    if (employees.Count == 0)
                    {
                        Console.WriteLine("Список пуст");
                    }
                    else
                    {
                        foreach (var emp in employees)
                            Console.WriteLine($"{emp.Id}. {emp.FullName}, {emp.Position}, {emp.Salary} ₽, принят {emp.HireDate:d}");
                    }

                    break;
                }

            case "2":
                {
                    var name = ReadNonEmpty("ФИО: ");

                    var position = ReadNonEmpty("Должность: ");

                    var salary = ReadDecimal("Зарплата: ");

                    var date = ReadDate("Дата приёма (гггг-мм-дд): ");


                    service.AddEmployee(name, position, salary, date);
                    Console.WriteLine("Сотрудник добавлен");
                    break;
                }

            case "3":
                {
                    Console.Write("Id: ");
                    var idToFind = int.Parse(Console.ReadLine() ?? "0");
                    var emp = service.GetEmployee(idToFind);
                    Console.WriteLine($"{emp.Id}. {emp.FullName}, {emp.Position}, {emp.Salary} ₽");
                    break;
                }

            case "4":
                {
                    Console.Write("Id: ");
                    var idToDelete = int.Parse(Console.ReadLine() ?? "0");
                    Console.WriteLine(service.DeleteEmployee(idToDelete) ? "Удалён" : "Сотрудник не найден");
                    break;
                }

            case "5":
                {
                    Console.WriteLine($"Средняя зарплата: {service.AverageSalary():N2} ₽");
                    break;
                }

            case "0":
                return;

            default:
                Console.WriteLine("Нет такого пункта");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Ошибка: {ex.Message}");
    }
    static decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();
            if (decimal.TryParse(input, out var value) && value > 0)
                return value;

            Console.WriteLine("Нужно положительное число, например 150000. Попробуйте ещё раз.");
        }
    }

    static DateTime ReadDate(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();
            if (DateTime.TryParse(input, out var date) && date <= DateTime.Today)
                return date;

            Console.WriteLine("Нужна дата в формате гггг-мм-дд, не из будущего. Попробуйте ещё раз.");
        }
    }
    static string ReadNonEmpty(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine()?.Trim() ?? "";

            if (input.Length > 0)
                return input;

            Console.WriteLine("Значение не может быть пустым. Попробуйте ещё раз.");
        }
    }

}


