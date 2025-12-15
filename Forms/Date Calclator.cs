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
    public partial class Date_Calclator : Form
    {
        public Date_Calclator()
        {
            InitializeComponent();
        }

        private void Date_Calclator_Load(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;

            sDay.Text = now.Day.ToString();
            sMonth.Text = now.Month.ToString();
            sYear.Text = now.Year.ToString();
            sHour.Text = now.Hour.ToString();
            sMinute.Text = now.Minute.ToString();
            sSecond.Text = now.Second.ToString();
            eDay.Text = now.Day.ToString();
            eMonth.Text = now.Month.ToString();
            eYear.Text = now.Year.ToString();
            eHour.Text = now.Hour.ToString();
            eMinute.Text = now.Minute.ToString();
            eSecond.Text = now.Second.ToString();
        }

        private void button39_Click(object sender, EventArgs e)
        {
            try
            {
                int endDay = int.Parse(eDay.Text);
                int endMonth = int.Parse(eMonth.Text);
                int endYear = int.Parse(eYear.Text);
                int endHour = int.Parse(eHour.Text);
                int endMinute = int.Parse(eMinute.Text);
                int endSecond = int.Parse(eSecond.Text);

                int startDay = int.Parse(sDay.Text);
                int startMonth = int.Parse(sMonth.Text);
                int startYear = int.Parse(sYear.Text);
                int startHour = int.Parse(sHour.Text);
                int startMinute = int.Parse(sMinute.Text);
                int startSecond = int.Parse(sSecond.Text);

                DateTime start = new DateTime(startYear, startMonth, startDay, startHour, startMinute, startSecond);
                DateTime end = new DateTime(endYear, endMonth, endDay, endHour, endMinute, endSecond);

                if (end < start)
                {
                    MessageBox.Show("End time must be after start time");
                    return;
                }

                TimeSpan diff = end - start;

                label7.Text = $"Difference: {endYear - startYear} years, {endMonth - startMonth} months, {diff.Days} days, {diff.Hours} hours, {diff.Minutes} minutes, {diff.Seconds} seconds";
            }
            catch
            {
                MessageBox.Show("Please make sure to enter valid numbers");
            }
        }

        private void sHour_TextChanged(object sender, EventArgs e)
        {

        }

        private void eMinute_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
