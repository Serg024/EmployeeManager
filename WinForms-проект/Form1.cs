using EmployeeManager.Repositories;
using EmployeeManager.Services;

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
                listBox1.Items.Add(
                    $"#{emp.Id} — {emp.FullName} — {emp.Position}, {emp.Salary:0.00} ₽, принят(а) {emp.HireDate:dd.MM.yyyy}");

            }
            // Подвал
            listBox1.Items.Add($"——— Средняя зарплата: {_service.AverageSalary():0.00} ₽ ———");
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtSalary_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Заполните ФИО");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPosition.Text))
            {
                MessageBox.Show("Заполните должность");
                return;
            }

            if (!decimal.TryParse(txtSalary.Text.Trim().Replace('.', ','), out decimal salary))
            {
                MessageBox.Show("Зарплата должна быть числом, например 50000 или 50000,50");
                return;
            }

            try
            {
                _service.AddEmployee(txtFullName.Text, txtPosition.Text, salary, DateTime.Now);
                MessageBox.Show("Сотрудник добавлен!");
                txtFullName.Clear();
                txtPosition.Clear();
                txtSalary.Clear();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            // 1. Защита: ничего не выделено
            if (listBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите сотрудника в списке");
                return;
            }

            // 2. Берём текст выделенной строки и отрезаем первый фрагмент до пробела
            string line = listBox1.SelectedItem.ToString() ?? "";
            string firstToken = line.Split(' ')[0]; // для "#3 — Иванов..." это будет "#3"

            // 3. Проверяем, что фрагмент — решётка + число
            if (!firstToken.StartsWith("#") ||
                !int.TryParse(firstToken.Substring(1), out int id))
            {
                MessageBox.Show("Выберите строку с сотрудником, а не заголовок или итоговую строку");
                return;
            }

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

    }


}



