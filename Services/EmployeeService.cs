using System;
using System.Collections.Generic;
using EmployeeManager.Models;
using EmployeeManager.Repositories;

namespace EmployeeManager.Services;

/// <summary>
/// Сервис — «привратник» данных: вся работа с сотрудниками идёт только через него.
/// Здесь живут бизнес-правила (валидация), а хранение — в репозитории.
/// Если завтра появится веб-интерфейс или вторая программа, они будут пользоваться
/// этим же сервисом и автоматически получат те же проверки.
/// </summary>
public class EmployeeService
{
    private readonly IEmployeeRepository _repository;

    public EmployeeService(IEmployeeRepository repository)
    {
        _repository = repository;        
    }
    // мы объявили правило один раз («сотрудник обязан иметь ФИО, должность и неотрицательную зарплату»),
    // а теперь применяем его при каждой операции, которая создаёт или меняет сотрудника. Обе операции проходят
    // через одну и ту же проверку — но сама проверка существует в единственном экземпляре.
    private void Validate(string fullName, string position, decimal salary)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Заполните ФИО");
        if (string.IsNullOrWhiteSpace(position))
            throw new ArgumentException("Заполните должность");
        if (salary < 0)
            throw new ArgumentException("Зарплата не может быть отрицательной");
    }

    public List<Employee> GetAllEmployees() => _repository.GetAll();

    /// <summary>
    /// Возвращает сотрудника по Id или бросает EmployeeNotFoundException,
    /// если такого не существует. Исключение — для случаев «сотрудника нет вообще»,
    /// а не для неудачного ввода пользователя.
    /// </summary>
    public Employee GetEmployee(int id) =>
        _repository.GetById(id)
        ?? throw new EmployeeNotFoundException(id);

    /// <summary>
    /// Добавляет нового сотрудника. Перед сохранением проверяет данные:
    /// ФИО и должность не пустые, зарплата неотрицательная, характеристика до 200 символов.
    /// Проверка «зарплата больше нуля» живёт в консольном вводе (ReadDecimal) —
    /// чтобы не дублировать её здесь.
    /// </summary>
    public void AddEmployee(string fullName, string position, decimal salary, DateTime hireDate,
                        string address = "", string phone = "", string about = "")
    {
        Validate(fullName, position, salary);   // вызов 1 одного и того же метода Validate

        if (about.Length > 200)
            throw new ArgumentException("Характеристика не может быть длиннее 200 символов");

        _repository.Add(new Employee
        {
            FullName = fullName.Trim(),
            Position = position.Trim(),
            Salary = salary,
            HireDate = hireDate,
            Address = address.Trim(),
            Phone = phone.Trim(),
            About = about.Trim()
        });
    }

    /// <summary>
    /// Изменяет данные существующего сотрудника. Проверки те же, что и при добавлении —
    /// данные сотрудника обязаны быть корректными независимо от того, как они попали в систему.
    /// </summary>
    public void UpdateEmployee(int id, string fullName, string position, decimal salary, DateTime hireDate,
                           string address = "", string phone = "", string about = "")
    {
        Validate(fullName, position, salary);   // вызов 2 одного и того же метода Validate

        if (about.Length > 200)
            throw new ArgumentException("Характеристика не может быть длиннее 200 символов");

        var existing = GetEmployee(id); // бросит исключение, если не найден
        existing.FullName = fullName.Trim();
        existing.Position = position.Trim();
        existing.Salary = salary;
        existing.HireDate = hireDate;
        existing.Address = address.Trim();
        existing.Phone = phone.Trim();
        existing.About = about.Trim();
        _repository.Update(existing);
    }

    /// <summary>Удаляет сотрудника по Id; false — если сотрудника с таким Id не было.</summary>
    public bool DeleteEmployee(int id) => _repository.Delete(id);

    /// <summary>
    /// Ищет сотрудников, в чьём ФИО встречается фрагмент (без учёта регистра).
    /// «На будущее» — пункт меню для него появится позже.
    /// </summary>
    public List<Employee> SearchByName(string fragment) =>
        _repository.GetAll()
            .Where(e => e.FullName.Contains(fragment, StringComparison.OrdinalIgnoreCase))
            .ToList();

    /// <summary>
    /// Средняя зарплата по всем сотрудникам. Для пустого списка возвращает 0,
    /// а не делит на ноль — иначе Average бросил бы исключение.
    /// </summary>
    public decimal AverageSalary() =>
        _repository.GetAll().Count == 0 ? 0 : _repository.GetAll().Average(e => e.Salary);

    /// <summary>
    /// Возвращает список сотрудников с указанной должностью (без учёта регистра).
    /// Пустая строка или null — весь список (фильтр «снят»).
    /// </summary>
    public List<Employee> FilterByPosition(string position)
    {
        if (string.IsNullOrWhiteSpace(position))
            return GetAllEmployees(); // фильтр не задан — показываем всех

        return _repository.GetAll()
            .Where(e => e.Position.Equals(position.Trim(),
                         StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    /// <summary>
    /// Возвращает сотрудников, чья зарплата входит в диапазон [min, max].
    /// </summary>
    public List<Employee> FilterBySalary(decimal min, decimal max)
    {
        if (min > max)
            throw new ArgumentException("Минимум не может быть больше максимума");

        return _repository.GetAll()
            .Where(e => e.Salary >= min && e.Salary <= max)
            .ToList();
    }
    /// <summary>
    /// Возвращает уникальные должности всех сотрудников (без повторов, по алфавиту).
    /// </summary>
    public List<string> GetPositions()
    {
        return _repository.GetAll()
            .Select(e => e.Position)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(p => p, StringComparer.CurrentCulture)
            .ToList();
    }
    /// <summary>
    /// Фильтр + сортировка одним запросом.
    /// Пустая позиция и null-границы означают «без фильтра по этому критерию».
    /// sortBy: null — не сортировать; "name" — по имени; "salaryAsc" / "salaryDesc" — по зарплате.
    /// </summary>
    public List<Employee> Filter(string position, decimal? minSalary,
    decimal? maxSalary, string? sortBy = null)
    {
        // 1. Фильтруем — та же логика, что и раньше
        var query = _repository.GetAll().AsQueryable();

        if (!string.IsNullOrWhiteSpace(position))
            query = query.Where(e => e.Position == position);

        if (minSalary.HasValue)
            query = query.Where(e => e.Salary >= minSalary.Value);

        if (maxSalary.HasValue)
            query = query.Where(e => e.Salary <= maxSalary.Value);

        // 2. Сортируем — в зависимости от варианта
        switch (sortBy)
        {
            case "name":
                return query.OrderBy(e => e.FullName).ToList();
            case "salaryAsc":
                return query.OrderBy(e => e.Salary).ToList();
            case "salaryDesc":
                return query.OrderByDescending(e => e.Salary).ToList();
            default:
                return query.ToList();   // сортировка не задана — просто фильтр
        }
    }

    /// <summary>
    /// Возвращает всех сотрудников по алфавиту (по фамилии/имени).
    /// Хранилище не меняет — это то же «представление», что и фильтр.
    /// </summary>
    public List<Employee> SortByFullName()
    {
        return _repository.GetAll()
            .OrderBy(e => e.FullName)
            .ToList();
    }

    /// <summary>
    /// Возвращает всех сотрудников по зарплате.
    /// descending = false — от меньшей к большей, true — наоборот.
    /// </summary>
    public List<Employee> SortBySalary(bool descending)
    {
        if (descending)
            return _repository.GetAll()
                .OrderByDescending(e => e.Salary)
                .ToList();

        return _repository.GetAll()
            .OrderBy(e => e.Salary)
            .ToList();
    }

}

