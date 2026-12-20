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
        public EmployeeCardForm()
        {
            InitializeComponent();
        }
        // Новый: карточка рождается сразу зная, кого показывает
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

        private void btnCardSave_Click(object sender, EventArgs e)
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

            DialogResult = DialogResult.OK; // сообщает Form1: "всё в порядке, данные готовы" — и закрывает карточку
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
