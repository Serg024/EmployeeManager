using EmployeeManager.Models;
using EmployeeManager.Repositories;
using EmployeeManager.Services;
using System.Drawing.Printing;

namespace EmployeeManager.WinForms
{
    public partial class Form1 : Form
    {
        // Один сервис на всю жизнь формы: создаётся при открытии окна
        private readonly EmployeeService _service;

        public Form1()
        {
            InitializeComponent();

            // Тот же сервис и тот же репозиторий, что в консольной версии.
            // Полный путь — чтобы WinForms-версия видела тот же employees.csv
            // в корне проекта, а не искала файл рядом со своим exe
            _service = new EmployeeService(
                new FileEmployeeRepository(@"C:\Projects\EmployeeManager\employees.csv"));

            btnDelete.Click += btnDelete_Click;
            btnEdit.Click += btnEdit_Click;   // вот она, новая прописка для кнопки "Изменить"
            listBox1.SelectedIndexChanged += listBox1_SelectedIndexChanged;   // переехала сюда
            btnApplyFilter.Click += btnApplyFilter_Click;   // фильтр по должности
            btnResetFilter.Click += btnResetFilter_Click;   // сброс фильтра

            UpdateEditButtonState(); // при старте список пуст — кнопка неактивна

            FillPositionFilter(); // ► НОВОЕ: наполняем ComboBox должностями при старте
        }

        // ► НОВОЕ: наполняет ComboBox должностями от сервиса (форма не знает их сама)
        private void FillPositionFilter()
        {
            cmbFilterPosition.Items.Clear();
            cmbFilterPosition.Items.Add("(все)");   // первый пункт = фильтр снят
            foreach (var position in _service.GetPositions())
                cmbFilterPosition.Items.Add(position);
            cmbFilterPosition.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var employees = _service.GetAllEmployees();
            listBox1.Items.Clear();

            // Шапка
            lblCount.Text = $"Всего сотрудников — {employees.Count}:";

            // Перечисление
            foreach (var emp in employees)
            {
                listBox1.Items.Add(FormatEmployeeLine(emp));
            }

            // Подвал
            listBox1.Items.Add($"——— Средняя зарплата: {_service.AverageSalary():0.00} ₽ ———");

            UpdateEditButtonState();//при старте список пуст — кнопка неактивна
        }
        // Собирает строку списка из сотрудника — единый формат для всех мест отрисовки
        private string FormatEmployeeLine(Employee emp)
        {
            string phone = string.IsNullOrWhiteSpace(emp.Phone) ? "" : $", тел. {emp.Phone}";
            string address = string.IsNullOrWhiteSpace(emp.Address) ? "" : $", {emp.Address}";
            return $"#{emp.Id} — {emp.FullName} — {emp.Position}, {emp.Salary:0.00} ₽, принят(а) {emp.HireDate:dd.MM.yyyy}{phone}{address}";
        }
        // Кнопка «Изменить» активна только когда есть что выбирать
        private void UpdateEditButtonState()
        {
            btnEdit.Enabled = listBox1.Items.Count > 0;
        }
        // Достаёт Id сотрудника из выделенной строки ("#3 — Иванов...").
        // Возвращает false, если ничего не выделено или строка не про сотрудника
        private bool TryGetSelectedEmployeeId(out int id)
        {
            id = 0;

            if (listBox1.SelectedIndex < 0)
            {
                MessageBox.Show("Выберите сотрудника в списке");
                return false;
            }

            string firstToken = (listBox1.SelectedItem.ToString() ?? "").Split(' ')[0];

            if (!firstToken.StartsWith("#") ||
                !int.TryParse(firstToken.Substring(1), out id))
            {
                MessageBox.Show("Выберите строку с сотрудником, а не заголовок или итоговую строку");
                return false;
            }

            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtSalary.Text.Trim().Replace('.', ','), out decimal salary))
            {
                MessageBox.Show("Зарплата должна быть числом, например 50000 или 50000,50");
                return;
            }

            try
            {
                if (_editingId > 0)
                {
                    var emp = _service.GetEmployee(_editingId);
                    _service.UpdateEmployee(emp.Id, txtFullName.Text, txtPosition.Text, salary,
                        emp.HireDate, txtAddress.Text, txtPhone.Text, txtAbout.Text);
                    MessageBox.Show("Изменения сохранены!");
                }
                else
                {
                    _service.AddEmployee(txtFullName.Text, txtPosition.Text, salary, DateTime.Now,
                        txtAddress.Text, txtPhone.Text, txtAbout.Text);
                    MessageBox.Show("Сотрудник добавлен!");
                }

                // Сброс — ОБЩИЙ для обоих режимов: он должен выполниться всегда после успешной операции
                _editingId = 0;
                btnAdd.Text = "Добавить";
                txtFullName.Clear();
                txtPosition.Clear();
                txtSalary.Clear();
                txtAddress.Clear();
                txtPhone.Clear();
                txtAbout.Clear();
                button1_Click(sender, e); // обновляем список
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Выделение и разбор строки — теперь общий метод (см. TryGetSelectedEmployeeId)
            if (!TryGetSelectedEmployeeId(out int id))
                return;
            // 4. Подтверждение: вопрос с кнопками Да и Нет
            var answer = MessageBox.Show(
                "Подтвердите удаление сотрудника",
                "Удаление",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
                return; // пользователь передумал — просто выходим, ничего не удаляем

            // 5. Удаляем по Id — тому самому, который не зависит от позиции на экране
            if (_service.DeleteEmployee(id))
            {
                button1_Click(sender, e); // перечитываем список заново
            }
            else
            {
                MessageBox.Show($"Сотрудник с Id {id} не найден");
            }
        }
        // 0 = добавляем нового; число больше 0 = редактируем сотрудника с таким Id
        private int _editingId = 0;

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedEmployeeId(out int id))
                return;

