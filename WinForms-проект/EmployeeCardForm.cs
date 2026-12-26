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
        // Зарплата, разобранная при успешном сохранении карточки
        private decimal _salary;


        private void btnCardSave_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtSalary.Text.Trim().Replace('.', ','), out decimal salary))
            {
                MessageBox.Show("Зарплата должна быть числом, например 50000 или 50000,50");
                return;
            }
            _salary = salary; // ← НОВАЯ СТРОЧКА: запоминаем разобранное число

            DialogResult = DialogResult.OK; // сообщаем Form1: "всё в порядке" — и закрываемся
        }

        // Готовый сотрудник из того, что сейчас в полях карточки
        public Employee GetEmployee()
        {
            if (!DateTime.TryParse(txtHireDate.Text, out DateTime hireDate))
                hireDate = DateTime.Now; // страховка на случай испорченной даты

            return new Employee
            {
                FullName = txtFullName.Text,
                Position = txtPosition.Text,
                Salary = _salary,        // ← читаем запомненное, а не разбираем заново
                HireDate = hireDate,
                Address = txtAddress.Text,
                Phone = txtPhone.Text,
                About = txtAbout.Text
            };
        }
    }
}

