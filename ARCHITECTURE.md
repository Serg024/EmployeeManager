# ARCHITECTURE.md — карта проекта EmployeeManager

> Схема-титул проекта. Живёт в репозитории и обновляется тем же коммитом,
> что и изменения архитектуры. Рисуется в формате Mermaid — GitHub и
> VS Code (с расширением Mermaid) показывают её картинкой.

Обновлено: 2026-12-20 · «Путь 2 закрыт»: карточка-редактор + рефакторинг валидации

```mermaid
flowchart TB

    subgraph UI["СЛОЙ 1 — ИНТЕРФЕЙС (WinForms)"]
        direction TB
        Form1["Form1<br/>главное окно: список, поиск,<br/>Добавить / Изменить / Удалить"]
        Card["EmployeeCardForm<br/>карточка-редактор (модальный диалог)"]
    end

    subgraph LOGIC["СЛОЙ 2 — ЛОГИКА (бизнес)"]
        Service["EmployeeService<br/>AddEmployee · UpdateEmployee · DeleteEmployee<br/>GetEmployee · GetAllEmployees · SearchByName<br/>AverageSalary"]
    end

    subgraph DATA["СЛОЙ 3 — ДАННЫЕ"]
        Repo["FileEmployeeRepository<br/>чтение / запись CSV"]
        CSV[("employees.csv")]
    end

    Model["Employee<br/>Id · FullName · Position · Salary ·<br/>HireDate · Address · Phone · About"]
    Ex["EmployeeNotFoundException"]
    Val["ValidateEmployeeInput<br/>(копия на Form1 и в карточке — долг)"]

    Form1 -- "кнопка «Карточка»:<br/>GetEmployee(id) → new EmployeeCardForm(emp)" --> Card
    Card -- "ShowDialog() → DialogResult.OK,<br/>затем GetEmployee()" --> Form1
    Card -. "показывает Employee,<br/>не знает про сервис и файл" .- Model

    Form1 -- "CRUD, поиск, средняя зарплата" --> Service
    Form1 -- "бросает ArgumentException" --> Form1
    Service --> Repo
    Repo -- "text CSV" --> CSV
    Service -- "бросает при отсутствии Id" --> Ex
    Ex -. "ловит Form1 (btnEdit / btnCard)" .-> Form1

    Form1 --- Val
    Card --- Val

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
- Form1: отображение списка — единый метод FormatEmployeeLine

## Открытые долги (см. конспект)

1. **Вариант Б:** перенести `ValidateEmployeeInput` в `EmployeeService` —
   тогда карта обновится: блок валидации переедет из UI в ЛОГИКУ.
2. **Общий метод отрисовки строки списка** (`FormatEmployeeLine(Employee)`)
   — Form1 и поиск рисуют строки двумя копиями кода.
