using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using EmployeeManager.Models;

namespace EmployeeManager.WinForms
{
    public partial class EmployeeCardForm : Form
    {
        // Пустой конструктор — нужен дизайнеру форм, не удалять
        public EmployeeCardForm()
        {
            InitializeComponent();
        }

        // Карточка рождается, уже зная, кого показывает
        public EmployeeCardForm(Employee emp)
        {
            InitializeComponent();

            txtFullName.Text = emp.FullName;
            txtPosition.Text = emp.Position;
            txtSalary.Text = emp.Salary.ToString("0.##");
            txtHireDate.Text = emp.HireDate.ToString("dd.MM.yyyy");
            txtAddress.Text = emp.Address;
            txtPhone.Text = emp.Phone;
            txtAbout.Text = emp.About;
        }

        // Та же проверка, что на Form1: ФИО, должность, зарплата
        private bool ValidateEmployeeInput(string fullName, string position, string salaryText, out decimal salary)
        {
            salary = 0;

            if (string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show("Заполните ФИО");
                return false;
            }

            if (string.IsNullOrWhiteSpace(position))
            {
                MessageBox.Show("Заполните должность");
                return false;
            }

            if (!decimal.TryParse(salaryText.Trim().Replace('.', ','), out salary))
            {
                MessageBox.Show("Зарплата должна быть числом, например 50000 или 50000,50");
                return false;
            }

            return true;
        }

        private void btnCardSave_Click(object sender, EventArgs e)
        {
            if (!ValidateEmployeeInput(txtFullName.Text, txtPosition.Text, txtSalary.Text, out decimal salary))
                return;

            DialogResult = DialogResult.OK; // сообщаем Form1: "всё в порядке" — и закрываемся
        }

        // Готовый сотрудник из того, что сейчас в полях карточки
        public Employee GetEmployee()
        {
            decimal.TryParse(txtSalary.Text.Trim().Replace('.', ','), out decimal salary);
            if (!DateTime.TryParse(txtHireDate.Text, out DateTime hireDate))
                hireDate = DateTime.Now; // страховка на случай испорченной даты

            return new Employee
            {
                FullName = txtFullName.Text,
                Position = txtPosition.Text,
                Salary = salary,
                HireDate = hireDate,
                Address = txtAddress.Text,
                Phone = txtPhone.Text,
                About = txtAbout.Text
            };
        }
    }
}

