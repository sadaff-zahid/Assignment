using System;
using System.Text;
using System.Windows.Forms;

namespace Assignment
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void txtPassword_MouseEnter(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = true;
            lblStatus.Text = "Status: Password Visible";
        }

        private void txtPassword_MouseLeave(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = false;
            lblStatus.Text = "Status: Password Hidden";
        }

        private void txtPassword_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                txtPassword.Text = GeneratePassword(10);
                lblStatus.Text = "Status: Password Generated";
            }
        }

        private string GeneratePassword(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz123456789!@#$%&";
            Random rand = new Random();
            StringBuilder result = new StringBuilder();
            for (int i = 0; i < length; i++)
            {
                result.Append(chars[rand.Next(chars.Length)]);
            }
            return result.ToString();
        }
        private void txtPassword_LeftClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Clipboard.SetText(txtPassword.Text);
                lblStatus.Text = "Status : Password copied to Clipboard";
            }
        }

        private void txtPassword_DoubleClick(object sender, EventArgs e)
        {
            txtPassword.Clear();
            lblStatus.Text = "Status : Password Cleared";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = true;
        }
    }
}
