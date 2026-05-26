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
    public partial class Form12 : Form
    {
        public Form12()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string userInputAge = textBox1.Text;
            int userAge = Convert.ToInt32(userInputAge);


            //conditions in if else statements
            if (userAge <= 17 && userAge >= 0)
            { //nested if start
                MessageBox.Show("That is not within the Legal Age ", "Warning",
                MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                //makes sure that the program wont continue if the age is not within the legal limit
            }
            else if (userAge >= 18)
            {
                string userInputGWA = textBox2.Text;
                int userGWA = Convert.ToInt32(userInputGWA);

                if (userGWA <= 74 && userGWA >= 0)
                {
                    MessageBox.Show("Need to study more!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                }
                    else if (userGWA >= 75 && userGWA <= 79)
                    {
                        MessageBox.Show("Satisfactory Student", "Your GWA",
                        MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    }
                        else if (userGWA >= 80 && userGWA <= 89)
                        {
                            MessageBox.Show("Average Student", "Your GWA",
                            MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        }
                            else if (userGWA >= 90 && userGWA <= 99)
                            {
                                MessageBox.Show("Excellent Student", "Your GWA",
                                MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            }
            } //end of nested if
        }
    }
}
