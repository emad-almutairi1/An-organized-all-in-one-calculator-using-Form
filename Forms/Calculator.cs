using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace All_in_one_Organizer.Forms
{
    public partial class Calculator : Form
    {
      

        public Calculator()
        {
            InitializeComponent();

            InitializeCurrencyComboboxess();

        }


        private void InitializeCurrencyComboboxess()
        {
           
        }

        private void button39_Click(object sender, EventArgs e)
        {
           
        }
        

        private void Calculator_Load(object sender, EventArgs e)
        {
           
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            

        }

        private void button40_Click(object sender, EventArgs e)
        {
            
        }

        private void button41_Click(object sender, EventArgs e)
        {
           
        }

        private void button42_Click(object sender, EventArgs e)
        {
          
        }

        private void button14_Click(object sender, EventArgs e)
        {
            textBox1.Text += "0";
        }

        private void button20_Click(object sender, EventArgs e)
        {

            textBox1.Text += ".";
        }

        private void button11_Click(object sender, EventArgs e)
        {

            textBox1.Text += "1";
        }

        private void button15_Click(object sender, EventArgs e)
        {

            textBox1.Text += "2";
        }

        private void button21_Click(object sender, EventArgs e)
        {

            textBox1.Text += "3";
        }

        private void button12_Click(object sender, EventArgs e)
        {

            textBox1.Text += "4";
        }

        private void button16_Click(object sender, EventArgs e)
        {

            textBox1.Text += "5";
        }

        private void button18_Click(object sender, EventArgs e)
        {

            textBox1.Text += "6";
        }

        private void button13_Click(object sender, EventArgs e)
        {

            textBox1.Text += "7";
        }

        private void button17_Click(object sender, EventArgs e)
        {

            textBox1.Text += "8";
        }

        private void button19_Click(object sender, EventArgs e)
        {

            textBox1.Text += "9";
        }

        private void button23_Click(object sender, EventArgs e)
        {

            textBox1.Text += "+";
        }

        private void button24_Click(object sender, EventArgs e)
        {

            textBox1.Text += "-";
        }

        private void button25_Click(object sender, EventArgs e)
        {

            textBox1.Text += "*";
        }

        private void button22_Click(object sender, EventArgs e)
        {

            textBox1.Text += "/";
        }

        private void button26_Click(object sender, EventArgs e)
        {
            try
            {
                var Result = new DataTable().Compute(textBox1.Text, "");
                textBox1.Text = Result.ToString();
            }
            catch
            {
                textBox1.Text = "error";
            }
        }

        private void button28_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length > 0)
            {
                textBox1.Text = textBox1.Text.Substring(0, textBox1.Text.Length - 1);
            }
        }

        private void button27_Click(object sender, EventArgs e)
        {
            try
            {
                double val = double.Parse(textBox1.Text);
                val = val / 100;
                textBox1.Text = val.ToString();
            }
            catch
            {
                textBox1.Text = "error";
            }
        }

        private void Bsin_Click(object sender, EventArgs e)
        {
            double val = double.Parse(textBox1.Text);
            textBox1.Text = Math.Sin(val * Math.PI / 180).ToString(); 
        }

        private void Bcos_Click(object sender, EventArgs e)
        {
            double val = double.Parse(textBox1.Text);
            textBox1.Text = Math.Cos(val * Math.PI / 180).ToString();
        }

        private void Blog_Click(object sender, EventArgs e)
        {
            double val = double.Parse(textBox1.Text);
            textBox1.Text = Math.Log10(val).ToString();
        }

        private void button38_Click(object sender, EventArgs e)
        {
           
        }

        private void button29_Click(object sender, EventArgs e)
        {
            try
            {
                double val = double.Parse(textBox1.Text);
                textBox1.Text = Math.Sqrt(val).ToString();
            }
            catch
            {
                MessageBox.Show("error");
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            textBox1.Text += ")";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Text += "(";
        }

        private void button32_Click(object sender, EventArgs e)
        {
            try
            {
                double val = double.Parse(textBox1.Text);
                textBox1.Text = Math.Pow(val, 2).ToString();
            }
            catch
            {
                MessageBox.Show("error");
            }
        }

        private void Btan_Click(object sender, EventArgs e)
        {
            try
            {
                double val = double.Parse(textBox1.Text);
          
                textBox1.Text = Math.Tan(val * Math.PI / 180).ToString();
            }
            catch
            {
                MessageBox.Show("error");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                double val = double.Parse(textBox1.Text);
                textBox1.Text = Math.Sinh(val).ToString();
            }
            catch
            {
                MessageBox.Show("error");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (double.TryParse(textBox1.Text, out double num) && num > 0)
            {
                textBox1.Text = Math.Log(num).ToString();
            }
            else
            {
                MessageBox.Show("Please enter a positive number for the natural logarithm");
            }
        }

        private void button33_Click(object sender, EventArgs e)
        {
            
        }
        

        private void button1_Click(object sender, EventArgs e)
        {
          
        }
    }
}

