namespace WinFormsApp11
{
    partial class dashboard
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
            btnRegister = new Button();
            btnStudentL = new Button();
            SuspendLayout();
            // 
            // btnRegister
            // 
            btnRegister.BackColor = SystemColors.ControlLight;
            btnRegister.Location = new Point(81, 169);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(292, 101);
            btnRegister.TabIndex = 0;
            btnRegister.Text = "REGISTER STUDENT";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += button1_Click;
            // 
            // btnStudentL
            // 
            btnStudentL.BackColor = SystemColors.ControlLight;
            btnStudentL.Location = new Point(420, 169);
            btnStudentL.Name = "btnStudentL";
            btnStudentL.Size = new Size(274, 101);
            btnStudentL.TabIndex = 1;
            btnStudentL.Text = "STUDENT LIST";
            btnStudentL.UseVisualStyleBackColor = false;
            // 
            // dashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnStudentL);
            Controls.Add(btnRegister);
            Name = "dashboard";
            Text = "dashboard";
            ResumeLayout(false);
        }

        #endregion

        private Button btnRegister;
        private Button btnStudentL;
    }
}