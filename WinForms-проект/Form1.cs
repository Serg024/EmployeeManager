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
            listBox1.Items.Add($"Всего сотрудников - {employees.Count}:");

            // Перечисление
            foreach (var emp in employees)
            {
                listBox1.Items.Add(
                    $"{emp.FullName} — {emp.Position}, {emp.Salary:0.00} ₽, принят(а) {emp.HireDate:dd.MM.yyyy}");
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
    }
}

