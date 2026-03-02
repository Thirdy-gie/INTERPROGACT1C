namespace WinFormsApp11
{
    partial class Studentlist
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
            dgvStudent = new DataGridView();
            btnRec1 = new Button();
            txtAge1 = new TextBox();
            txtLastN1 = new TextBox();
            txtFirstN1 = new TextBox();
            cmbSection1 = new ComboBox();
            cmbCourse1 = new ComboBox();
            lblAge1 = new Label();
            lblSection1 = new Label();
            lblCourse1 = new Label();
            lblLastN1 = new Label();
            lblFirstN1 = new Label();
            lblStudentInfo = new Label();
            label1 = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnRefresh = new Button();
            textBox2 = new TextBox();
            lblID = new Label();
            btnDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvStudent).BeginInit();
            SuspendLayout();
            // 
            // dgvStudent
            // 
            dgvStudent.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudent.Location = new Point(31, 118);
            dgvStudent.Name = "dgvStudent";
            dgvStudent.Size = new Size(381, 237);
            dgvStudent.TabIndex = 0;
            // 
            // btnRec1
            // 
            btnRec1.Location = new Point(580, 268);
            btnRec1.Name = "btnRec1";
            btnRec1.Size = new Size(131, 37);
            btnRec1.TabIndex = 22;
            btnRec1.Text = "SAVE RECORD";
            btnRec1.UseVisualStyleBackColor = true;
            // 
            // txtAge1
            // 
            txtAge1.Location = new Point(579, 236);
            txtAge1.Name = "txtAge1";
            txtAge1.Size = new Size(132, 23);
            txtAge1.TabIndex = 21;
            // 
            // txtLastN1
            // 
            txtLastN1.Location = new Point(579, 147);
            txtLastN1.Name = "txtLastN1";
            txtLastN1.Size = new Size(132, 23);
            txtLastN1.TabIndex = 20;
            // 
            // txtFirstN1
            // 
            txtFirstN1.Location = new Point(579, 118);
            txtFirstN1.Name = "txtFirstN1";
            txtFirstN1.Size = new Size(132, 23);
            txtFirstN1.TabIndex = 19;
            // 
            // cmbSection1
            // 
            cmbSection1.FormattingEnabled = true;
            cmbSection1.Location = new Point(579, 206);
            cmbSection1.Name = "cmbSection1";
            cmbSection1.Size = new Size(132, 23);
            cmbSection1.TabIndex = 18;
            // 
            // cmbCourse1
            // 
            cmbCourse1.FormattingEnabled = true;
            cmbCourse1.Location = new Point(579, 177);
            cmbCourse1.Name = "cmbCourse1";
            cmbCourse1.Size = new Size(132, 23);
            cmbCourse1.TabIndex = 17;
            // 
            // lblAge1
            // 
            lblAge1.AutoSize = true;
            lblAge1.Location = new Point(538, 241);
            lblAge1.Name = "lblAge1";
            lblAge1.Size = new Size(31, 15);
            lblAge1.TabIndex = 16;
            lblAge1.Text = "Age:";
            // 
            // lblSection1
            // 
            lblSection1.AutoSize = true;
            lblSection1.Location = new Point(524, 209);
            lblSection1.Name = "lblSection1";
            lblSection1.Size = new Size(49, 15);
            lblSection1.TabIndex = 15;
            lblSection1.Text = "Section:";
            // 
            // lblCourse1
            // 
            lblCourse1.AutoSize = true;
            lblCourse1.Location = new Point(526, 181);
            lblCourse1.Name = "lblCourse1";
            lblCourse1.Size = new Size(47, 15);
            lblCourse1.TabIndex = 14;
            lblCourse1.Text = "Course:";
            // 
            // lblLastN1
            // 
            lblLastN1.AutoSize = true;
            lblLastN1.Location = new Point(508, 152);
            lblLastN1.Name = "lblLastN1";
            lblLastN1.Size = new Size(66, 15);
            lblLastN1.TabIndex = 13;
            lblLastN1.Text = "Last Name:";
            // 
            // lblFirstN1
            // 
            lblFirstN1.AutoSize = true;
            lblFirstN1.Location = new Point(506, 126);
            lblFirstN1.Name = "lblFirstN1";
            lblFirstN1.Size = new Size(67, 15);
            lblFirstN1.TabIndex = 12;
            lblFirstN1.Text = "First Name:";
            // 
            // lblStudentInfo
            // 
            lblStudentInfo.AutoSize = true;
            lblStudentInfo.Location = new Point(517, 57);
            lblStudentInfo.Name = "lblStudentInfo";
            lblStudentInfo.Size = new Size(187, 15);
            lblStudentInfo.TabIndex = 23;
            lblStudentInfo.Text = "UPDATE STUDENT INFORMATION";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(31, 57);
            label1.Name = "label1";
            label1.Size = new Size(187, 15);
            label1.TabIndex = 24;
            label1.Text = "UPDATE STUDENT INFORMATION";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(31, 89);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(119, 23);
            txtSearch.TabIndex = 25;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(156, 89);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(72, 23);
            btnSearch.TabIndex = 26;
            btnSearch.Text = "SAVE RECORD";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(339, 46);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(73, 37);
            btnRefresh.TabIndex = 27;
            btnRefresh.Text = "REFRESH";
            btnRefresh.UseVisualStyleBackColor = true;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(580, 89);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(132, 23);
            textBox2.TabIndex = 28;
            // 
            // lblID
            // 
            lblID.AutoSize = true;
            lblID.Location = new Point(502, 93);
            lblID.Name = "lblID";
            lblID.Size = new Size(67, 15);
            lblID.TabIndex = 29;
            lblID.Text = "First Name:";
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(581, 318);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(131, 37);
            btnDelete.TabIndex = 30;
            btnDelete.Text = "DELETE RECORD";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // Studentlist
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDelete);
            Controls.Add(lblID);
            Controls.Add(textBox2);
            Controls.Add(btnRefresh);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(label1);
            Controls.Add(lblStudentInfo);
            Controls.Add(btnRec1);
            Controls.Add(txtAge1);
            Controls.Add(txtLastN1);
            Controls.Add(txtFirstN1);
            Controls.Add(cmbSection1);
            Controls.Add(cmbCourse1);
            Controls.Add(lblAge1);
            Controls.Add(lblSection1);
            Controls.Add(lblCourse1);
            Controls.Add(lblLastN1);
            Controls.Add(lblFirstN1);
            Controls.Add(dgvStudent);
            Name = "Studentlist";
            Text = "Studentlist";
            ((System.ComponentModel.ISupportInitialize)dgvStudent).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvStudent;
        private Button btnRec1;
        private TextBox txtAge1;
        private TextBox txtLastN1;
        private TextBox txtFirstN1;
        private ComboBox cmbSection1;
        private ComboBox cmbCourse1;
        private Label lblAge1;
        private Label lblSection1;
        private Label lblCourse1;
        private Label lblLastN1;
        private Label lblFirstN1;
        private Label lblStudentInfo;
        private Label label1;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnRefresh;
        private TextBox textBox2;
        private Label lblID;
        private Button btnDelete;
    }
}