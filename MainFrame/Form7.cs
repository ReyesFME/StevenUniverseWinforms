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
    public partial class Form7 : Form
    {
        public Form7()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string userInput = textBox1.Text;

            int num = Convert.ToInt32(userInput);

            switch (num)
            {
                case 1:
                    MessageBox.Show("Day of the Week: Monday", "Result",
                    MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                    textBox1.Clear();
                    break;

                case 2:
                    MessageBox.Show("Day of the Week: Tuesday", "Result",
                    MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    textBox1.Clear();
                    break;

                case 3:
                    MessageBox.Show("Day of the Week: Wednesday", "Result",
                    MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    textBox1.Clear();
                    break;

                case 4:
                    MessageBox.Show("Day of the Week: Thursday", "Result",
                    MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    textBox1.Clear();
                    break;

                case 5:
                    MessageBox.Show("Day of the Week: Friday", "Result",
                    MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    textBox1.Clear();
                    break;

                case 6:
                    MessageBox.Show("Day of the Week: Saturday", "Result",
                    MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    textBox1.Clear();
                    break;

                case 7:
                    MessageBox.Show("Day of the Week: Sunday", "Result",
                    MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    textBox1.Clear();
                    break;

                default:
                    MessageBox.Show("Invalid Input. Please enter numbers 1-7 only", "Result",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                    textBox1.Clear();
                    break;


            }

            textBox1.Text = ""; //clears the content of the text box after getting a result
        }

        private void Form7_Load(object sender, EventArgs e)
        {

        }
    }
}
