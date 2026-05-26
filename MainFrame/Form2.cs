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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            

                try
                {
                    string initialTemp = textBox1.Text;

                    double celciusTempt = Convert.ToDouble(initialTemp);
                    double convertedTemptF = (celciusTempt * 9 / 5) + 32;
                    MessageBox.Show("Celcius: " + initialTemp + "°" + "\nFahrenheit: " + convertedTemptF + "°", "Result",
                    MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    textBox1.Text = "";

                }

                catch (FormatException ex)
                {
                    MessageBox.Show("Error Information Details: Input String was not in a correct format.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                    textBox1.Text = "";
                }
        }
    }
}
