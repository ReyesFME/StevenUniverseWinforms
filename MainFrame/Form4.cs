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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string inputStr = textBox1.Text;

                // Ensure only one character is entered
                if (inputStr.Length == 1)
                {
                    char userInput = Convert.ToChar(inputStr);

                    // Check if the character is a letter
                    if (char.IsLetter(userInput))
                    {

                        if ("aeiouAEIOU".IndexOf(userInput) >= 0)
                        {
                            MessageBox.Show(userInput + " is a Vowel", "Result",
                            MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        }

                        else
                        {
                            MessageBox.Show(userInput + " is a Consonant", "Result",
                            MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Please enter a valid letter.", "That's not a letter",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                    }
                }
                else if (inputStr.Length != 1)
                {
                    MessageBox.Show("Please enter exactly one character.", "Notice",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Invalid Input from user", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                MessageBox.Show("Error Information: " + ex.Message);
            }

            textBox1.Text = "";
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
