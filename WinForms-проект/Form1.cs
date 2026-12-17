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
    }
}

