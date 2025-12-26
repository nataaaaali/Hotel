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
    public partial class Client : Form
    {
        private int client_ID;
        string connectionString = @"Data Source=.\SQLEXPRESS1;Initial Catalog=Гостиница;Integrated Security=True;TrustServerCertificate=True";
        DataTable roomsTable = new DataTable();
        public Client(int id_client)
        {
            InitializeComponent();
            client_ID = id_client;
            tabControl1.SelectedIndexChanged += TabControl1_SelectedIndexChanged;
        }
        private void Exit()
        {
            DialogResult result = MessageBox.Show("Вы уверены, что хотите выйти из программы?", "Подтверждение выхода", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Auth authorization = new Auth();
                authorization.Show();
                authorization.FormClosed += (s, args) => this.Close();
                this.Hide();
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Exit();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            Exit();
        }
        private void button4_Click(object sender, EventArgs e)
        {
            Exit();
        }
        private void button5_Click(object sender, EventArgs e)
        {
            Exit();
        }
        private void button6_Click(object sender, EventArgs e)
        {
            Exit();
        }
        private void TabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedTab == tabPage2)
            {
                LoadClientData();
            }
            else if (tabControl1.SelectedTab == tabPage3)
            {
                LoadClientBookings();
            }
        }
        private void LoadClientData() //получение данных для отображения
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand(@"SELECT Фамилия, Имя, Отчество, Серия_паспорта, Номер_паспорта, Номер_телефона FROM dbo.Клиенты WHERE ID_клиента = @id", connection);
                cmd.Parameters.AddWithValue("@id", client_ID);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    lastnameProf.Text = reader["Фамилия"].ToString();
                    nameProf.Text = reader["Имя"].ToString();
                    middlenameProf.Text = reader["Отчество"].ToString();
                    pasportseriaProf.Text = reader["Серия_паспорта"].ToString();
                    pasportnumberProf.Text = reader["Номер_паспорта"].ToString();
                    phonenumberProf.Text = reader["Номер_телефона"].ToString();
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Regex nameRegex = new Regex(@"^[A-Za-zА-Яа-яЁё]{1,30}$");
            string Lastname = lastnameProf.Text;
            string Name = nameProf.Text;
            string Middlename = middlenameProf.Text;
            string Passportdata1 = pasportseriaProf.Text.Trim();
            string Passportdata2 = pasportnumberProf.Text.Trim();
            string Phonenumber = phonenumberProf.Text;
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
            if (string.IsNullOrWhiteSpace(Phonenumber))
            {
                MessageBox.Show("Введите номер телефона!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!Regex.IsMatch(Phonenumber, @"^\d{11}$") || !long.TryParse(Phonenumber, out long phone) || phone <= 79000000000)
            {
                MessageBox.Show("Номер телефона должен содержать ровно 11 цифр и быть больше 70000000000!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand getCurrentPassportCmd = new SqlCommand("SELECT Серия_паспорта, Номер_паспорта FROM dbo.Клиенты WHERE ID_клиента = @id", connection);
                getCurrentPassportCmd.Parameters.AddWithValue("@id", client_ID);
                string currentSeries = "";
                string currentNumber = "";
                using (SqlDataReader reader = getCurrentPassportCmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        currentSeries = reader["Серия_паспорта"].ToString();
                        currentNumber = reader["Номер_паспорта"].ToString();
                    }
                }
                bool passportChanged = (currentSeries != Passportdata1 || currentNumber != Passportdata2); //проверка, изменились ли паспортные данные
                if (passportChanged) //если изменились, то не заняты ли они другим пользователем
                {
                    SqlCommand checkPassportCmd = new SqlCommand("SELECT COUNT(*) FROM dbo.Клиенты WHERE Номер_паспорта = @passportnumber AND ID_клиента != @id", connection);
                    checkPassportCmd.Parameters.AddWithValue("@passportnumber", Passportdata2);
                    checkPassportCmd.Parameters.AddWithValue("@id", client_ID);
                    int existingPassports = (int)checkPassportCmd.ExecuteScalar();
                    if (existingPassports > 0)
                    {
                        MessageBox.Show("Пользователь с такими паспортными данными уже зарегистрирован!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                //обновление данных
                SqlCommand updateCmd = new SqlCommand(@"UPDATE dbo.Клиенты SET Фамилия = @lastname, Имя = @name, Отчество = @middlename, Серия_паспорта = @passportseries, Номер_паспорта = @passportnumber, Номер_телефона = @phone WHERE ID_клиента = @id", connection);
                updateCmd.Parameters.AddWithValue("@lastname", Lastname);
                updateCmd.Parameters.AddWithValue("@name", Name);
                updateCmd.Parameters.AddWithValue("@middlename", string.IsNullOrWhiteSpace(Middlename) ? (object)DBNull.Value : Middlename);
                updateCmd.Parameters.AddWithValue("@passportseries", Passportdata1);
                updateCmd.Parameters.AddWithValue("@passportnumber", Passportdata2);
                updateCmd.Parameters.AddWithValue("@phone", Phonenumber);
                updateCmd.Parameters.AddWithValue("@id", client_ID);
                int rowsAffected = updateCmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Данные успешно обновлены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadClientData(); //отображение новых данных в профиле
                }
                else
                {
                    MessageBox.Show("Не удалось обновить данные!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LoadClientBookings()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"SELECT Б.ID_гостиничного_номера, Н.Категория, Н.Вместительность, Б.Статус_оплаты, Б.Дата_заселения, Б.Дата_выселения, Б.Предпочтения_клиента FROM Бронирование Б JOIN Гостиничные_номера Н ON Б.ID_гостиничного_номера = Н.ID_гостиничного_номера WHERE Б.ID_клиента = @id";
                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                adapter.SelectCommand.Parameters.AddWithValue("@id", client_ID);
                DataTable table = new DataTable();
                adapter.Fill(table);
                if (table.Rows.Count == 0)
                {
                    dataGridView1.Visible = false;
                    labelNoBookings.Visible = true;
                }
                else
                {
                    dataGridView1.DataSource = table;
                    dataGridView1.Visible = true;
                    labelNoBookings.Visible = false;
                }
            }
        }
        private void Client_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "гостиницаDataSet2.Гостиничные_номера". При необходимости она может быть перемещена или удалена.
            this.гостиничные_номераTableAdapter1.Fill(this.гостиницаDataSet2.Гостиничные_номера);
            LoadRooms();
        }

        private void bindingNavigator1_RefreshItems(object sender, EventArgs e)
        {

        }

        private void toolStripDropDownButton1_Click(object sender, EventArgs e)
        {
        }

        private void tabPage4_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            List<string> filters = new List<string>();
            List<SqlParameter> parameters = new List<SqlParameter>();
            if (!string.IsNullOrWhiteSpace(textBox1.Text)) // Проверка стоимости(должно быть числом, если введено)
            {
                if (decimal.TryParse(textBox1.Text, out decimal price))
                {
                    filters.Add("Стоимость = @price");
                    parameters.Add(new SqlParameter("@price", price));
                }
                else
                {
                    MessageBox.Show("Стоимость должна быть числом!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            if (!string.IsNullOrWhiteSpace(comboBoxstatus.Text))// Фильтр по статусу (если выбран)
            {
                filters.Add("Статус = @status");
                parameters.Add(new SqlParameter("@status", comboBoxstatus.Text));
            }
            if (!string.IsNullOrWhiteSpace(comboBoxcategory.Text)) // Фильтр по категории (если выбрана)
            {
                filters.Add("Категория = @category");
                parameters.Add(new SqlParameter("@category", comboBoxcategory.Text));
            }
            if (!string.IsNullOrWhiteSpace(comboBoxcapacity.Text)) // Фильтр по вместительности (если выбрана)
            {
                if (int.TryParse(comboBoxcapacity.Text, out int capacity))
                {
                    filters.Add("Вместительность = @capacity");
                    parameters.Add(new SqlParameter("@capacity", capacity));
                }
            }
            string whereClause = filters.Count > 0 ? string.Join(" AND ", filters) : "";
            LoadRooms(whereClause, parameters);
        }
        private void LoadRooms(string filter = "", List<SqlParameter> parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"SELECT ID_гостиничного_номера, Стоимость, Статус, Категория, Вместительность FROM dbo.Гостиничные_номера";

                if (!string.IsNullOrEmpty(filter)) //если есть фильтры
                {
                    sql += " WHERE " + filter;
                }
                SqlCommand cmd = new SqlCommand(sql, conn);
                if (parameters != null && parameters.Count > 0) //добавление параметров, если они есть
                {
                    foreach (var param in parameters)
                    {
                        cmd.Parameters.Add(param);
                    }
                }

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                roomsTable.Clear();

                try
                {
                    adapter.Fill(roomsTable);
                    if (roomsTable.Rows.Count == 0)
                    {
                        Гостиничные_номераGridView2.DataSource = null;
                        MessageBox.Show("По заданным параметрам номера не найдены","Результат поиска", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        Гостиничные_номераGridView2.DataSource = roomsTable;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            comboBoxstatus.SelectedIndex = -1;
            comboBoxcategory.SelectedIndex = -1;
            comboBoxcapacity.SelectedIndex = -1;
            LoadRooms();
        }
    }
}