using System;
using System.Collections.Generic;
using System.Text;
using EmployeeManager.Models;
using System.Globalization;

namespace EmployeeManager.Repositories;

public class FileEmployeeRepository : IEmployeeRepository
{
    private readonly string _filePath;
    private int _nextId = 1;

    public FileEmployeeRepository(string filePath)
    {
        _filePath = filePath;
        Load();
    }

    private readonly List<Employee> _employees = new();

    public List<Employee> GetAll() => _employees.ToList();

    public Employee? GetById(int id) =>
        _employees.FirstOrDefault(e => e.Id == id);

    public void Add(Employee employee)
    {
        employee.Id = _nextId++;
        _employees.Add(employee);
        Save();
    }

    public void Update(Employee employee)
    {
        var existing = GetById(employee.Id)
            ?? throw new InvalidOperationException($"Сотрудник {employee.Id} не найден");
        existing.FullName = employee.FullName;
        existing.Position = employee.Position;
        existing.Salary = employee.Salary;
        existing.HireDate = employee.HireDate;
        Save();
    }

    public bool Delete(int id)
    {
        var existing = GetById(id);
        if (existing is null) return false;
        _employees.Remove(existing);
        Save();
        return true;
    }

    private void Load()
    {
        if (!File.Exists(_filePath)) return;

        foreach (var line in File.ReadAllLines(_filePath).Skip(1))
        {
            var parts = line.Split(';');
            if (parts.Length < 5) continue;

            _employees.Add(new Employee
            {
                Id = int.Parse(parts[0]),
                FullName = parts[1],
                Position = parts[2],
                Salary = decimal.Parse(parts[3], CultureInfo.InvariantCulture),
                HireDate = DateTime.Parse(parts[4])
            });
        }

        if (_employees.Count > 0)
            _nextId = _employees.Max(e => e.Id) + 1;
    }

    private void Save()
    {
        var lines = new List<string> { "Id;FullName;Position;Salary;HireDate" };
        lines.AddRange(_employees.Select(e =>
            $"{e.Id};{e.FullName};{e.Position};{e.Salary};{e.HireDate:yyyy-MM-dd}"));

        File.WriteAllLines(_filePath, lines);
    }
}

