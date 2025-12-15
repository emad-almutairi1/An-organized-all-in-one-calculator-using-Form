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
   
    public partial class Timer : Form
    {
        int seconds = 0;
        bool isRunning = false; 

        public Timer()
        {
            InitializeComponent();
           
        }

        private void Timer_Load(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            seconds++;
            TimeSpan t = TimeSpan.FromSeconds(seconds);
            label8.Text = t.ToString(@"hh\:mm\:ss");
        }

        private void button40_Click(object sender, EventArgs e)
        {
            if (!isRunning)
            {
                timer1.Start();
                isRunning = true;
            }
        }

        private void button41_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            isRunning = false;
        }

        private void button42_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            seconds = 0;
            label8.Text = "00:00:00";
            isRunning = false;
        }
    }
}
