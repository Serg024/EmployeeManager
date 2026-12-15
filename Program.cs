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
                    Console.Write("ФИО: ");
                    var name = Console.ReadLine() ?? "";

                    Console.Write("Должность: ");
                    var position = Console.ReadLine() ?? "";

                    Console.Write("Зарплата: ");
                    var salary = decimal.Parse(Console.ReadLine() ?? "0");

                    Console.Write("Дата приёма (гггг-мм-дд): ");
                    var date = DateTime.Parse(Console.ReadLine() ?? DateTime.Today.ToString("yyyy-MM-dd"));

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
}


