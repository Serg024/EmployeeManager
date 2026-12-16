using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManager.Services;

public class EmployeeNotFoundException : Exception
{
    public EmployeeNotFoundException(int id)
        : base($"Сотрудник с Id {id} не найден")
    {
    }
}

