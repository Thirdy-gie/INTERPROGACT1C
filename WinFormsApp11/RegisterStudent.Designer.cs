namespace WinFormsApp11
{
    partial class RegisterStudent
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
            lblRegInfo = new Label();
            lblFirstN = new Label();
            lblLastN = new Label();
            lblCourse = new Label();
            lblSection = new Label();
            lblAge = new Label();
            cmbCourse = new ComboBox();
            cmbSection = new ComboBox();
            txtFIrstN = new TextBox();
            txtLastN = new TextBox();
            txtAge = new TextBox();
            btnRec = new Button();
            SuspendLayout();
            // 
            // lblRegInfo
            // 
            lblRegInfo.AutoSize = true;
            lblRegInfo.Location = new Point(95, 57);
            lblRegInfo.Name = "lblRegInfo";
            lblRegInfo.Size = new Size(194, 15);
            lblRegInfo.TabIndex = 0;
            lblRegInfo.Text = "REGISTER STUDENT INFORMATION";
            // 
            // lblFirstN
            // 
            lblFirstN.AutoSize = true;
            lblFirstN.Location = new Point(85, 111);
            lblFirstN.Name = "lblFirstN";
            lblFirstN.Size = new Size(67, 15);
            lblFirstN.TabIndex = 1;
            lblFirstN.Text = "First Name:";
            // 
            // lblLastN
            // 
            lblLastN.AutoSize = true;
            lblLastN.Location = new Point(86, 140);
            lblLastN.Name = "lblLastN";
            lblLastN.Size = new Size(66, 15);
            lblLastN.TabIndex = 2;
            lblLastN.Text = "Last Name:";
            // 
            // lblCourse
            // 
            lblCourse.AutoSize = true;
            lblCourse.Location = new Point(104, 169);
            lblCourse.Name = "lblCourse";
            lblCourse.Size = new Size(47, 15);
            lblCourse.TabIndex = 3;
            lblCourse.Text = "Course:";
            // 
            // lblSection
            // 
            lblSection.AutoSize = true;
            lblSection.Location = new Point(102, 197);
            lblSection.Name = "lblSection";
            lblSection.Size = new Size(49, 15);
            lblSection.TabIndex = 4;
            lblSection.Text = "Section:";
            lblSection.Click += label5_Click;
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Location = new Point(116, 229);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(31, 15);
            lblAge.TabIndex = 5;
            lblAge.Text = "Age:";
            // 
            // cmbCourse
            // 
            cmbCourse.FormattingEnabled = true;
            cmbCourse.Location = new Point(157, 165);
            cmbCourse.Name = "cmbCourse";
            cmbCourse.Size = new Size(132, 23);
            cmbCourse.TabIndex = 6;
            // 
            // cmbSection
            // 
            cmbSection.FormattingEnabled = true;
            cmbSection.Location = new Point(157, 194);
            cmbSection.Name = "cmbSection";
            cmbSection.Size = new Size(132, 23);
            cmbSection.TabIndex = 7;
            // 
            // txtFIrstN
            // 
            txtFIrstN.Location = new Point(157, 106);
            txtFIrstN.Name = "txtFIrstN";
            txtFIrstN.Size = new Size(132, 23);
            txtFIrstN.TabIndex = 8;
            // 
            // txtLastN
            // 
            txtLastN.Location = new Point(157, 135);
            txtLastN.Name = "txtLastN";
            txtLastN.Size = new Size(132, 23);
            txtLastN.TabIndex = 9;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(157, 224);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(132, 23);
            txtAge.TabIndex = 10;
            // 
            // btnRec
            // 
            btnRec.Location = new Point(158, 256);
            btnRec.Name = "btnRec";
            btnRec.Size = new Size(131, 37);
            btnRec.TabIndex = 11;
            btnRec.Text = "SAVE RECORD";
            btnRec.UseVisualStyleBackColor = true;
            // 
            // RegisterStudent
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(438, 450);
            Controls.Add(btnRec);
            Controls.Add(txtAge);
            Controls.Add(txtLastN);
            Controls.Add(txtFIrstN);
            Controls.Add(cmbSection);
            Controls.Add(cmbCourse);
            Controls.Add(lblAge);
            Controls.Add(lblSection);
            Controls.Add(lblCourse);
            Controls.Add(lblLastN);
            Controls.Add(lblFirstN);
            Controls.Add(lblRegInfo);
            Name = "RegisterStudent";
            Text = "RegisterStudent";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblRegInfo;
        private Label lblFirstN;
        private Label lblLastN;
        private Label lblCourse;
        private Label lblSection;
        private Label lblAge;
        private ComboBox cmbCourse;
        private ComboBox cmbSection;
        private TextBox txtFIrstN;
        private TextBox txtLastN;
        private TextBox txtAge;
        private Button btnRec;
    }
}