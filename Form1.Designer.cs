namespace Assignment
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
            txtPassword = new TextBox();
            label1 = new Label();
            lblStatus = new Label();
            label2 = new Label();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Location = new Point(11, 14);
            txtPassword.Multiline = true;
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.ReadOnly = true;
            txtPassword.Size = new Size(652, 46);
            txtPassword.TabIndex = 0;
            txtPassword.MouseClick += txtPassword_LeftClick;
            txtPassword.DoubleClick += txtPassword_DoubleClick;
            txtPassword.MouseDown += txtPassword_MouseDown;
            txtPassword.MouseEnter += txtPassword_MouseEnter;
            txtPassword.MouseLeave += txtPassword_MouseLeave;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(200, 47);
            label1.Name = "label1";
            label1.Size = new Size(351, 28);
            label1.TabIndex = 1;
            label1.Text = "Interactive Password Interface Field";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblStatus.ForeColor = SystemColors.Highlight;
            lblStatus.Location = new Point(318, 371);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(137, 25);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "Status : Ready";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(64, 224);
            label2.Name = "label2";
            label2.Size = new Size(347, 125);
            label2.TabIndex = 3;
            label2.Text = "Interactive Features:\r\n• Hover - Reveal Password\r\n• Right Click - Generate Random Password\r\n• Left_Click - Copy to Clipboard\r\n• Double-click - Clear password\r\n";
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveBorder;
            panel1.Controls.Add(txtPassword);
            panel1.Location = new Point(64, 92);
            panel1.Name = "panel1";
            panel1.Size = new Size(686, 107);
            panel1.TabIndex = 4;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Controls.Add(label2);
            Controls.Add(lblStatus);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtPassword;
        private Label label1;
        private Label lblStatus;
        private Label label2;
        private Panel panel1;
    }
}
