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

### Шпаргалка по методам

EmployeeService.cs (сервис — правила и посредник):
- конструктор — принимает репозиторий, не знает, что за хранилище
- Validate() — единая проверка: ФИО, должность, зарплата ≥ 0 (приватный)
- GetAllEmployees() — возвращает полный список всех сотрудников
- GetEmployee(id) — возвращает одного по Id; нет такого — EmployeeNotFoundException
- AddEmployee(...) — проверяет данные и добавляет нового через репозиторий
- UpdateEmployee(...) — проверяет данные и изменяет существующего
- DeleteEmployee(id) — удаляет; возвращает true/false, удалось ли
- SearchByName(фрагмент) — ищет по ФИО, без учёта регистра
- AverageSalary() — средняя зарплата; для пустого списка — 0

FileEmployeeRepository.cs (данные — хранение в CSV):
- конструктор(путь) — запоминает путь и сразу загружает файл
- GetAll() — возвращает копию списка всех сотрудников
- GetById(id) — находит одного по Id; нет — возвращает null
- Add(emp) — назначает следующий Id, добавляет, сразу сохраняет файл
- Update(emp) — находит по Id и обновляет поля, сохраняет файл
- Delete(id) — удаляет; возвращает true/false, удалось ли
- Load() (приватный) — читает CSV при старте; пустые и битые строки пропускает
- Save() (приватный) — перезаписывает CSV целиком текущим списком

Form1.cs (интерфейс — экран, кнопки, отрисовка):
- конструктор — создаёт сервис с репозиторием (общий employees.csv), вешает обработчики
- button1_Click — «Показать»: перерисовывает список целиком (шапка, строки, подвал со средней)
- FormatEmployeeLine(emp) — сотрудник → строка списка; единый формат для списка и поиска
- UpdateEditButtonState() — кнопка «Изменить» активна, только если список не пуст
- TryGetSelectedEmployeeId(out id) — какой сотрудник выделен; false и сообщение, если выделено не то (общая для удаления/правки/карточки)
- btnAdd_Click — добавление или сохранение правки (режим задаёт _editingId); разбор зарплаты, сброс полей, перерисовка
- btnDelete_Click — разбор выделения → подтверждение Да/Нет → удаление по Id
- btnEdit_Click — заполняет поля данными сотрудника, включает режим «Сохранить» (_editingId = Id)
- listBox1_SelectedIndexChanged — смена выделения отменяет начатую правку
- btnSearch_Click — поиск по фрагменту имени; подвал со средней в поиске не рисуется
- btnClearSearch_Click — очистка поиска и полный список
- btnCard_Click — открывает карточку модально; OK → сохранить изменения

EmployeeCardForm.cs (карточка — окно-редактор):
- конструктор() — пустой, нужен дизайнеру форм (не удалять)
- конструктор(emp) — заполняет поля данными сотрудника при открытии
- btnCardSave_Click — проверяет зарплату; OK → закрывается, данные не сохраняет сама
- GetEmployee() — собирает Employee из полей карточки; битая дата → DateTime.Now

Employee.cs (модель — только данные, без логики):
- Id — номер, назначает репозиторий; FullName — ФИО (обязательное); Position — должность (обязательное)
- Salary — зарплата в decimal (без погрешности double); HireDate — дата приёма
- Address, Phone, About — необязательные поля; About — до 200 символов

### Экспорт в Excel и печать

Новая функция живёт по той же слоёной логике:

WinForms (Form1)          EmployeeManager (Services)
┌──────────────────┐      ┌──────────────────────────┐
│ buttonExport_Click │ ───► │ ExcelExporter.Export()   │ ───► файл .xlsx
│ buttonPrint_Click  │ ───► │ EmployeeTextPrinter      │ ───► строки → рисует PrintDocument
│                    │      │ .GetPrintLines()         │
└──────────────────┘      └──────────────────────────┘

Ключевой принцип: форма НЕ знает про ClosedXML и про то, как устроен Excel —
она только спрашивает у пользователя путь (SaveFileDialog) и зовёт Export.
То же с печатью: форма получает готовые строки и лишь рисует их через
PrintDocument + PrintPreviewDialog. При смене способа выгрузки (PDF, Word)
форма не меняется — меняется один класс в Services.

Печать: текст рисуется от границ args.MarginBounds (учитывает поля страницы,
настраиваются через doc.DefaultPageSettings.Margins — в сотых долях дюйма,
1 мм ≈ 4 единицы). Для многостраничных списков разбивка на страницы пока
не реализована — задача на будущее.

Тесты: экспорт покрыт тестом Export_CreatesFileWithEmployees (файл создаётся
и удаляется за собой через try/finally), печать — GetPrintLines_ContainsEmployeeData
(проверяет наличие ФИО и должности в строках, без привязки к оформлению).
Всего 12 тестов, все зелёные.

### Фильтрация по должности

WinForms (Form1)              EmployeeManager (Services)
┌──────────────────────┐      ┌──────────────────────┐
│ cmbFilterPosition    │ ◄─── │ GetPositions()       │ — список должностей
│ btnApplyFilter_Click │ ───► │ FilterByPosition()   │ — отфильтрованный список
│ btnResetFilter       │ ───► │ (весь список)        │
└──────────────────────┘      └──────────────────────┘

Форма не знает, какие должности существуют, — спрашивает у сервиса.
При смене способа фильтрации (добавим зарплату) форма почти не меняется.


