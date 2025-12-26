using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hotel
{
    public partial class Registrations : Form
    {
        private string connectionString = @"Data Source=.\SQLEXPRESS1;Initial Catalog=Гостиница;Integrated Security=True;TrustServerCertificate=True";
        public Registrations()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Regex nameRegex = new Regex(@"^[A-Za-zА-Яа-яЁё]{1,30}$");
            string Lastname = lastname.Text;
            string Name = name.Text;
            string Middlename = middlename.Text;
            string Passportdata1 = passportseria.Text.Trim();
            string Passportdata2 = passportnumber.Text.Trim();

            if (string.IsNullOrWhiteSpace(Lastname))
            {
                MessageBox.Show("Фамилия не может быть пустой!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!nameRegex.IsMatch(Lastname))
            {
                MessageBox.Show("Фамилия: только русские или английские буквы, до 30 символов", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(Name))
            {
                MessageBox.Show("Имя не может быть пустым!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!nameRegex.IsMatch(Name))
            {
                MessageBox.Show("Имя: только русские или английские буквы, до 30 символов", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!string.IsNullOrWhiteSpace(Middlename))
            {
                if (!nameRegex.IsMatch(Middlename))
                {
                    MessageBox.Show("Отчество: только русские или английские буквы, до 30 символов", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            if (string.IsNullOrWhiteSpace(Passportdata1) || Passportdata1.Length != 4)
            {
                MessageBox.Show("Серия паспорта должна содержать 4 символа!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(Passportdata2) || Passportdata2.Length != 6)
            {
                MessageBox.Show("Номер паспорта должен содержать 6 символов!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int clientId;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand checkPassportCmd = new SqlCommand("SELECT COUNT(*) FROM dbo.Клиенты WHERE Номер_паспорта = @passportnumber", connection);
                checkPassportCmd.Parameters.AddWithValue("@passportnumber", Passportdata2);
                int existingPassports = (int)checkPassportCmd.ExecuteScalar();
                if (existingPassports > 0)
                {
                    MessageBox.Show("Пользователь с такими паспортными данными уже зарегистрирован!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                SqlCommand getIdCmd = new SqlCommand("SELECT ISNULL(MAX(ID_клиента), 0) + 1 FROM dbo.Клиенты", connection);
                clientId = (int)getIdCmd.ExecuteScalar();

                // Сохранение данных клиента
                SqlCommand insertClientCmd = new SqlCommand("INSERT INTO dbo.Клиенты (ID_клиента, Фамилия, Имя, Отчество, Серия_паспорта, Номер_паспорта)" + "VALUES (@id, @lastname, @name, @middlename, @passportseria, @passportnumber)", connection);
                insertClientCmd.Parameters.AddWithValue("@id", clientId);
                insertClientCmd.Parameters.AddWithValue("@lastname", Lastname);
                insertClientCmd.Parameters.AddWithValue("@name", Name);
                insertClientCmd.Parameters.AddWithValue("@middlename", string.IsNullOrWhiteSpace(Middlename) ? (object)DBNull.Value : Middlename);
                insertClientCmd.Parameters.AddWithValue("@passportseria", Passportdata1);
                insertClientCmd.Parameters.AddWithValue("@passportnumber", Passportdata2);
                insertClientCmd.ExecuteNonQuery();
            }

            Registrations1 registrations1 = new Registrations1(clientId);
            registrations1.Show();
            registrations1.FormClosed += (s, args) => this.Close();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Auth authorization = new Auth();
            authorization.Show();
            authorization.FormClosed += (s, args) => this.Close();
            this.Hide();
        }
    }
}
