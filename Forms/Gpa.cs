using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace All_in_one_Organizer.Forms
{
    public partial class Gpa : Form
    {
        Dictionary<string, double> gradePoints = new Dictionary<string, double>()
        {
            {"A+", 5.0}, {"A", 4.75}, {"B+", 4.5}, {"B", 4.0},
            {"C+", 3.5}, {"C", 3.0}, {"D+", 2.5}, {"D", 2.0}, {"F", 1.0}
        };

        public Gpa()
        {
            InitializeComponent();
        }
    


        private void button1_Click(object sender, EventArgs e)
        {
            FlowLayoutPanel panel = new FlowLayoutPanel();
            panel.Width = 300;
            panel.Height = 40;


            ComboBox comboBox1 = new ComboBox();
            comboBox1.Items.AddRange(new object[] { "A+", "A", "B+", "B", "C+", "C", "D+", "D", "F" });
            comboBox1.SelectedIndex = 0;

            NumericUpDown numericUpDown1 = new NumericUpDown();
            numericUpDown1.Minimum = 1;
            numericUpDown1.Maximum = 6;

            Button buttonX = new Button();
            buttonX.Text = "X";
            buttonX.Width = 30;   
            buttonX.Height = 30;  
            buttonX.Click += (s, ev) => { flowLayoutPanel1.Controls.Remove(panel); };

            panel.Controls.Add(comboBox1);
            panel.Controls.Add(numericUpDown1);
            panel.Controls.Add(buttonX);

            flowLayoutPanel1.Controls.Add(panel);
      
                
        }

        private void button2_Click(object sender, EventArgs e)
        {
            double prevGpa = 0, prevHours = 0;

            double.TryParse(textBox1.Text, out prevGpa);  
            double.TryParse(textBox2.Text, out prevHours);

            double totalPoints = prevGpa * prevHours;
            double totalHours = prevHours;

            foreach (FlowLayoutPanel pnl in flowLayoutPanel1.Controls)
            {
                ComboBox cmb = pnl.Controls[0] as ComboBox;
                NumericUpDown num = pnl.Controls[1] as NumericUpDown;

                string grade = cmb.SelectedItem.ToString();
                int hours = (int)num.Value;

                totalPoints += gradePoints[grade] * hours;
                totalHours += hours;
            }

            if (totalHours > 0)
                label1.Text = "GPA Total: " + (totalPoints / totalHours).ToString("0.00");
            else
                label1.Text = "Enter valid data";
        }

        private void Gpa_Load(object sender, EventArgs e)
        {
            button1_Click(null, null);
            button1_Click(null, null);
            button1_Click(null, null);
        }
    }
}
