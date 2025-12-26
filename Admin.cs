using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Hotel
{
    public partial class Admin : Form
    {
        private int admin_ID;
        string connectionString = @"Data Source=.\SQLEXPRESS1;Initial Catalog=Гостиница;Integrated Security=True;TrustServerCertificate=True";
        DataTable roomsTable = new DataTable();
        DataTable clientsTable = new DataTable();
        BindingSource bookingsBS = new BindingSource();
        BindingSource roomsBS = new BindingSource();
        BindingSource clientsBS = new BindingSource();
        DataTable bookingsTable = new DataTable();
        Regex fioRegex = new Regex(@"^[А-Яа-яЁёA-Za-z]+$");
        Regex passportSeriesRegex = new Regex(@"^\d{4}$");
        Regex passportNumberRegex = new Regex(@"^\d{6}$");
        public Admin(int id_admin)
        {
            InitializeComponent();
            admin_ID = id_admin;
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

        private void button2_Click(object sender, EventArgs e)
        {
            Exit();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Exit();
        }
        private void TabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedTab == tabPage2)
            {
                LoadAdminData();
            }
            else if (tabControl1.SelectedTab == tabPage3)
            {
                LoadRooms();
            }
            else if (tabControl1.SelectedTab == tabPage4)
            {
                LoadClients();
            }
            else if (tabControl1.SelectedTab == tabPage5) // вкладка бронирования
            {
                LoadBookings();
            }
        }
        private void LoadAdminData() //получение данных для отображения
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand(@"SELECT Фамилия, Имя, Отчество, Должность FROM dbo.Администраторы WHERE ID_администратора = @id", connection);
                cmd.Parameters.AddWithValue("@id", admin_ID);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    lastnameAdmin.Text = reader["Фамилия"].ToString();
                    nameAdmin.Text = reader["Имя"].ToString();
                    middlenameAdmin.Text = reader["Отчество"].ToString();
                    postAdmin.Text = reader["Должность"].ToString();
                }
            }
        }

        private void LoadClients(string filter = "", List<SqlParameter> parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"SELECT ID_клиента, Фамилия, Имя, Отчество, Серия_паспорта, Номер_паспорта, Номер_телефона FROM dbo.Клиенты";
                if (!string.IsNullOrEmpty(filter))
                    sql += " WHERE " + filter;

                SqlCommand cmd = new SqlCommand(sql, conn);

                if (parameters != null && parameters.Count > 0)
                {
                    foreach (var param in parameters)
                        cmd.Parameters.Add(param);
                }

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                clientsTable.Clear();
                adapter.Fill(clientsTable);
                clientsBS.DataSource = clientsTable;
                dataGridView2.DataSource = clientsBS;

                if (clientsTable.Rows.Count == 0 && !string.IsNullOrEmpty(filter))
                {
                    MessageBox.Show("По заданным параметрам клиенты не найдены", "Результат поиска", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Данная программа предназначена для процесса снятия (оформления бронирования) гостиничных номеров." + "\r\n\r\nВ системе могут работать только авторизованные сотрудники гостиницы. " +
                "\r\nДля доступа ваши данные должны быть внесены в базу данных. \r\nДля регистрации обратитесь к системному администратору.", "Справочная информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void LoadRooms(string filter = "", List<SqlParameter> parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"SELECT ID_гостиничного_номера, Стоимость, Статус, Категория, Вместительность FROM dbo.Гостиничные_номера";
                if (!string.IsNullOrEmpty(filter))
                    sql += " WHERE " + filter;

                SqlCommand cmd = new SqlCommand(sql, conn);
                if (parameters != null && parameters.Count > 0)
                {
                    foreach (var param in parameters)
                    {
                        cmd.Parameters.Add(param);
                    }
                }

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                roomsTable.Clear();
                adapter.Fill(roomsTable);
                roomsBS.DataSource = roomsTable;
                dataGridView1.DataSource = roomsBS;
                if (roomsTable.Rows.Count == 0 && !string.IsNullOrEmpty(filter))
                {
                    MessageBox.Show("По заданным параметрам номера не найдены", "Результат поиска", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void Admin_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "гостиницаDataSet5.Бронирование". При необходимости она может быть перемещена или удалена.
            this.бронированиеTableAdapter.Fill(this.гостиницаDataSet5.Бронирование);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "гостиницаDataSet4.Клиенты". При необходимости она может быть перемещена или удалена.
            this.клиентыTableAdapter.Fill(this.гостиницаDataSet4.Клиенты);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "гостиницаDataSet3.Гостиничные_номера". При необходимости она может быть перемещена или удалена.
            this.гостиничные_номераTableAdapter.Fill(this.гостиницаDataSet3.Гостиничные_номера);
            bindingNavigator1.BindingSource = roomsBS;
            bindingNavigator2.BindingSource = clientsBS;
            bindingNavigator3.BindingSource = bookingsBS;
            dateTimePicker1.Checked = false;
            dateTimePicker2.Checked = false;

        }
        private void ClearRoomFields()
        {
            IDhotelroom.Clear();
            cost.Clear();
            statusroom.SelectedIndex = -1;
            category.SelectedIndex = -1;
            capacity.SelectedIndex = -1;
        }
        private void toolStripLabel1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(IDhotelroom.Text))//проверка ID номера
            {
                MessageBox.Show("Укажите ID гостиничного номера", "Ошибка",MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(IDhotelroom.Text, out int roomId) || roomId <= 0)
            {
                MessageBox.Show("Некорректный ID гостиничного номера. Должно быть положительное число.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(cost.Text)) //проверка стоимости
            {
                MessageBox.Show("Укажите стоимость", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!decimal.TryParse(cost.Text, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out decimal price) || price <= 0)
            {
                MessageBox.Show("Стоимость должна быть положительным числом","Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!statusroom.Items.Contains(statusroom.Text))//проверка статуса
            {
                MessageBox.Show("Выберите статус из списка", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!category.Items.Contains(category.Text)) //проверка категории
            {
                MessageBox.Show("Выберите категорию из списка", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(capacity.Text)) //проверка вместительности
            {
                MessageBox.Show("Укажите вместительность", "Ошибка",MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(capacity.Text, out int cap) || cap < 1 || cap > 5)
            {
                MessageBox.Show("Вместительность должна быть от 1 до 5","Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM dbo.Гостиничные_номера WHERE ID_гостиничного_номера = @id",connection);
                    checkCmd.Parameters.AddWithValue("@id", roomId);
                    int exists = (int)checkCmd.ExecuteScalar();

                    if (exists == 0)
                    {
                        MessageBox.Show($"Номер с ID {roomId} не найден!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    //обновление данных
                    SqlCommand cmd = new SqlCommand(@"UPDATE dbo.Гостиничные_номера SET Стоимость = @price, Статус = @status, Категория = @category,Вместительность = @capacity WHERE ID_гостиничного_номера = @id", connection);
                    cmd.Parameters.AddWithValue("@id", roomId);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.Parameters.AddWithValue("@status", statusroom.Text);
                    cmd.Parameters.AddWithValue("@category", category.Text);
                    cmd.Parameters.AddWithValue("@capacity", cap);
                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("Изменения сохранены!", "Успех",MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearRoomFields();
                        LoadRooms();
                    }
                    else
                    {
                        MessageBox.Show("Не удалось сохранить изменения!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void button3_Click(object sender, EventArgs e) //для фильтрации и поиска
        {
            List<string> filters = new List<string>();
            List<SqlParameter> parameters = new List<SqlParameter>();

            if (!string.IsNullOrWhiteSpace(IDhotelroom.Text))
            {
                if (int.TryParse(IDhotelroom.Text, out int roomId))
                {
                    filters.Add("ID_гостиничного_номера = @roomId");
                    parameters.Add(new SqlParameter("@roomId", roomId));
                }
                else
                {
                    MessageBox.Show("ID номера должен быть числом!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            if (!string.IsNullOrWhiteSpace(cost.Text))
            {
                if (decimal.TryParse(cost.Text, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal price))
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
            if (!string.IsNullOrWhiteSpace(statusroom.Text))
            {
                filters.Add("Статус = @status");
                parameters.Add(new SqlParameter("@status", statusroom.Text));
            }
            if (!string.IsNullOrWhiteSpace(category.Text))
            {
                filters.Add("Категория = @category");
                parameters.Add(new SqlParameter("@category", category.Text));
            }
            if (!string.IsNullOrWhiteSpace(capacity.Text))
            {
                if (int.TryParse(capacity.Text, out int cap))
                {
                    filters.Add("Вместительность = @capacity");
                    parameters.Add(new SqlParameter("@capacity", cap));
                }
                else
                {
                    MessageBox.Show("Вместительность должна быть числом!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            string where = filters.Count > 0 ? string.Join(" AND ", filters) : "";
            LoadRooms(where, parameters);
        }
        private void button5_Click(object sender, EventArgs e)
        {
            ClearRoomFields();
            LoadRooms();
        }
        private void button4_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Для изменения информации о гостиничных номерах, необходимо заполнить все данные.", "Справочная информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void button6_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Для добавления записи о новом клменте нужно заполнить поля, кроме ID клиента, так как он генерируется сам. Для изменения, удаления информации о клиентах, необходимо заполнить все поля. " +
                "Поле 'Отчество' может оставаться незаполненым.", "Справочная информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
        private void cost_TextChanged(object sender, EventArgs e)
        {

        }
        private void IDhotelroom_TextChanged(object sender, EventArgs e)
        {

        }
        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }
        private void statusroom_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void ClearClientFields()
        {
            IDclient.Clear();
            lastname1.Clear();
            name1.Clear();
            middlename1.Clear();
            passportseria1.Clear();
            passportnumber1.Clear();
            phonenumber1.Clear();
        }
        private bool ValidateClientFields(out long phone)
        {
            phone = 0;
                // Проверка обязательных полей
             if (string.IsNullOrWhiteSpace(lastname1.Text) || string.IsNullOrWhiteSpace(name1.Text) || string.IsNullOrWhiteSpace(middlename1.Text) ||string.IsNullOrWhiteSpace(passportseria1.Text) ||string.IsNullOrWhiteSpace(passportnumber1.Text) || string.IsNullOrWhiteSpace(phonenumber1.Text))
            {
                MessageBox.Show("Заполните все обязательные поля (*)!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (!fioRegex.IsMatch(lastname1.Text) || !fioRegex.IsMatch(name1.Text) || !fioRegex.IsMatch(middlename1.Text))// ФИО — только буквы
            {
                MessageBox.Show("Фамилия, имя и отчество должны содержать только русские или английские буквы", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (!passportSeriesRegex.IsMatch(passportseria1.Text) || !passportNumberRegex.IsMatch(passportnumber1.Text)) // Проверка паспорта
            {
                MessageBox.Show("Серия паспорта должна содержать 4 цифры, номер — 6 цифр", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (!Regex.IsMatch(phonenumber1.Text, @"^\d{11}$") || !long.TryParse(phonenumber1.Text, out phone) || phone <= 70000000000) // Проверка телефона
            {
                MessageBox.Show("Номер телефона должен содержать ровно 11 цифр и быть больше 70000000000", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }
        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            if (!ValidateClientFields(out long phone))
                return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand checkPassport = new SqlCommand( @"SELECT COUNT(*) FROM dbo.Клиенты WHERE Серия_паспорта = @series AND Номер_паспорта = @number", conn);
                    checkPassport.Parameters.AddWithValue("@series", passportseria1.Text);
                    checkPassport.Parameters.AddWithValue("@number", passportnumber1.Text);

                    int exists = (int)checkPassport.ExecuteScalar();
                    if (exists > 0)
                    {
                        MessageBox.Show("Клиент с такими паспортными данными уже существует!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    SqlCommand getMaxId = new SqlCommand("SELECT ISNULL(MAX(ID_клиента), 0) + 1 FROM dbo.Клиенты", conn);
                    int newClientId = (int)getMaxId.ExecuteScalar();

                    SqlCommand insertCmd = new SqlCommand(@"INSERT INTO dbo.Клиенты (ID_клиента, Фамилия, Имя, Отчество, Серия_паспорта, Номер_паспорта, Номер_телефона) VALUES (@id, @lastname, @firstname, @middlename, @series, @number, @phone)", conn);
                    insertCmd.Parameters.AddWithValue("@id", newClientId);
                    insertCmd.Parameters.AddWithValue("@lastname", lastname1.Text);
                    insertCmd.Parameters.AddWithValue("@firstname", name1.Text);
                    insertCmd.Parameters.AddWithValue("@middlename", middlename1.Text);
                    insertCmd.Parameters.AddWithValue("@series", passportseria1.Text);
                    insertCmd.Parameters.AddWithValue("@number", passportnumber1.Text);
                    insertCmd.Parameters.AddWithValue("@phone", phone);
                    insertCmd.ExecuteNonQuery();
                    MessageBox.Show("Клиент успешно добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearClientFields();
                    LoadClients();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении клиента:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(IDclient.Text))
            {
                MessageBox.Show("Для удаления клиента необходимо указать ID клиента!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(IDclient.Text, out int clientIdToDelete) || clientIdToDelete <= 0)
            {
                MessageBox.Show("ID клиента должно быть положительным числом!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult result = MessageBox.Show("Вы действительно хотите удалить этого клиента?","Подтверждение удаления",MessageBoxButtons.YesNo,MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand checkCmd = new SqlCommand(  @"SELECT COUNT(*) FROM dbo.Клиенты WHERE ID_клиента = @id", conn);
                    checkCmd.Parameters.AddWithValue("@id", clientIdToDelete);
                    int exists = (int)checkCmd.ExecuteScalar();
                    if (exists == 0)
                    {
                        MessageBox.Show("Клиент с указанным ID не найден!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    SqlCommand deleteCmd = new SqlCommand("DELETE FROM dbo.Клиенты WHERE ID_клиента = @id",conn);
                    deleteCmd.Parameters.AddWithValue("@id", clientIdToDelete);

                    int rows = deleteCmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        MessageBox.Show("Клиент успешно удалён", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearClientFields();
                        LoadClients();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении клиента", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(IDclient.Text))
            {
                MessageBox.Show("Для изменения данных необходимо указать ID клиента!",  "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(IDclient.Text, out int clientIdToUpdate) || clientIdToUpdate <= 0)
            {
                MessageBox.Show("ID клиента должно быть положительным числом!","Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!ValidateClientFields(out long phone))
                return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand checkCmd = new SqlCommand(@"SELECT COUNT(*) FROM dbo.Клиенты WHERE ID_клиента = @id", conn);
                    checkCmd.Parameters.AddWithValue("@id", clientIdToUpdate);

                    int exists = (int)checkCmd.ExecuteScalar();
                    if (exists == 0)
                    {
                        MessageBox.Show("Клиент с указанным ID не найден!","Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // не используется ли этот паспорт другим клиентом
                    SqlCommand checkPassportCmd = new SqlCommand( @"SELECT COUNT(*) FROM dbo.Клиенты  WHERE Серия_паспорта = @series AND Номер_паспорта = @number AND ID_клиента != @id", conn);
                    checkPassportCmd.Parameters.AddWithValue("@series", passportseria1.Text);
                    checkPassportCmd.Parameters.AddWithValue("@number", passportnumber1.Text);
                    checkPassportCmd.Parameters.AddWithValue("@id", clientIdToUpdate);

                    int passportUsedByOther = (int)checkPassportCmd.ExecuteScalar();
                    if (passportUsedByOther > 0)
                    {
                        MessageBox.Show("Паспортные данные уже используются другим клиентом!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Обновление данных клиента
                    SqlCommand updateCmd = new SqlCommand(@"UPDATE dbo.Клиенты SET Фамилия = @lastname, Имя = @firstname, Отчество = @middlename, Серия_паспорта = @series, Номер_паспорта = @number, Номер_телефона = @phone WHERE ID_клиента = @id",conn);
                    updateCmd.Parameters.AddWithValue("@id", clientIdToUpdate);
                    updateCmd.Parameters.AddWithValue("@lastname", lastname1.Text);
                    updateCmd.Parameters.AddWithValue("@firstname", name1.Text);
                    updateCmd.Parameters.AddWithValue("@middlename",string.IsNullOrWhiteSpace(middlename1.Text) ? (object)DBNull.Value : middlename1.Text);
                    updateCmd.Parameters.AddWithValue("@series", passportseria1.Text);
                    updateCmd.Parameters.AddWithValue("@number", passportnumber1.Text);
                    updateCmd.Parameters.AddWithValue("@phone", phone);
                    int rows = updateCmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("Данные клиента успешно обновлены!", "Успех",MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearClientFields();
                        LoadClients();
                    }
                    else
                    {
                        MessageBox.Show("Не удалось обновить данные клиента", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении данных клиента", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            ClearClientFields();
            LoadClients();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            List<string> filters = new List<string>();
            List<SqlParameter> parameters = new List<SqlParameter>();

            // Проверяем каждое поле, если оно не пустое — добавляем фильтр
            if (!string.IsNullOrWhiteSpace(IDclient.Text))
            {
                if (int.TryParse(IDclient.Text, out int clientId))
                {
                    filters.Add("ID_клиента = @clientId");
                    parameters.Add(new SqlParameter("@clientId", clientId));
                }
                else
                {
                    MessageBox.Show("ID клиента должен быть числом!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            if (!string.IsNullOrWhiteSpace(lastname1.Text))
            {
                filters.Add("Фамилия LIKE @lastname");
                parameters.Add(new SqlParameter("@lastname", "%" + lastname1.Text + "%"));
            }

            if (!string.IsNullOrWhiteSpace(name1.Text))
            {
                filters.Add("Имя LIKE @firstname");
                parameters.Add(new SqlParameter("@firstname", "%" + name1.Text + "%"));
            }

            if (!string.IsNullOrWhiteSpace(middlename1.Text))
            {
                filters.Add("Отчество LIKE @middlename");
                parameters.Add(new SqlParameter("@middlename", "%" + middlename1.Text + "%"));
            }
            if (!string.IsNullOrWhiteSpace(passportseria1.Text))
            {
                filters.Add("Серия_паспорта = @series");
                parameters.Add(new SqlParameter("@series", passportseria1.Text));
            }
            if (!string.IsNullOrWhiteSpace(passportnumber1.Text))
            {
                filters.Add("Номер_паспорта = @number");
                parameters.Add(new SqlParameter("@number", passportnumber1.Text));
            }
            if (!string.IsNullOrWhiteSpace(phonenumber1.Text))
            {
                filters.Add("Номер_телефона = @phone");
                parameters.Add(new SqlParameter("@phone", phonenumber1.Text));
            }

            // Формируем WHERE условие
            string where = filters.Count > 0 ? string.Join(" AND ", filters) : "";

            // Загружаем клиентов с фильтром
            LoadClients(where, parameters);
        }
        private void LoadBookings()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"SELECT * FROM dbo.Бронирование WHERE ID_администратора = @adminId";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@adminId", admin_ID);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                bookingsTable.Clear();
                adapter.Fill(bookingsTable);
                bookingsBS.DataSource = bookingsTable;
                dataGridView3.DataSource = bookingsBS;
            }
        }

        private bool ValidateBookings (bool isNewBooking)
        {
            if (!int.TryParse(IDadmin1.Text, out int adminId) || !int.TryParse(IDclient1.Text, out int clientId) || !int.TryParse(IDhotelroom1.Text, out int roomId))
            {
                MessageBox.Show("ID администратора, клиента и гостиничного номера должны быть числами!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false; 
            }

            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите статус оплаты из списка!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (isNewBooking && dateTimePicker1.Value.Date < DateTime.Today)
            {
                MessageBox.Show("Дата заселения не может быть раньше сегодняшней", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (dateTimePicker2.Value.Date < dateTimePicker1.Value.Date)
            {
                MessageBox.Show("Дата выселения не может быть раньше даты заселения", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }
        private void ClearBookingFields()
        {
            IDreservation.Clear();
            IDadmin1.Clear();
            IDclient1.Clear();
            IDhotelroom1.Clear();
            comboBox1.SelectedIndex = -1;
            dateTimePicker1.Value = DateTime.Today;
            dateTimePicker2.Value = DateTime.Today;
            textBox1.Clear();
        }
        private void toolStripButton5_Click(object sender, EventArgs e)
        {
            if (!ValidateBookings(true))
            {
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand getIdCmd = new SqlCommand("SELECT ISNULL(MAX(ID_брони), 0) + 1 FROM dbo.Бронирование", conn);
                    int newBookingId = (int)getIdCmd.ExecuteScalar();
                    SqlCommand insertCmd = new SqlCommand(@"INSERT INTO dbo.Бронирование (ID_брони, ID_администратора, ID_клиента, ID_гостиничного_номера, Статус_оплаты, Дата_заселения, Дата_выселения, Предпочтения_клиента) VALUES (@id, @admin, @client, @room, @status, @in, @out, @prefs)", conn);
                    insertCmd.Parameters.AddWithValue("@id", newBookingId);
                    insertCmd.Parameters.AddWithValue("@admin", admin_ID);
                    insertCmd.Parameters.AddWithValue("@client", int.Parse(IDclient1.Text));
                    insertCmd.Parameters.AddWithValue("@room", int.Parse(IDhotelroom1.Text));
                    insertCmd.Parameters.AddWithValue("@status", comboBox1.Text);
                    insertCmd.Parameters.AddWithValue("@in", dateTimePicker1.Value.Date);
                    insertCmd.Parameters.AddWithValue("@out", dateTimePicker2.Value.Date);
                    if (string.IsNullOrWhiteSpace(textBox1.Text))
                    {
                        insertCmd.Parameters.AddWithValue("@prefs", DBNull.Value);
                    }
                    else
                    {
                        insertCmd.Parameters.AddWithValue("@prefs", textBox1.Text);
                    }
                    insertCmd.ExecuteNonQuery();

                    MessageBox.Show("Бронирование сохранено", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearBookingFields();
                    LoadBookings();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении:\n" + ex.Message);
            }

        }

        private void toolStripButton7_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(IDreservation.Text, out int bookingId))
            {
                MessageBox.Show("ID бронирования должн быть числом!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!ValidateBookings(false))
            {
                return;
            }
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Проверка существования бронирования
                    SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM dbo.Бронирование WHERE ID_брони = @id", conn);
                    checkCmd.Parameters.AddWithValue("@id", bookingId);
                    int exists = (int)checkCmd.ExecuteScalar();
                    if (exists == 0)
                    {
                        MessageBox.Show("Бронирование с таким ID не найдено!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Обновление данных бронирования
                    SqlCommand updateCmd = new SqlCommand(@"UPDATE dbo.Бронирование SET ID_администратора = @admin, ID_клиента = @client, ID_гостиничного_номера = @room, Статус_оплаты = @status, Дата_выселения = @outdate, Предпочтения_клиента = @prefs WHERE ID_брони = @id", conn);
                    updateCmd.Parameters.AddWithValue("@id", bookingId);
                    updateCmd.Parameters.AddWithValue("@admin", int.Parse(IDadmin1.Text));
                    updateCmd.Parameters.AddWithValue("@client", int.Parse(IDclient1.Text));
                    updateCmd.Parameters.AddWithValue("@room", int.Parse(IDhotelroom1.Text));
                    updateCmd.Parameters.AddWithValue("@status", comboBox1.Text);
                    updateCmd.Parameters.AddWithValue("@outdate", dateTimePicker2.Value.Date);
                    if (string.IsNullOrWhiteSpace(textBox1.Text))
                    {
                        updateCmd.Parameters.AddWithValue("@prefs", DBNull.Value);
                    }
                    else
                    {
                        updateCmd.Parameters.AddWithValue("@prefs", textBox1.Text);
                    }

                    int rows = updateCmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        MessageBox.Show("Бронирование успешно обновлено!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearBookingFields();
                        LoadBookings();
                    }
                    else
                    {
                        MessageBox.Show("Не удалось обновить бронирование", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при обновлении бронирования:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private bool ValidateBookingForDelete(out int bookingId)
        {
            bookingId = 0;
            if (string.IsNullOrWhiteSpace(IDreservation.Text) || string.IsNullOrWhiteSpace(IDadmin1.Text) ||string.IsNullOrWhiteSpace(IDclient1.Text) ||string.IsNullOrWhiteSpace(IDhotelroom1.Text) ||comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Для удаления бронирования необходимо заполнить все поля!","Ошибка",MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!int.TryParse(IDreservation.Text, out bookingId))
            {
                MessageBox.Show("ID бронирования должно быть числом!","Ошибка",MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void toolStripButton6_Click(object sender, EventArgs e)
        {
            if (!ValidateBookingForDelete(out int bookingId))
                return;
            DialogResult result = MessageBox.Show("Вы действительно хотите удалить это бронирование?","Подтверждение удаления", MessageBoxButtons.YesNo,MessageBoxIcon.Warning);
            if (result != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Проверяем существование бронирования
                    SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM dbo.Бронирование WHERE ID_брони = @id",conn);
                    checkCmd.Parameters.AddWithValue("@id", bookingId);
                    int exists = (int)checkCmd.ExecuteScalar();
                    if (exists == 0)
                    {
                        MessageBox.Show("Бронирование с таким ID не найдено!", "Ошибка", MessageBoxButtons.OK,MessageBoxIcon.Error);
                        return;
                    }
                    SqlCommand deleteCmd = new SqlCommand("DELETE FROM dbo.Бронирование WHERE ID_брони = @id", conn);
                    deleteCmd.Parameters.AddWithValue("@id", bookingId);
                    deleteCmd.ExecuteNonQuery();
                    MessageBox.Show("Бронирование успешно удалено!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearBookingFields();
                    LoadBookings();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при удалении бронирования:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK,MessageBoxIcon.Error);
            }

        }

        private void button12_Click(object sender, EventArgs e)
        {
            ClearBookingFields();
            dateTimePicker1.Checked = false;
            dateTimePicker2.Checked = false;
            LoadBookings();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Для добавления записи о новом бронировании нужно заполнить поля, кроме ID брони, так как он генерируется сам. Для изменения, удаления информации о бронированиях, необходимо заполнить все поля. " +
                "Поле 'Дата заселения' не заполняется при изменеии записи бронирования." + "Поле 'Предпочтения клиента' может оставаться незаполненым.", "Справочная информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button11_Click(object sender, EventArgs e)
        {
            List<string> filters = new List<string>();
            List<SqlParameter> parameters = new List<SqlParameter>();

            filters.Add("ID_администратора = @adminId");
            parameters.Add(new SqlParameter("@adminId", admin_ID));
            // Проверка каждого поля и добавление фильтров только если поле не пустое
            if (!string.IsNullOrWhiteSpace(IDreservation.Text) && int.TryParse(IDreservation.Text, out int bookingId))
            {
                filters.Add("ID_брони = @bookingId");
                parameters.Add(new SqlParameter("@bookingId", bookingId));
            }

            if (!string.IsNullOrWhiteSpace(IDclient1.Text) && int.TryParse(IDclient1.Text, out int clientId))
            {
                filters.Add("ID_клиента = @clientId");
                parameters.Add(new SqlParameter("@clientId", clientId));
            }

            if (!string.IsNullOrWhiteSpace(IDhotelroom1.Text) && int.TryParse(IDhotelroom1.Text, out int roomId))
            {
                filters.Add("ID_гостиничного_номера = @roomId");
                parameters.Add(new SqlParameter("@roomId", roomId));
            }

            if (comboBox1.SelectedIndex != -1)
            {
                filters.Add("Статус_оплаты = @status");
                parameters.Add(new SqlParameter("@status", comboBox1.Text));
            }
            if (dateTimePicker1.Checked)
            {
                filters.Add("Дата_заселения >= @checkInDate");
                parameters.Add(new SqlParameter("@checkInDate", dateTimePicker1.Value.Date));
            }

            if (dateTimePicker2.Checked)
            {
                filters.Add("Дата_выселения <= @checkOutDate");
                parameters.Add(new SqlParameter("@checkOutDate", dateTimePicker2.Value.Date));
            }

            string where = filters.Count > 0 ? "WHERE " + string.Join(" AND ", filters) : "";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT * FROM dbo.Бронирование " + where;
                SqlCommand cmd = new SqlCommand(sql, conn);

                foreach (var param in parameters)
                    cmd.Parameters.Add(param);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                bookingsTable.Clear();
                adapter.Fill(bookingsTable);
                bookingsBS.DataSource = bookingsTable;
                dataGridView3.DataSource = bookingsBS;

                if (bookingsTable.Rows.Count == 0 && filters.Count > 0)
                {
                    MessageBox.Show("По заданным параметрам бронирования не найдены", "Результат поиска", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}
