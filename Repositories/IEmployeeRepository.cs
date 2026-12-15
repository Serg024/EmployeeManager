using System;
using System.Collections.Generic;
using System.Text;
using EmployeeManager.Models;
using System.Globalization;

namespace EmployeeManager.Repositories;

public interface IEmployeeRepository
{
    List<Employee> GetAll();
    Employee? GetById(int id);
    void Add(Employee employee);
    void Update(Employee employee);
    bool Delete(int id);
}


