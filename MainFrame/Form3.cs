using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MainFrame
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {

                String userInYear = textBox1.Text;
                int birthYear = Convert.ToInt32(userInYear);

                int age = 2024 - birthYear;

                MessageBox.Show("You are : " + age + " years old.", "Result",
                    MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

            }

            catch (FormatException)
            {

                MessageBox.Show("Error Information Details: Input String was not in a correct format.", "Error", 
                MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);

            }
        }
    }
}
