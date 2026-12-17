using EmployeeManager.Repositories;
using EmployeeManager.Services;
using System.Globalization;

// UTF-8 для вывода — чтобы русские буквы и знак ₽ не превращались в кракозябры
Console.OutputEncoding = System.Text.Encoding.UTF8;

// Файл-хранилище лежит рядом с программой. Все обращения к нему — только через репозиторий
const string dataFile = "employees.csv";
var repository = new FileEmployeeRepository(dataFile);
var service = new EmployeeService(repository);

// Главный цикл: показываем меню, читаем выбор, выполняем пункт — и снова меню.
// Выход только через пункт 0 (return)
while (true)
{
    Console.WriteLine();
    Console.WriteLine("=== Учёт сотрудников ===");
    Console.WriteLine("1. Показать всех");
    Console.WriteLine("2. Добавить сотрудника");
    Console.WriteLine("3. Найти по Id");
    Console.WriteLine("4. Удалить по Id");
    Console.WriteLine("5. Средняя зарплата");
    Console.WriteLine("6. Изменить сотрудника");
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
                            // Телефон показываем только если он указан —
                            // пустые поля не должны выглядеть как «, тел. »
                            Console.WriteLine($"{emp.Id}. {emp.FullName}, {emp.Position}, {emp.Salary} ₽, принят {emp.HireDate:d}" +
                             (string.IsNullOrEmpty(emp.Phone) ? "" : $", тел. {emp.Phone}"));
                    }

                    break;
                }

            case "2":
                {
                    // Порядок ввода «поля -> помощники»: обязательные первыми,
                    // необязательные в конце — чтобы Enter не прерывал ввод важных данных
                    var name = ReadNonEmpty("ФИО: ");
                    var position = ReadNonEmpty("Должность: ");
                    var salary = ReadDecimal("Зарплата: ");
                    var date = ReadDate("Дата приёма: ");

                    var address = ReadOptional("Адрес проживания: ");
                    var phone = ReadPhone("Телефон: ");
                    var about = ReadAbout("Краткая характеристика: ");

                    service.AddEmployee(name, position, salary, date, address, phone, about);
                    Console.WriteLine("Сотрудник добавлен");
                    break;
                }

            case "3":
                {
                    Console.Write("Id: ");
                    var idToFind = int.Parse(Console.ReadLine() ?? "0");
                    var emp = service.GetEmployee(idToFind);

                    // Карточка: заголовок всегда, необязательные поля — только если заполнены
                    Console.WriteLine($"{emp.Id}. {emp.FullName}, {emp.Position}, {emp.Salary} ₽");
                    Console.WriteLine($"   Принят: {emp.HireDate:d}");
                    if (!string.IsNullOrEmpty(emp.Address)) Console.WriteLine($"   Адрес: {emp.Address}");
                    if (!string.IsNullOrEmpty(emp.Phone)) Console.WriteLine($"   Телефон: {emp.Phone}");
                    if (!string.IsNullOrEmpty(emp.About)) Console.WriteLine($"   О себе: {emp.About}");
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
                    // :N2 — два знака после запятой с разделителями разрядов
                    Console.WriteLine($"Средняя зарплата: {service.AverageSalary():N2} ₽");
                    break;
                }

            case "6":
                {
                    Console.Write("Id: ");
                    var idToEdit = int.Parse(Console.ReadLine() ?? "0");

                    // Вариант 1 (простой): все поля вводятся заново целиком.
                    // Вариант 2 (Enter — оставить старое) — возможный будущий рефакторинг
                    Console.WriteLine("Введите новые значения (они заменят старые):");
                    var name = ReadNonEmpty("ФИО: ");
                    var position = ReadNonEmpty("Должность: ");
                    var salary = ReadDecimal("Зарплата: ");
                    var date = ReadDate("Дата приёма: ");
                    var address = ReadOptional("Адрес проживания: ");
                    var phone = ReadPhone("Телефон: ");
                    var about = ReadAbout("Краткая характеристика: ");

                    service.UpdateEmployee(idToEdit, name, position, salary, date, address, phone, about);
                    Console.WriteLine("✅ Сотрудник изменён");
                    break;
                }

            case "0":
                return;

            default:
                Console.WriteLine("Нет такого пункта");
                break;
        }
    }
    // Общий предохранитель: любые ошибки из switch (например, несуществующий Id
    // или нечисловой ввод) показываются сообщением и не роняют программу —
    // цикл продолжается с меню
    catch (Exception ex)
    {
        Console.WriteLine($"Ошибка: {ex.Message}");
    }

    // ---------- Помощники ввода ----------
    // Каждый помощник сам не даёт вводу «сломаться»: крутит цикл,
    // пока пользователь не введёт корректное значение. Сервис при этом
    // остаётся второй линией проверки — он защищает данные от любых источников,
    // а не только от консоли.

    /// <summary>Читает положительное число. Ноль и текст не проходят.</summary>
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

    /// <summary>
    /// Читает дату в одном из понятных форматов. TryExact пробует каждый
    /// из списка по очереди. Будущее запрещено: дата приёма не может быть впереди.
    /// </summary>
    static DateTime ReadDate(string prompt)
    {
        string[] formats =
        {
        "dd.MM.yyyy",   // 15.12.1990
        "dd.MM.yy",     // 15.12.90
        "d.MM.yyyy",    // 5.12.1990
        "d.M.yyyy",     // 5.6.1990
        "dd/MM/yyyy",   // 15/12/1990
        "d/M/yyyy",     // 5/6/1990
        "yyyy-MM-dd"    // 1990-12-15
    };

        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();

            if (!DateTime.TryParseExact(input, formats,
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            {
                Console.WriteLine("Не похоже на дату. Примеры: 15.12.1990, 15.12.90, 1990-12-15. Попробуйте ещё раз.");
                continue;
            }

            if (date > DateTime.Today)
            {
                Console.WriteLine("Дата не может быть из будущего. Попробуйте ещё раз.");
                continue;
            }

            return date;
        }
    }

    /// <summary>Читает непустую строку. Пробелы по краям отбрасываются.</summary>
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

    /// <summary>Читает необязательную строку: Enter возвращает пустую строку «не указано».</summary>
    static string ReadOptional(string prompt)
    {
        Console.Write(prompt + " (Enter — пропустить): ");
        return Console.ReadLine()?.Trim() ?? "";
    }

    /// <summary>
    /// Читает телефон: Enter — пропустить. Перед проверкой убираем пробелы, тире
    /// и скобки (чтобы «+7 926 123-45-67» проходило), но сохраняем строку как ввёл
    /// пользователь — в красивом виде, а не в пережёванном.
    /// </summary>
    static string ReadPhone(string prompt)
    {
        while (true)
        {
            Console.Write(prompt + " (Enter — пропустить): ");
            var input = Console.ReadLine()?.Trim() ?? "";

            if (input.Length == 0)
                return "";

            // Убираем пробелы, тире и скобки — остаться должны только цифры
            var cleaned = input.Replace(" ", "").Replace("-", "")
                               .Replace("(", "").Replace(")", "");
            if (cleaned.StartsWith("+")) cleaned = cleaned.Substring(1);

            if (cleaned.Length > 0 && cleaned.All(char.IsDigit))
                return input;

            Console.WriteLine("Телефон должен состоять из цифр, например +7 926 123-45-67. Попробуйте ещё раз.");
        }
    }

    /// <summary>Читает необязательную характеристику длиной до 200 символов.</summary>
    static string ReadAbout(string prompt)
    {
        while (true)
        {
            Console.Write(prompt + " (Enter — пропустить): ");
            var input = Console.ReadLine()?.Trim() ?? "";

            if (input.Length <= 200)
                return input;

            Console.WriteLine("Слишком длинно — максимум 200 символов. Сократите.");
        }
    }
}



