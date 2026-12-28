namespace EmployeeManager.WinForms
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            listBox1 = new ListBox();
            button1 = new Button();
            txtPosition = new TextBox();
            txtSalary = new TextBox();
            txtFullName = new TextBox();
            btnAdd = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            lblInstruction = new Label();
            lblCount = new Label();
            btnDelete = new Button();
            btnEdit = new Button();
            txtPhone = new TextBox();
            txtAbout = new TextBox();
            txtAddress = new TextBox();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            label8 = new Label();
            btnClearSearch = new Button();
            btnCard = new Button();
            buttonExport = new Button();
            buttonPrint = new Button();
            cmbFilterPosition = new ComboBox();
            btnApplyFilter = new Button();
            label9 = new Label();
            btnResetFilter = new Button();
            txtSalaryMin = new TextBox();
            txtSalaryMax = new TextBox();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            cmbSort = new ComboBox();
            btnSort = new Button();
            label13 = new Label();
            SuspendLayout();
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(12, 38);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(1246, 244);
            listBox1.TabIndex = 0;
            // 
            // button1
            // 
            button1.Location = new Point(554, 315);
            button1.Name = "button1";
            button1.Size = new Size(233, 29);
            button1.TabIndex = 1;
            button1.Text = "Показать список сотрудников";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // txtPosition
            // 
            txtPosition.Location = new Point(131, 350);
            txtPosition.Name = "txtPosition";
            txtPosition.Size = new Size(387, 27);
            txtPosition.TabIndex = 2;
            // 
            // txtSalary
            // 
            txtSalary.Location = new Point(131, 383);
            txtSalary.Name = "txtSalary";
            txtSalary.Size = new Size(387, 27);
            txtSalary.TabIndex = 3;
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(131, 317);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(387, 27);
            txtFullName.TabIndex = 4;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(198, 532);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(168, 29);
            btnAdd.TabIndex = 5;
            btnAdd.Text = "Добавить сотрудника";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(77, 321);
            label1.Name = "label1";
            label1.Size = new Size(45, 20);
            label1.TabIndex = 6;
            label1.Text = "ФИО:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(31, 354);
            label2.Name = "label2";
            label2.Size = new Size(89, 20);
            label2.TabIndex = 7;
            label2.Text = "Должность:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(43, 386);
            label3.Name = "label3";
            label3.Size = new Size(76, 20);
            label3.TabIndex = 8;
            label3.Text = "Зарплата:";
            // 
            // lblInstruction
            // 
            lblInstruction.AutoSize = true;
            lblInstruction.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblInstruction.Location = new Point(137, 290);
            lblInstruction.Name = "lblInstruction";
            lblInstruction.Size = new Size(294, 20);
            lblInstruction.TabIndex = 9;
            lblInstruction.Text = "Заполните поля для ввода сотрудника:";
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblCount.Location = new Point(16, 10);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(0, 20);
            lblCount.TabIndex = 10;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(554, 388);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(209, 29);
            btnDelete.TabIndex = 11;
            btnDelete.Text = "Удалить сотрудника";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(554, 353);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(230, 29);
            btnEdit.TabIndex = 12;
            btnEdit.Text = "Изменить данные";
            btnEdit.UseVisualStyleBackColor = true;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(131, 416);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(254, 27);
            txtPhone.TabIndex = 13;
            // 
            // txtAbout
            // 
            txtAbout.Location = new Point(131, 482);
            txtAbout.Name = "txtAbout";
            txtAbout.Size = new Size(385, 27);
            txtAbout.TabIndex = 14;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(131, 449);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(493, 27);
            txtAddress.TabIndex = 15;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(46, 420);
            label4.Name = "label4";
            label4.Size = new Size(72, 20);
            label4.TabIndex = 16;
            label4.Text = "Телефон:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(63, 447);
            label5.Name = "label5";
            label5.Size = new Size(54, 20);
            label5.TabIndex = 17;
            label5.Text = "Адрес:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(32, 472);
            label6.Name = "label6";
            label6.Size = new Size(68, 20);
            label6.TabIndex = 18;
            label6.Text = "Краткая ";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(6, 491);
            label7.Name = "label7";
            label7.Size = new Size(120, 20);
            label7.TabIndex = 19;
            label7.Text = "характеристика:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(844, 316);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(197, 27);
            txtSearch.TabIndex = 20;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(870, 354);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(153, 29);
            btnSearch.TabIndex = 21;
            btnSearch.Text = "Поиск сотрудника";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label8.Location = new Point(871, 290);
            label8.Name = "label8";
            label8.Size = new Size(147, 20);
            label8.TabIndex = 22;
            label8.Text = "Найти сотрудника :";
            // 
            // btnClearSearch
            // 
            btnClearSearch.Location = new Point(844, 395);
            btnClearSearch.Name = "btnClearSearch";
            btnClearSearch.Size = new Size(197, 29);
            btnClearSearch.TabIndex = 23;
            btnClearSearch.Text = "Возврат к общему списку";
            btnClearSearch.UseVisualStyleBackColor = true;
            btnClearSearch.Click += btnClearSearch_Click;
            // 
            // btnCard
            // 
            btnCard.Location = new Point(844, 438);
            btnCard.Name = "btnCard";
            btnCard.Size = new Size(197, 29);
            btnCard.TabIndex = 24;
            btnCard.Text = "Карточка сотрудника";
            btnCard.UseVisualStyleBackColor = true;
            btnCard.Click += btnCard_Click;
            // 
            // buttonExport
            // 
            buttonExport.Location = new Point(854, 481);
            buttonExport.Name = "buttonExport";
            buttonExport.Size = new Size(176, 29);
            buttonExport.TabIndex = 25;
            buttonExport.Text = "Экспорт списка в Excel";
            buttonExport.UseVisualStyleBackColor = true;
            buttonExport.Click += buttonExport_Click;
            // 
            // buttonPrint
            // 
            buttonPrint.Location = new Point(852, 529);
            buttonPrint.Name = "buttonPrint";
            buttonPrint.Size = new Size(179, 29);
            buttonPrint.TabIndex = 26;
            buttonPrint.Text = "Печать списка";
            buttonPrint.UseVisualStyleBackColor = true;
            buttonPrint.Click += buttonPrint_Click;
            // 
            // cmbFilterPosition
            // 
            cmbFilterPosition.FormattingEnabled = true;
            cmbFilterPosition.Location = new Point(1071, 315);
            cmbFilterPosition.Name = "cmbFilterPosition";
            cmbFilterPosition.Size = new Size(191, 28);
            cmbFilterPosition.TabIndex = 27;
            // 
            // btnApplyFilter
            // 
            btnApplyFilter.Location = new Point(1103, 449);
            btnApplyFilter.Name = "btnApplyFilter";
            btnApplyFilter.Size = new Size(159, 29);
            btnApplyFilter.TabIndex = 28;
            btnApplyFilter.Text = "Применить фильтр";
            btnApplyFilter.UseVisualStyleBackColor = true;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label9.Location = new Point(1088, 290);
            label9.Name = "label9";
            label9.Size = new Size(179, 20);
            label9.TabIndex = 29;
            label9.Text = "Фильтр по должности :";
            // 
            // btnResetFilter
            // 
            btnResetFilter.Location = new Point(1101, 487);
            btnResetFilter.Name = "btnResetFilter";
            btnResetFilter.Size = new Size(157, 29);
            btnResetFilter.TabIndex = 30;
            btnResetFilter.Text = "Сбросить фильтр";
            btnResetFilter.UseVisualStyleBackColor = true;
            // 
            // txtSalaryMin
            // 
            txtSalaryMin.Location = new Point(1110, 377);
            txtSalaryMin.Name = "txtSalaryMin";
            txtSalaryMin.Size = new Size(150, 27);
            txtSalaryMin.TabIndex = 31;
            // 
            // txtSalaryMax
            // 
            txtSalaryMax.Location = new Point(1110, 413);
            txtSalaryMax.Name = "txtSalaryMax";
            txtSalaryMax.Size = new Size(150, 27);
            txtSalaryMax.TabIndex = 32;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label10.Location = new Point(1090, 350);
            label10.Name = "label10";
            label10.Size = new Size(163, 20);
            label10.TabIndex = 33;
            label10.Text = "Фильтр по зарплате :";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label11.Location = new Point(1070, 416);
            label11.Name = "label11";
            label11.Size = new Size(35, 20);
            label11.TabIndex = 34;
            label11.Text = "до :";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label12.Location = new Point(1072, 380);
            label12.Name = "label12";
            label12.Size = new Size(33, 20);
            label12.TabIndex = 35;
            label12.Text = "от :";
            // 
            // cmbSort
            // 
            cmbSort.FormattingEnabled = true;
            cmbSort.Items.AddRange(new object[] { "По фамилии", "По зарплате (по возрастанию)", "По зарплате (по убыванию)" });
            cmbSort.Location = new Point(658, 491);
            cmbSort.Name = "cmbSort";
            cmbSort.Size = new Size(151, 28);
            cmbSort.TabIndex = 36;
            // 
            // btnSort
            // 
            btnSort.Location = new Point(658, 529);
            btnSort.Name = "btnSort";
            btnSort.Size = new Size(153, 29);
            btnSort.TabIndex = 37;
            btnSort.Text = "Сортировать";
            btnSort.UseVisualStyleBackColor = true;
            btnSort.Click += btnSort_Click;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label13.Location = new Point(660, 458);
            label13.Name = "label13";
            label13.Size = new Size(103, 20);
            label13.TabIndex = 38;
            label13.Text = "Сортировка :";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1296, 573);
            Controls.Add(label13);
            Controls.Add(btnSort);
            Controls.Add(cmbSort);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(txtSalaryMax);
            Controls.Add(txtSalaryMin);
            Controls.Add(btnResetFilter);
            Controls.Add(label9);
            Controls.Add(btnApplyFilter);
            Controls.Add(cmbFilterPosition);
            Controls.Add(buttonPrint);
            Controls.Add(buttonExport);
            Controls.Add(btnCard);
            Controls.Add(btnClearSearch);
            Controls.Add(label8);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(txtAddress);
            Controls.Add(txtAbout);
            Controls.Add(txtPhone);
            Controls.Add(btnEdit);
            Controls.Add(btnDelete);
            Controls.Add(lblCount);
            Controls.Add(lblInstruction);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnAdd);
            Controls.Add(txtFullName);
            Controls.Add(txtSalary);
            Controls.Add(txtPosition);
            Controls.Add(button1);
            Controls.Add(listBox1);
            Name = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listBox1;
        private Button button1;
        private TextBox txtPosition;
        private TextBox txtSalary;
        private TextBox txtFullName;
        private Button btnAdd;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label lblInstruction;
        private Label lblCount;
        private Button btnDelete;
        private Button btnEdit;
        private TextBox txtPhone;
        private TextBox txtAbout;
        private TextBox txtAddress;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox txtSearch;
        private Button btnSearch;
        private Label label8;
        private Button btnClearSearch;
        private Button btnCard;
        private Button buttonExport;
        private Button buttonPrint;
        private ComboBox cmbFilterPosition;
        private Button btnApplyFilter;
        private Label label9;
        private Button btnResetFilter;
        private TextBox txtSalaryMin;
        private TextBox txtSalaryMax;
        private Label label10;
        private Label label11;
        private Label label12;
        private ComboBox cmbSort;
        private Button btnSort;
        private Label label13;
    }
}
