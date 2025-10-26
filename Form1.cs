using System.Net.Sockets;
using System.Text;

namespace sockets_hw_client
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            string server = "127.0.0.1"; 
            int port = 5000;

            string filePath = txtFilePath.Text.Trim(); // Шлях до файлу, введений користувачем

            if (string.IsNullOrWhiteSpace(filePath))
            {
                MessageBox.Show("Будь ласка, введіть шлях до файлу.");
                return;
            }

            try
            {
                using (TcpClient client = new TcpClient())
                {
                    // Асинхронне підключення до сервера
                    await client.ConnectAsync(server, port);

                    NetworkStream stream = client.GetStream();
                    byte[] data = Encoding.UTF8.GetBytes(filePath);

                    // Надсилаємо шлях до файлу
                    await stream.WriteAsync(data, 0, data.Length);

                    // Приймаємо відповідь
                    byte[] buffer = new byte[4096];
                    int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);

                    string fileContent = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                    // Виводимо вміст файлу у текстове поле
                    txtFileContent.Text = fileContent;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка: {ex.Message}");
            }
        }
    }
}
