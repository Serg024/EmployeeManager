namespace EmployeeManager.WinForms
{
    partial class EmployeeCardForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            txtFullName = new TextBox();
            txtPosition = new TextBox();
            txtPhone = new TextBox();
            txtSalary = new TextBox();
            txtHireDate = new TextBox();
            txtAddress = new TextBox();
            txtAbout = new TextBox();
            label8 = new Label();
            btnCardSave = new Button();
            btnCardCancel = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(70, 21);
            label1.Name = "label1";
            label1.Size = new Size(45, 20);
            label1.TabIndex = 0;
            label1.Text = "ФИО:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 58);
            label2.Name = "label2";
            label2.Size = new Size(89, 20);
            label2.TabIndex = 1;
            label2.Text = "Должность:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(43, 120);
            label3.Name = "label3";
            label3.Size = new Size(76, 20);
            label3.TabIndex = 2;
            label3.Text = "Зарплата:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(45, 87);
            label4.Name = "label4";
            label4.Size = new Size(72, 20);
            label4.TabIndex = 3;
            label4.Text = "Телефон:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(17, 153);
            label5.Name = "label5";
            label5.Size = new Size(102, 20);
            label5.TabIndex = 4;
            label5.Text = "Дата приема:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(61, 186);
            label6.Name = "label6";
            label6.Size = new Size(54, 20);
            label6.TabIndex = 5;
            label6.Text = "Адрес:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(-1, 219);
            label7.Name = "label7";
            label7.Size = new Size(64, 20);
            label7.TabIndex = 6;
            label7.Text = "Краткая";
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(125, 18);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(541, 27);
            txtFullName.TabIndex = 7;
            // 
            // txtPosition
            // 
            txtPosition.Location = new Point(125, 51);
            txtPosition.Name = "txtPosition";
            txtPosition.Size = new Size(366, 27);
            txtPosition.TabIndex = 8;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(125, 84);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(238, 27);
            txtPhone.TabIndex = 9;
            // 
            // txtSalary
            // 
            txtSalary.Location = new Point(125, 117);
            txtSalary.Name = "txtSalary";
            txtSalary.Size = new Size(150, 27);
            txtSalary.TabIndex = 10;
            // 
            // txtHireDate
            // 
            txtHireDate.Location = new Point(125, 150);
            txtHireDate.Name = "txtHireDate";
            txtHireDate.Size = new Size(142, 27);
            txtHireDate.TabIndex = 11;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(125, 183);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(663, 27);
            txtAddress.TabIndex = 12;
            // 
            // txtAbout
            // 
            txtAbout.Location = new Point(125, 216);
            txtAbout.Multiline = true;
            txtAbout.Name = "txtAbout";
            txtAbout.Size = new Size(663, 158);
            txtAbout.TabIndex = 13;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(-5, 239);
            label8.Name = "label8";
            label8.Size = new Size(120, 20);
            label8.TabIndex = 14;
            label8.Text = "характеристика:";
            // 
            // btnCardSave
            // 
            btnCardSave.Location = new Point(240, 404);
            btnCardSave.Name = "btnCardSave";
            btnCardSave.Size = new Size(94, 29);
            btnCardSave.TabIndex = 15;
            btnCardSave.Text = "Сохранить";
            btnCardSave.UseVisualStyleBackColor = true;
            btnCardSave.Click += btnCardSave_Click;
            // 
            // btnCardCancel
            // 
            btnCardCancel.DialogResult = DialogResult.Cancel;
            btnCardCancel.Location = new Point(488, 404);
            btnCardCancel.Name = "btnCardCancel";
            btnCardCancel.Size = new Size(94, 29);
            btnCardCancel.TabIndex = 16;
            btnCardCancel.Text = "Отмена";
            btnCardCancel.UseVisualStyleBackColor = true;
            // 
            // EmployeeCardForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCardCancel);
            Controls.Add(btnCardSave);
            Controls.Add(label8);
            Controls.Add(txtAbout);
            Controls.Add(txtAddress);
            Controls.Add(txtHireDate);
            Controls.Add(txtSalary);
            Controls.Add(txtPhone);
            Controls.Add(txtPosition);
            Controls.Add(txtFullName);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "EmployeeCardForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Карточка сотрудника";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox txtFullName;
        private TextBox txtPosition;
        private TextBox txtPhone;
        private TextBox txtSalary;
        private TextBox txtHireDate;
        private TextBox txtAddress;
        private TextBox txtAbout;
        private Label label8;
        private Button btnCardSave;
        private Button btnCardCancel;
    }
}