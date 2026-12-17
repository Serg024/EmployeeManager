using System;

namespace EmployeeManager.Models;

/// <summary>
/// Сотрудник — основная модель данных программы.
/// Хранит только данные (свойства), без логики: все правила валидации
/// и работы с хранением живут в сервисе и репозитории.
/// </summary>
public class Employee
{
    /// <summary>
    /// Уникальный номер сотрудника. Назначается репозиторием при добавлении,
    /// вручную не задаётся — поэтому не требует проверки.
    /// </summary>
    public int Id { get; set; }

    /// <summary>ФИО сотрудника. Обязательное поле, проверяется в сервисе.</summary>
    public string FullName { get; set; } = "";

    /// <summary>Должность. Обязательное поле, проверяется в сервисе.</summary>
    public string Position { get; set; } = "";

    /// <summary>Зарплата в рублях. decimal — чтобы не накапливать погрешность как у double.</summary>
    public decimal Salary { get; set; }

    /// <summary>Дата приёма на работу. Не может быть в будущем (проверка в консольном вводе).</summary>
    public DateTime HireDate { get; set; }

    /// <summary>Адрес проживания. Необязательное поле — пустая строка означает «не указан».</summary>
    public string Address { get; set; } = "";

    /// <summary>Телефон. Необязательное поле, цифры и знак + (проверка в консольном вводе).</summary>
    public string Phone { get; set; } = "";

    /// <summary>Краткая характеристика, до 200 символов. Пустая строка — «не указано».</summary>
    public string About { get; set; } = "";
}


