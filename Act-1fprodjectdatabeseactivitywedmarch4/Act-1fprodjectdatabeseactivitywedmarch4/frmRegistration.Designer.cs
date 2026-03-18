namespace Act_1fprodjectdatabeseactivitywedmarch4
{
    partial class frmRegistration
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
            lblRegisterStudentInformation = new Label();
            txtFirstName = new TextBox();
            txtLastname = new TextBox();
            txtAge = new TextBox();
            cmbCourse = new ComboBox();
            cmbSection = new ComboBox();
            lblFirstName = new Label();
            lblLastName = new Label();
            lblCourse = new Label();
            lblSection = new Label();
            lblAge = new Label();
            btnSaverecord = new Button();
            SuspendLayout();
            // 
            // lblRegisterStudentInformation
            // 
            lblRegisterStudentInformation.AutoSize = true;
            lblRegisterStudentInformation.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRegisterStudentInformation.Location = new Point(43, 53);
            lblRegisterStudentInformation.Name = "lblRegisterStudentInformation";
            lblRegisterStudentInformation.Size = new Size(327, 25);
            lblRegisterStudentInformation.TabIndex = 0;
            lblRegisterStudentInformation.Text = "REGISTER STUDENT INFORMATION";
            // 
            // txtFirstName
            // 
            txtFirstName.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFirstName.Location = new Point(168, 90);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.PlaceholderText = "Enter Firstname:";
            txtFirstName.Size = new Size(165, 27);
            txtFirstName.TabIndex = 1;
            // 
            // txtLastname
            // 
            txtLastname.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLastname.Location = new Point(168, 126);
            txtLastname.Name = "txtLastname";
            txtLastname.PlaceholderText = "Enter Lastname:";
            txtLastname.Size = new Size(165, 27);
            txtLastname.TabIndex = 2;
            // 
            // txtAge
            // 
            txtAge.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAge.Location = new Point(168, 230);
            txtAge.Name = "txtAge";
            txtAge.PlaceholderText = "Enter Age:";
            txtAge.Size = new Size(165, 27);
            txtAge.TabIndex = 3;
            // 
            // cmbCourse
            // 
            cmbCourse.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbCourse.FormattingEnabled = true;
            cmbCourse.Items.AddRange(new object[] { "ACT", "ENTREP", "BSOA", "CT", "HM", "" });
            cmbCourse.Location = new Point(168, 157);
            cmbCourse.Name = "cmbCourse";
            cmbCourse.Size = new Size(165, 28);
            cmbCourse.TabIndex = 4;
            // 
            // cmbSection
            // 
            cmbSection.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbSection.FormattingEnabled = true;
            cmbSection.Items.AddRange(new object[] { "ACT-1A", "ACT-1B", "ACT-1C", "ACT-1D", "ACT-1E", "ACT-1F", "ACT-1G" });
            cmbSection.Location = new Point(168, 193);
            cmbSection.Name = "cmbSection";
            cmbSection.Size = new Size(165, 28);
            cmbSection.TabIndex = 5;
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFirstName.Location = new Point(61, 97);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(90, 20);
            lblFirstName.TabIndex = 6;
            lblFirstName.Text = "First Name:";
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLastName.Location = new Point(66, 133);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(88, 20);
            lblLastName.TabIndex = 7;
            lblLastName.Text = "Last Name:";
            // 
            // lblCourse
            // 
            lblCourse.AutoSize = true;
            lblCourse.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCourse.Location = new Point(90, 167);
            lblCourse.Name = "lblCourse";
            lblCourse.Size = new Size(61, 20);
            lblCourse.TabIndex = 8;
            lblCourse.Text = "Course:";
            // 
            // lblSection
            // 
            lblSection.AutoSize = true;
            lblSection.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSection.Location = new Point(90, 201);
            lblSection.Name = "lblSection";
            lblSection.Size = new Size(64, 20);
            lblSection.TabIndex = 9;
            lblSection.Text = "Section:";
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAge.Location = new Point(110, 237);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(41, 20);
            lblAge.TabIndex = 10;
            lblAge.Text = "Age:";
            // 
            // btnSaverecord
            // 
            btnSaverecord.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSaverecord.Location = new Point(168, 263);
            btnSaverecord.Name = "btnSaverecord";
            btnSaverecord.Size = new Size(165, 42);
            btnSaverecord.TabIndex = 11;
            btnSaverecord.Text = "SAVE RECORD";
            btnSaverecord.UseVisualStyleBackColor = true;
            // 
            // frmRegistration
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(420, 450);
            Controls.Add(btnSaverecord);
            Controls.Add(lblAge);
            Controls.Add(lblSection);
            Controls.Add(lblCourse);
            Controls.Add(lblLastName);
            Controls.Add(lblFirstName);
            Controls.Add(cmbSection);
            Controls.Add(cmbCourse);
            Controls.Add(txtAge);
            Controls.Add(txtLastname);
            Controls.Add(txtFirstName);
            Controls.Add(lblRegisterStudentInformation);
            Name = "frmRegistration";
            Text = "frmRegistration";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblRegisterStudentInformation;
        private TextBox txtFirstName;
        private TextBox txtLastname;
        private TextBox txtAge;
        private ComboBox cmbCourse;
        private ComboBox cmbSection;
        private Label lblFirstName;
        private Label lblLastName;
        private Label lblCourse;
        private Label lblSection;
        private Label lblAge;
        private Button btnSaverecord;
    }
}