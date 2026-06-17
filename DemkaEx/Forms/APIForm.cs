using System;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
namespace DemkaEx.Forms
{
    public partial class APIForm : Form
    {
        HttpClient client = new HttpClient();

        public APIForm()
        {
            InitializeComponent();
        }

        private async void btnGet_Click(object sender, EventArgs e)
        {
            try
            {
                Message message = await client.GetFromJsonAsync<Message>("http://localhost:4444/TransferSimulator/");
                labelGet.Text = message.value;
            }
            catch (HttpRequestException)
            {
                MessageBox.Show("Соединение не установлено!");
            }
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            if (labelGet.Text == "Нет данных для проверки")
                labelCheck.Text = "Нет данных для проверки! Нажмите 'Получить данные'";

            else
            {
                if (Regex.IsMatch(labelGet.Text, @"^[0-9]+$"))
                    labelCheck.Text = "";
                else
                    labelCheck.Text = "";
            }
        }
    }

    class Message
    {
        public string value { get; set; }
    }
}