using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MainFrame
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            string userName1 = "Admin";
            string userName2 = "Super Admin";

            int passNormieAdmin = 12345;
            int passSuperAdmin = 6789;

            string inputUserName = textBox1.Text;
            string userInPassNormalAdmin = textBox2.Text;
            string userInPassSuperAdmin = textBox2.Text;
            int password1 = Convert.ToInt32(userInPassNormalAdmin);
            int password2 = Convert.ToInt32(userInPassSuperAdmin);

            //conditions
            if (inputUserName == (userName1) && password1 == passNormieAdmin)
            {
                MessageBox.Show("Welcome Admin!", "Successful Login.",
                MessageBoxButtons.OK, MessageBoxIcon.None, MessageBoxDefaultButton.Button1);

                this.Hide();
                Form15 HomePage = new Form15();
                HomePage.ShowDialog();
                HomePage = null;
                this.Show();
            }
            else if (inputUserName == userName2 && password2 == passSuperAdmin)
            {
                MessageBox.Show("Welcome SuperAdmin!", "Successful Login.",
                MessageBoxButtons.OK, MessageBoxIcon.None, MessageBoxDefaultButton.Button1);

                this.Hide();
                Form15 HomePage = new Form15();
                HomePage.ShowDialog();
                HomePage = null;
                this.Show();
            }
            else if (password1 != passNormieAdmin || password2 != passSuperAdmin)
            {
                MessageBox.Show("Access Denied!", "Unsuccessful Login.",
                MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
            }
            else if (inputUserName != userName1 || inputUserName != userName2)
            {
                MessageBox.Show("Access Denied!", "Unuccessful Login.",
                MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
            }
            else 
            {
                MessageBox.Show("Access Denied!", "Unuccessful Login.",
                MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
            }
            
            //end of conditions

            textBox1.Text = "";
            textBox2.Text = "";

            
        }
    }
}
