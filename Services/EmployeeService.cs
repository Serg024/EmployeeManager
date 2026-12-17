using System;
using System.Collections.Generic;
using System.Text;
using EmployeeManager.Models;
using EmployeeManager.Repositories;

namespace EmployeeManager.Services;

public class EmployeeService
{
    private readonly IEmployeeRepository _repository;

    public EmployeeService(IEmployeeRepository repository)
    {
        _repository = repository;
    }

    public List<Employee> GetAllEmployees() => _repository.GetAll();

    public Employee GetEmployee(int id) =>
    _repository.GetById(id)
    ?? throw new EmployeeNotFoundException(id);

    public void AddEmployee(string fullName, string position, decimal salary, DateTime hireDate,
                        string address = "", string phone = "", string about = "")
    {

        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("ФИО не может быть пустым");
        if (salary < 0)
            throw new ArgumentException("Зарплата не может быть отрицательной");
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

    public void UpdateEmployee(int id, string fullName, string position, decimal salary, DateTime hireDate,
                           string address = "", string phone = "", string about = "")
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("ФИО не может быть пустым");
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


    public bool DeleteEmployee(int id) => _repository.Delete(id);

    // Немного LINQ на будущее (шаг 4)
    public List<Employee> SearchByName(string fragment) =>
        _repository.GetAll()
            .Where(e => e.FullName.Contains(fragment, StringComparison.OrdinalIgnoreCase))
            .ToList();

    public decimal AverageSalary() =>
        _repository.GetAll().Count == 0 ? 0 : _repository.GetAll().Average(e => e.Salary);
}