            try
            {
                var emp = _service.GetEmployee(id);
                txtFullName.Text = emp.FullName;
                txtPosition.Text = emp.Position;
                txtSalary.Text = emp.Salary.ToString("0.##");
                txtAddress.Text = emp.Address;      // если поле адреса уже есть
                txtPhone.Text = emp.Phone;
                txtAbout.Text = emp.About;
                _editingId = emp.Id;          // запоминаем: теперь мы редактируем
                btnAdd.Text = "Сохранить";    // и честно говорим об этом пользователю
            }
            catch (EmployeeNotFoundException)
            {
                MessageBox.Show("Сотрудник не найден");
            }
        }
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Пользователь щёлкнул по другой строке — предыдущее редактирование отменяем
            if (_editingId == 0) return; // мы и так в режиме добавления, сбрасывать нечего

            _editingId = 0;
            btnAdd.Text = "Добавить";
            txtFullName.Clear();
            txtPosition.Clear();
            txtSalary.Clear();
            txtAddress.Clear();
            txtPhone.Clear();
            txtAbout.Clear();

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string query = txtSearch.Text.Trim();

            if (query.Length == 0)
            {
                MessageBox.Show("Введите хотя бы часть имени для поиска");
                return;
            }

            var found = _service.SearchByName(query);

            listBox1.Items.Clear();

            if (found.Count == 0)
            {
                lblCount.Text = $"По запросу «{query}» ничего не найдено:";
                UpdateEditButtonState();   // ← вот она, новая строка
                return; // список пуст — рисовать больше нечего
            }

            lblCount.Text = $"Найдено сотрудников — {found.Count}:";

            foreach (var emp in found) //телефон и адрес в поиске теперь не могут разъехаться с основным списком в принципе, потому что рисуются одним кодом.
            {
                listBox1.Items.Add(FormatEmployeeLine(emp));
            }
            UpdateEditButtonState();   // ← вот она, вторая строка

            // Подвал в поиске не рисуем — средняя зарплата считается по ВСЕМ сотрудникам, а не по найденным
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            button1_Click(sender, e); // знакомый трюк: вызов «Показать» как обычного метода
        }

        private void btnCard_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedEmployeeId(out int id))
                return;

            try
            {
                var emp = _service.GetEmployee(id);
                var card = new EmployeeCardForm(emp);

                if (card.ShowDialog() == DialogResult.OK) // карточка ответила "сохранить"
                {
                    var updated = card.GetEmployee();
                    _service.UpdateEmployee(emp.Id, updated.FullName, updated.Position, updated.Salary,
                        updated.HireDate, updated.Address, updated.Phone, updated.About);
                    button1_Click(sender, e); // перечитываем список
                }
                // DialogResult.Cancel — просто вышли, ничего не меняли
            }
            catch (EmployeeNotFoundException)
            {
                MessageBox.Show("Сотрудник не найден");
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void buttonExport_Click(object sender, EventArgs e)
        {
            // 1. Спрашиваем у пользователя, куда сохранить
            using var dialog = new SaveFileDialog();
            dialog.Filter = "Файлы Excel (*.xlsx)|*.xlsx";
            dialog.FileName = $"Сотрудники_{DateTime.Now:yyyy-MM-dd}.xlsx";
            dialog.Title = "Куда сохранить список сотрудников";

            if (dialog.ShowDialog() != DialogResult.OK)
                return; // пользователь передумал — тихо выходим, ничего не делаем

            // 2. Передаём работу экспортеру — форма не знает, как устроен Excel
            try
            {
                ExcelExporter.Export(_service.GetAllEmployees(), dialog.FileName);
                MessageBox.Show(
                    $"Список сохранён в файл:\n{dialog.FileName}",
                    "Экспорт завершён",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не удалось сохранить файл:\n{ex.Message}",
                    "Ошибка экспорта",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonPrint_Click(object sender, EventArgs e)
        {
            // Готовим строки заранее — за один раз, без обращения к сервису во время печати
            var lines = EmployeeTextPrinter.GetPrintLines(_service.GetAllEmployees());

            var doc = new PrintDocument();

            // Поля страницы: 15 мм сверху/снизу и 10 мм слева/справа (в сотых долях дюйма)
            doc.DefaultPageSettings.Margins = new Margins(40, 40, 60, 60);

            // Windows вызывает этот метод для КАЖДОЙ страницы — наш код только рисует
            doc.PrintPage += (s, args) =>
            {
                var font = new Font("Times New Roman", 12);
                float y = args.MarginBounds.Top;

                foreach (var line in lines)
                {
                    args.Graphics.DrawString(line, font, Brushes.Black,
                        args.MarginBounds.Left, y);
                    y += font.GetHeight(args.Graphics);
                }
            };

            // Сначала предпросмотр — печатать вслепую плохая привычка
            using var preview = new PrintPreviewDialog();
            preview.Document = doc;
            preview.ShowDialog();
        }

        // ► НОВОЕ: применение фильтра по должности
        // Разбирает поле зарплаты: пустое — граница не задана, число — граница.
        // Возвращает false, если в поле написана ерунда вместо числа
        private bool TryParseOptionalSalary(string text, out decimal? value)
        {
            value = null;
            text = text.Trim().Replace('.', ',');   // и точку, и запятую принимаем — как в «Добавить»

            if (text.Length == 0)
                return true; // поле пустое — это не ошибка, просто границы нет

            if (decimal.TryParse(text, out decimal parsed))
            {
                value = parsed;
                return true;
            }

            return false; // не число и не пусто — пусть пользователь исправит
        }

        private void btnApplyFilter_Click(object sender, EventArgs e)
        {
            // 1. Должность: «(все)» или пусто — фильтр снят
            string position = cmbFilterPosition.SelectedIndex <= 0
                ? ""
                : cmbFilterPosition.SelectedItem.ToString();

            // 2. Границы зарплаты: пусто — границы нет
            if (!TryParseOptionalSalary(txtSalaryMin.Text, out decimal? minSalary))
            {
                MessageBox.Show("«Зарплата от» должна быть числом или пустым полем");
                return;
            }
            if (!TryParseOptionalSalary(txtSalaryMax.Text, out decimal? maxSalary))
            {
                MessageBox.Show("«Зарплата до» должна быть числом или пустым полем");
                return;
            }

            // 3. Оба заполнены, но перепутаны местами — сразу говорим
            if (minSalary.HasValue && maxSalary.HasValue && minSalary > maxSalary)
            {
                MessageBox.Show("«Зарплата от» не может быть больше «до»");
                return;
            }

            // 4. Вся фильтрация — одним вызовом сервиса
            var filtered = _service.Filter(position, minSalary, maxSalary);

            listBox1.Items.Clear();

            if (filtered.Count == 0)
            {
                lblCount.Text = "По фильтру ничего не найдено:";
            }
            else
            {
                lblCount.Text = $"Показано сотрудников — {filtered.Count}:";
                foreach (var emp in filtered)
                    listBox1.Items.Add(FormatEmployeeLine(emp));
            }

            UpdateEditButtonState();
        }


        // ► НОВОЕ: сброс фильтра — знакомый трюк, «Показать» как обычный метод
        private void btnResetFilter_Click(object sender, EventArgs e)
        {
            button1_Click(sender, e);
        }

        private void btnSort_Click(object sender, EventArgs e)
        {
            // 1. Вариант сортировки
            string? sortBy = cmbSort.SelectedItem?.ToString() switch
            {
                "По фамилии" => "name",
                "По зарплате (по возрастанию)" => "salaryAsc",
                "По зарплате (по убыванию)" => "salaryDesc",
                _ => null
            };

            if (sortBy == null)
            {
                MessageBox.Show("Выберите вариант сортировки.",
                    "Сортировка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 2. Критерии фильтра — с экрана, те же, что у «Применить фильтр»
            string position = cmbFilterPosition.SelectedIndex <= 0
                ? ""
                : cmbFilterPosition.SelectedItem.ToString();

            if (!TryParseOptionalSalary(txtSalaryMin.Text, out decimal? minSalary))
            {
                MessageBox.Show("«Зарплата от» должна быть числом или пустым полем");
                return;
            }
            if (!TryParseOptionalSalary(txtSalaryMax.Text, out decimal? maxSalary))
            {
                MessageBox.Show("«Зарплата до» должна быть числом или пустым полем");
                return;
            }

            // 3. Один запрос: фильтр + сортировка
            var result = _service.Filter(position, minSalary, maxSalary, sortBy);

            // 4. Отрисовка — тот же рецепт
            lblCount.Text = $"Сортировка «{cmbSort.SelectedItem}» — сотрудников {result.Count}:";
            listBox1.Items.Clear();

            foreach (var emp in result)
                listBox1.Items.Add(FormatEmployeeLine(emp));

            UpdateEditButtonState();
        }


    }

}




