using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;





namespace All_in_one_Organizer.Forms
{
    public partial class Currency_C : Form
    {


        public Currency_C()
        {
            InitializeComponent();
        }      

        private void Currency_C_Load(object sender, EventArgs e)
        {

            List<string> currencies = new List<string>()
    {
        "USD", 
        "EUR", 
        "SAR", 
        "EGP", 
        "GBP", 
        "JPY",
        "KWD", 
        "AED", 
        "BHD", 
        "QAR", 
        "OMR", 
        "TRY", 
        "INR", 
        "CNY", 
        "CAD", 
    };

            comboBox1.Items.AddRange(currencies.ToArray());
            comboBox2.Items.AddRange(currencies.ToArray());

            comboBox1.SelectedItem = "USD";
            comboBox2.SelectedItem = "SAR";
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void webBrowser1_DocumentCompleted(object sender, WebBrowserDocumentCompletedEventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            string fromCurrency = comboBox1.SelectedItem.ToString();
            string toCurrency = comboBox2.SelectedItem.ToString();

            double amount;
            if (!double.TryParse(textBox1.Text, out amount))
            {
                MessageBox.Show("Please enter a valid amount to convert.", "Error", MessageBoxButtons.OK);
                return;
            }

            double exchangeRate;

            try
            {
                exchangeRate = GetExchangeRate(fromCurrency, toCurrency);
            }
            catch
            {
                MessageBox.Show("An error occurred while retrieving the exchange rate!", "Error - API error", MessageBoxButtons.OK);
                return;
            }

            double convertedAmount = amount * exchangeRate;

            label1.Text = $"Converted amount: {amount} {fromCurrency} = {convertedAmount.ToString("F2")} {toCurrency}";
            label2.Text = $"Conversion rate: 1 {fromCurrency} = {exchangeRate} {toCurrency}";
        }


        private double GetExchangeRate(string fromCurrency, string toCurrency)
        {
            string json;

            using (var client = new WebClient())
            {
                json = client.DownloadString($"https://api.exchangerate-api.com/v4/latest/{fromCurrency}");
            }

            var data = JObject.Parse(json);
            var rate = (double)data["rates"][toCurrency];
            return rate;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
