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
    public partial class Form16 : Form
    {
        public Form16()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string inputAge = textBox1.Text;
            int userAge = Convert.ToInt32(inputAge);


            if (userAge == 0 || userAge <= 17)
            {
                MessageBox.Show("You are a minor", "Result",
                MessageBoxButtons.OK, MessageBoxIcon.None, MessageBoxDefaultButton.Button1);

                Form17 minor = new Form17();
                minor.ShowDialog();
                minor = null;
                this.Show();
            }
            else if (userAge == 18 || userAge <= 59)
            {
                MessageBox.Show("You are an Adult", "Result",
                MessageBoxButtons.OK, MessageBoxIcon.None, MessageBoxDefaultButton.Button1);

                Form18 adult = new Form18();
                adult.ShowDialog();
                adult = null;
                this.Show();
            }
            else if (userAge >= 60)
            {
                MessageBox.Show("You are a Senior Citizen", "Result",
                MessageBoxButtons.OK, MessageBoxIcon.None, MessageBoxDefaultButton.Button1);

                Form19 old = new Form19();
                old.ShowDialog();
                old = null;
                this.Show();
            }
            else {
                    MessageBox.Show("Invalid Age", "Result",
                    MessageBoxButtons.OK, MessageBoxIcon.None, MessageBoxDefaultButton.Button1);
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
