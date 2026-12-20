# ARCHITECTURE.md — карта проекта EmployeeManager

> Схема-титул проекта. Живёт в репозитории и обновляется тем же коммитом,
> что и изменения архитектуры. Рисуется в формате Mermaid — GitHub и
> VS Code (с расширением Mermaid) показывают её картинкой.

Обновлено: 2026-12-20 · «Вариант Б закрыт»: валидация живёт в сервисе,
формы наивные; строки списка рисуются единым методом

```mermaid
flowchart TB

    subgraph UI["СЛОЙ 1 — ИНТЕРФЕЙС (WinForms)"]
        direction TB
        Form1["Form1<br/>главное окно: список, поиск,<br/>Добавить / Изменить / Удалить<br/>FormatEmployeeLine — единая отрисовка строки"]
        Card["EmployeeCardForm<br/>карточка-редактор (модальный диалог)"]
    end

    subgraph LOGIC["СЛОЙ 2 — ЛОГИКА (бизнес)"]
        Service["EmployeeService<br/>AddEmployee · UpdateEmployee · DeleteEmployee<br/>GetEmployee · GetAllEmployees · SearchByName<br/>AverageSalary<br/>Validate() — единые правила данных<br/>(бросает ArgumentException)"]
    end

    subgraph DATA["СЛОЙ 3 — ДАННЫЕ"]
        Repo["FileEmployeeRepository<br/>чтение / запись CSV"]
        CSV[("employees.csv")]
    end

    Model["Employee<br/>Id · FullName · Position · Salary ·<br/>HireDate · Address · Phone · About"]
    Ex["EmployeeNotFoundException"]

    Form1 -- "кнопка «Карточка»:<br/>GetEmployee(id) → new EmployeeCardForm(emp)" --> Card
    Card -- "ShowDialog() → DialogResult.OK,<br/>затем GetEmployee()" --> Form1
    Card -. "показывает Employee,<br/>не знает про сервис и файл" .- Model

    Form1 -- "CRUD, поиск, средняя зарплата" --> Service
    Form1 -- "ловит ArgumentException" --> Form1
    Service --> Repo
    Repo -- "text CSV" --> CSV
    Service -- "бросает при отсутствии Id" --> Ex
    Ex -. "ловит Form1 (btnEdit / btnCard)" .-> Form1

    classDef ui fill:#e3f2fd,stroke:#1565c0,stroke-width:2px;
    classDef logic fill:#fff3e0,stroke:#ef6c00,stroke-width:2px;
    classDef data fill:#e8f5e9,stroke:#2e7d32,stroke-width:2px;
    class Form1,Card ui;
    class Service logic;
    class Repo,CSV data;
```

## Правила чтения

- Сплошная стрелка — вызов метода («кто кем пользуется»).
- Пунктирная стрелка — пассивная связь: ловля исключения, передача данных.
- Три фоновые полосы — слои: интерфейс не знает про файл, сервис — посредник.
- Карточка общается с Form1 только через `DialogResult` — никакого доступа к сервису.
- Правила «правильного сотрудника» — только в сервисе: формы передают данные
  как есть, сервис валидирует и бросает `ArgumentException`.
- Form1: отображение списка — единый метод `FormatEmployeeLine`.

## Открытые долги (см. конспект)

1. **Ошибки в карточке:** при плохих данных карточка закрывается с OK, а
   «Заполните ФИО» показывает уже Form1. Хочется: карточка сама не закрывается
   и показывает ошибку (потребует доступа карточки к сервису или другой
   механики).
2. **«Изменить» без выделенной строки:** молча превращается в добавление
   нового сотрудника. Кандидат в решение: блокировать кнопку, пока ничего
   не выбрано.
