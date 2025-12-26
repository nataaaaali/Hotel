using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hotel
{
    public partial class Auth : Form
    {
        public Auth()
        {
            InitializeComponent();
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string login1 = login.Text;
            string password1 = password.Text;
            string connectionString = @"Data Source=.\SQLEXPRESS1;Initial Catalog=Данные_входа;Integrated Security=True;TrustServerCertificate = True";
            if (string.IsNullOrWhiteSpace(login1))
            {
                MessageBox.Show("Введите логин!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(password1))
            {
                MessageBox.Show("Введите пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string hashedPassword = HashPassword(password1);
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                SqlCommand cmdAdmin = new SqlCommand("SELECT ID_администратора_вход FROM dbo.Вход_администраторы WHERE Логин=@login AND Пароль=@password", connection);
                cmdAdmin.Parameters.AddWithValue("@login", login1);
                cmdAdmin.Parameters.AddWithValue("@password", hashedPassword);
                object ID_admin = cmdAdmin.ExecuteScalar();

                SqlCommand cmdClient = new SqlCommand("SELECT ID_клиента_вход FROM dbo.Вход_клиенты WHERE Логин=@login AND Пароль=@password", connection);
                cmdClient.Parameters.AddWithValue("@login", login1);
                cmdClient.Parameters.AddWithValue("@password", hashedPassword);
                object ID_client = cmdClient.ExecuteScalar();

                if (ID_admin != null && Convert.ToInt32(ID_admin) > 0)
                {
                    int id_admin = Convert.ToInt32(ID_admin);
                    MessageBox.Show("Авторизация выполнена успешно!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Admin adminForm = new Admin(id_admin);
                    adminForm.Show();
                    adminForm.FormClosed += (s, args) => this.Close();
                    this.Hide();
                }
                else if (ID_client != null)
                {
                    int id_client = Convert.ToInt32(ID_client);
                    MessageBox.Show("Авторизация выполнена успешно!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Client clientForm = new Client(id_client);
                    clientForm.Show();
                    clientForm.FormClosed += (s, args) => this.Close();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            Registrations registrations = new Registrations();
            registrations.Show();
            registrations.FormClosed += (s, args) => this.Close();
            this.Hide();
        }
    }
}
