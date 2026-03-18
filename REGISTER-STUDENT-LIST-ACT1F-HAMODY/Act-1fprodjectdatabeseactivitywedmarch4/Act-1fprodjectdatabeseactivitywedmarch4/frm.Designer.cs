namespace Act_1fprodjectdatabeseactivitywedmarch4
{
    partial class frmDashBoard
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
            btbRegisterstudents = new Button();
            btnStudentlist = new Button();
            SuspendLayout();
            // 
            // btbRegisterstudents
            // 
            btbRegisterstudents.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btbRegisterstudents.Location = new Point(71, 94);
            btbRegisterstudents.Name = "btbRegisterstudents";
            btbRegisterstudents.Size = new Size(339, 110);
            btbRegisterstudents.TabIndex = 0;
            btbRegisterstudents.Text = "Register Students";
            btbRegisterstudents.UseVisualStyleBackColor = true;
            // 
            // btnStudentlist
            // 
            btnStudentlist.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnStudentlist.Location = new Point(462, 94);
            btnStudentlist.Name = "btnStudentlist";
            btnStudentlist.Size = new Size(331, 110);
            btnStudentlist.TabIndex = 1;
            btnStudentlist.Text = "Student List";
            btnStudentlist.UseVisualStyleBackColor = true;
            // 
            // frmDashBoard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(896, 316);
            Controls.Add(btnStudentlist);
            Controls.Add(btbRegisterstudents);
            Name = "frmDashBoard";
            Text = "frm";
            ResumeLayout(false);
        }

        #endregion

        private Button btbRegisterstudents;
        private Button btnStudentlist;
    }
}