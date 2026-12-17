using EmployeeManager.Repositories;
using EmployeeManager.Services;
using System.Globalization;

// UTF-8 для вывода — чтобы русские буквы и знак ₽ не превращались в кракозябры
Console.OutputEncoding = System.Text.Encoding.UTF8;

// Файл-хранилище лежит рядом с программой. Все обращения к нему — только через репозиторий
const string dataFile = @"C:\Projects\EmployeeManager\employees.csv";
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

                    var emp = service.GetEmployee(idToEdit);

                    // Показываем карточку — редактируем, глядя на текущие значения
                    Console.WriteLine($"Редактирование: {emp.Id}. {emp.FullName}, {emp.Position}, {emp.Salary} ₽");
                    Console.WriteLine("Enter — оставить значение без изменения.");
                    Console.WriteLine();

                    // Enter — оставить старое. Редактируем по одному полю, без «всё заново»
                    var name = ReadEditString("ФИО", emp.FullName, required: true);
                    var position = ReadEditString("Должность", emp.Position, required: true);
                    var salary = ReadEditDecimal("Зарплата", emp.Salary);
                    var hireDate = ReadEditDate("Дата приёма", emp.HireDate);
                    var phone = ReadEditPhone("Телефон", emp.Phone);
                    var address = ReadEditString("Адрес", emp.Address, required: false);
                    var about = ReadEditString("Краткая характеристика", emp.About, required: false);

                    service.UpdateEmployee(idToEdit, name, position, salary, hireDate, phone, address, about);

                    Console.WriteLine("Сотрудник обновлён.");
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
    /// <summary>Редактирование строки: Enter — оставить старое значение.</summary>
    static string ReadEditString(string prompt, string current, bool required)
    {
        while (true)
        {
            Console.Write($"{prompt} [{current}] (Enter — оставить): ");
            var input = Console.ReadLine()?.Trim() ?? "";

            // Enter или только пробелы — оставляем старое
            if (input == "") return current;

            // Обязательное поле нельзя сделать пустым
            if (required && input.Length == 0)
            {
                Console.WriteLine("Значение не может быть пустым. Попробуйте ещё раз.");
                continue;
            }
            return input;
        }
    }

    /// <summary>Редактирование зарплаты: Enter — оставить старое значение.</summary>
    static decimal ReadEditDecimal(string prompt, decimal current)
    {
        while (true)
        {
            Console.Write($"{prompt} [{current}] (Enter — оставить): ");
            var input = Console.ReadLine()?.Trim() ?? "";
            if (input == "") return current;

            if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out var value)
                && value > 0)
                return value;

            Console.WriteLine("Введите положительное число, например 75000. Попробуйте ещё раз.");
        }
    }

    /// <summary>Редактирование даты: Enter — оставить старое значение.</summary>
    static DateTime ReadEditDate(string prompt, DateTime current)
    {
        while (true)
        {
            Console.Write($"{prompt} [{current:d}] (Enter — оставить): ");
            var input = Console.ReadLine()?.Trim() ?? "";
            if (input == "") return current;

            if (DateTime.TryParseExact(input, new[] { "dd.MM.yyyy", "d.M.yyyy", "dd/MM/yyyy", "yyyy-MM-dd" },
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
                && date <= DateTime.Today)
                return date;

            Console.WriteLine("Введите дату в формате дд.ММ.гггг (не из будущего). Попробуйте ещё раз.");
        }
    }

    /// <summary>Редактирование телефона: Enter — оставить старое значение.</summary>
    static string ReadEditPhone(string prompt, string current)
    {
        while (true)
        {
            Console.Write($"{prompt} [{current}] (Enter — оставить): ");
            var input = Console.ReadLine()?.Trim() ?? "";
            if (input == "") return current;

            var cleaned = input.Replace(" ", "").Replace("-", "")
                               .Replace("(", "").Replace(")", "");
            if (cleaned.StartsWith("+")) cleaned = cleaned.Substring(1);

            if (cleaned.Length > 0 && cleaned.All(char.IsDigit)) return input;

            Console.WriteLine("Телефон — только цифры (плюс, пробелы и тире допустимы). Попробуйте ещё раз.");
        }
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



