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
            SuspendLayout();
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(12, 38);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(776, 244);
            listBox1.TabIndex = 0;
            // 
            // button1
            // 
            button1.Location = new Point(523, 315);
            button1.Name = "button1";
            button1.Size = new Size(233, 29);
            button1.TabIndex = 1;
            button1.Text = "Показать список сотрудников";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // txtPosition
            // 
            txtPosition.Location = new Point(110, 350);
            txtPosition.Name = "txtPosition";
            txtPosition.Size = new Size(387, 27);
            txtPosition.TabIndex = 2;
            // 
            // txtSalary
            // 
            txtSalary.Location = new Point(110, 383);
            txtSalary.Name = "txtSalary";
            txtSalary.Size = new Size(387, 27);
            txtSalary.TabIndex = 3;
            txtSalary.TextChanged += txtSalary_TextChanged;
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(110, 317);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(387, 27);
            txtFullName.TabIndex = 4;
            txtFullName.TextChanged += textBox3_TextChanged;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(190, 413);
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
            label1.Location = new Point(56, 324);
            label1.Name = "label1";
            label1.Size = new Size(42, 20);
            label1.TabIndex = 6;
            label1.Text = "ФИО";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(18, 357);
            label2.Name = "label2";
            label2.Size = new Size(86, 20);
            label2.TabIndex = 7;
            label2.Text = "Должность";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(25, 386);
            label3.Name = "label3";
            label3.Size = new Size(73, 20);
            label3.TabIndex = 8;
            label3.Text = "Зарплата";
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
            btnDelete.Location = new Point(523, 399);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(209, 29);
            btnDelete.TabIndex = 11;
            btnDelete.Text = "Удалить сотрудника";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(526, 360);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(230, 29);
            btnEdit.TabIndex = 12;
            btnEdit.Text = "Изменить данные";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += button2_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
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
            Load += Form1_Load;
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
    }
}
