using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hotel
{
    public partial class Registrations1 : Form
    {
        private string connectionString = @"Data Source=.\SQLEXPRESS1;Initial Catalog=Гостиница;Integrated Security=True;TrustServerCertificate=True";
        private string connectionString1 = @"Data Source=.\SQLEXPRESS1;Initial Catalog=Данные_входа;Integrated Security=True;TrustServerCertificate=True";
        private int _clientId;
        public Registrations1(int clientId)
        {
            InitializeComponent();
            _clientId = clientId;
        }
        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                    builder.Append(b.ToString("x2"));
                return builder.ToString();
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string Phonenumber = phonenumber.Text;
            string Loginregistr = loginregistr.Text;
            string Passwordregistr = passwordregistr.Text;
            string Passwordregistr1 = passwordregistr1.Text;
            if (string.IsNullOrWhiteSpace(Phonenumber))
            {
                MessageBox.Show("Введите номер телефона!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!long.TryParse(Phonenumber, out long phone) || phone <= 70000000000)
            {
                MessageBox.Show("Номер телефона должен быть больше 70000000000!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(Loginregistr))
            {
                MessageBox.Show("Введите логин!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(Passwordregistr) || string.IsNullOrWhiteSpace(Passwordregistr1))
            {
                MessageBox.Show("Введите пароль и подтверждение пароля!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (Passwordregistr != Passwordregistr1)
            {
                MessageBox.Show("Пароли не совпадают!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!checkBox1.Checked)
            {
                MessageBox.Show("Необходимо принять согласие на обработку персональных данных", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string hashedPassword = HashPassword(Passwordregistr1);
            using (SqlConnection connection1 = new SqlConnection(connectionString1)) //cохранение логина и пароля в базе "Данные_входа"
            {
                connection1.Open();
                SqlCommand checkLoginCmd = new SqlCommand("SELECT COUNT(*) FROM dbo.Вход_клиенты WHERE Логин = @login", connection1);
                checkLoginCmd.Parameters.AddWithValue("@login", Loginregistr);
                int existingLogins = (int)checkLoginCmd.ExecuteScalar();
                if (existingLogins > 0)
                {
                    MessageBox.Show("Этот логин уже занят! Выберите другой логин!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                SqlCommand insertLoginCmd = new SqlCommand("INSERT INTO dbo.Вход_клиенты (ID_клиента_вход, Логин, Пароль, Роль) VALUES (@id, @login, @password, @role)", connection1);
                insertLoginCmd.Parameters.AddWithValue("@id", _clientId);
                insertLoginCmd.Parameters.AddWithValue("@login", Loginregistr);
                insertLoginCmd.Parameters.AddWithValue("@password", hashedPassword);
                insertLoginCmd.Parameters.AddWithValue("@role", "Клиент");
                insertLoginCmd.ExecuteNonQuery();
            }

            using (SqlConnection connection = new SqlConnection(connectionString)) //cохранение номера телефона в базе "Гостиница"
            {
                connection.Open();
                SqlCommand checkPhoneCmd = new SqlCommand("SELECT COUNT(*) FROM dbo.Клиенты WHERE Номер_телефона = @phonenumber", connection); //проверка существования номера телефона
                checkPhoneCmd.Parameters.AddWithValue("@phonenumber", Phonenumber);

                int existingPhones = (int)checkPhoneCmd.ExecuteScalar();
                if (existingPhones > 0)
                {
                    MessageBox.Show("Этот номер телефона уже зарегистрирован!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                SqlCommand updateClientCmd = new SqlCommand(@"UPDATE dbo.Клиенты SET Номер_телефона = @phone WHERE ID_клиента = @id", connection);
                updateClientCmd.Parameters.AddWithValue("@phone", Phonenumber);
                updateClientCmd.Parameters.AddWithValue("@id", _clientId);
                updateClientCmd.ExecuteNonQuery();
            }
            int id_client = Convert.ToInt32(_clientId);
            MessageBox.Show("Регистрация выполнена успешно!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Client clientForm = new Client(id_client);
            clientForm.Show();
            clientForm.FormClosed += (s, args) => this.Close();
            this.Hide();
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
