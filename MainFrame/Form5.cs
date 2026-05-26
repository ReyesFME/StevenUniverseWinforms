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
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string heightInput = textBox1.Text;
                string widthInput = textBox2.Text;

                double height = Convert.ToDouble(heightInput);
                double width = Convert.ToDouble(widthInput);
                double areaRec = height * width;
                MessageBox.Show("Area of the Rectangle: " + areaRec, "Calculated Result",
                MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);



            }

            catch (FormatException)
            {

                MessageBox.Show("Error Information Details: Input String was not in a correct format.", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);

            }

            textBox1.Text = "";
            textBox2.Text = "";
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
