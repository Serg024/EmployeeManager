using System;
using System.Collections.Generic;
using EmployeeManager.Models;
using System.Globalization;

namespace EmployeeManager.Repositories;

/// <summary>
/// Хранилище сотрудников в CSV-файле. Файл — единственное «место хранения»:
/// после каждой операции (добавление, изменение, удаление) список полностью
/// перезаписывается на диск. Для маленьких объёмов это простое и надёжное решение.
///
/// Ограничение: ';' используется как разделитель, поэтому если в тексте полей
/// (например, в адресе) встретится точка с запятой, строка при чтении разъедется.
/// Для учебного проекта это приемлемо; правильное решение — экранирование или JSON.
/// </summary>
public class FileEmployeeRepository : IEmployeeRepository
{
    private readonly string _filePath;
    private int _nextId = 1;

    /// <summary>
    /// Создаёт репозиторий и сразу загружает данные из файла.
    /// Программа в других местах файл не открывает — только через репозиторий.
    /// </summary>
    public FileEmployeeRepository(string filePath)
    {
        _filePath = filePath;
        Load();
    }

    private readonly List<Employee> _employees = new();

    /// <summary>Возвращает копию списка всех сотрудников.</summary>
    public List<Employee> GetAll() => _employees.ToList();

    /// <summary>Находит сотрудника по Id; если такого нет — возвращает null.</summary>
    public Employee? GetById(int id) =>
        _employees.FirstOrDefault(e => e.Id == id);

    /// <summary>
    /// Добавляет сотрудника: назначает ему следующий свободный Id
    /// и сразу сохраняет список на диск.
    /// </summary>
    public void Add(Employee employee)
    {
        employee.Id = _nextId++;
        _employees.Add(employee);
        Save();
    }

    /// <summary>
    /// Заменяет данные существующего сотрудника найденного по Id.
    /// Меняем поля у объекта из списка (existing), а не подменяем объект целиком —
    /// так сохраняется порядок элементов в списке.
    /// </summary>
    public void Update(Employee employee)
    {
        var existing = GetById(employee.Id)
            ?? throw new InvalidOperationException($"Сотрудник {employee.Id} не найден");
        existing.FullName = employee.FullName;
        existing.Position = employee.Position;
        existing.Salary = employee.Salary;
        existing.HireDate = employee.HireDate;
        existing.Address = employee.Address;
        existing.Phone = employee.Phone;
        existing.About = employee.About;

        Save();
    }

    /// <summary>Удаляет сотрудника по Id; возвращает false, если такого не было.</summary>
    public bool Delete(int id)
    {
        var existing = GetById(id);
        if (existing is null) return false;
        _employees.Remove(existing);
        Save();
        return true;
    }

    /// <summary>
    /// Загружает сотрудников из CSV при старте программы.
    /// Первая строка файла — заголовок с именами колонок, поэтому пропускается.
    /// </summary>
    private void Load()
    {
        // Нет файла (первый запуск) — начинаем с пустым списком, ошибки не будет
        if (!File.Exists(_filePath)) return;

        foreach (var line in File.ReadAllLines(_filePath).Skip(1))
        {
            var parts = line.Split(';');
            // Повреждённая или пустая строка — пропускаем, а не роняем программу
            if (parts.Length < 5) continue;

            // Обратная совместимость: в старых файлах новых колонок нет —
            // тогда необязательные поля остаются пустыми строками.
            // При следующем же сохранении файл перепишется в новом формате.
            var address = parts.Length > 5 ? parts[5] : "";
            var phone = parts.Length > 6 ? parts[6] : "";
            var about = parts.Length > 7 ? parts[7] : "";

            _employees.Add(new Employee
            {
                Id = int.Parse(parts[0]),
                FullName = parts[1],
                Position = parts[2],
                // InvariantCulture — чтобы числа с точкой и запятой читались одинаково
                // на любом компьютере, независимо от региональных настроек Windows
                Salary = decimal.Parse(parts[3], CultureInfo.InvariantCulture),
                HireDate = DateTime.Parse(parts[4]),
                Address = address,
                Phone = phone,
                About = about
            });
        }

        // Id генерируем как «максимум + 1», чтобы новый номер не совпал
        // с существующими после того, как какие-то сотрудники были удалены
        if (_employees.Count > 0)
            _nextId = _employees.Max(e => e.Id) + 1;
    }

    /// <summary>
    /// Полностью перезаписывает CSV-файл текущим состоянием списка.
    /// Дата пишется строго в формате yyyy-MM-dd — без локальных вариаций.
    /// </summary>
    private void Save()
    {
        var lines = new List<string> { "Id;FullName;Position;Salary;HireDate;Address;Phone;About" };
        lines.AddRange(_employees.Select(e =>
            $"{e.Id};{e.FullName};{e.Position};{e.Salary};{e.HireDate:yyyy-MM-dd};{e.Address};{e.Phone};{e.About}"));

        File.WriteAllLines(_filePath, lines);
    }
}


