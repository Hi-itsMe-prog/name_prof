using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace WindowsFormsApp4
{
    public partial class Form2 : Form
    {
        private string connectionString = "server=localhost;database=db1;uid=m3400;pwd=ItsMySql22052008;";

        Label label1, label2;
        DataGridView dataGridView1;
        ListBox listBoxEvents;
        Button button1, refreshButton;

        public Form2()
        {
            InitializeComponent();
            CreateControls();
            LoadUsersData();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void CreateControls()
        {
            this.Size = new Size(900, 500); // Увеличиваем размер формы
            this.StartPosition = FormStartPosition.CenterScreen;

            button1 = new Button();
            button1.Text = "CRM";
            button1.Location = new Point(12, 122);
            button1.BackColor = Color.White;
            button1.Size = new Size(70, 52);

            
            refreshButton = new Button();
            refreshButton.Text = "Обновить";
            refreshButton.Location = new Point(12, 180); // Под кнопкой CRM
            refreshButton.Size = new Size(70, 30);
            refreshButton.BackColor = Color.White;
            refreshButton.Click += (s, e) => LoadUsersData();

            label1 = new Label();
            label1.BackColor = Color.White;
            label1.Text = "Абоненты";
            label1.Location = new Point(101, -1);
            label1.Size = new Size(507, 91);
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Font = new Font("Microsoft Sans Serif", 22f);

            label2 = new Label();
            label2.BackColor = Color.White;
            label2.Size = new Size(280, 91); // Увеличиваем ширину для выравнивания
            label2.Location = new Point(608, -1); // Смещаем правее
            label2.Text = "События";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            label2.Font = new Font("Microsoft Sans Serif", 22f);

            dataGridView1 = new DataGridView();
            dataGridView1.Location = new Point(109, 93);
            dataGridView1.Size = new Size(550, 300);
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ScrollBars = ScrollBars.Vertical;
            dataGridView1.RowPrePaint += DataGridView1_RowPrePaint; // Добавляем обработчик для подсветки
            dataGridView1.CellDoubleClick += DataGridView1_CellDoubleClick; // Добавляем обработчик двойного клика
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // Выделение всей строки

            // Добавляем столбцы
            dataGridView1.Columns.Add("name", "ФИО");
            dataGridView1.Columns.Add("personal_account", "Лицевой счёт");
            dataGridView1.Columns.Add("services", "Услуги");
            dataGridView1.Columns.Add("equipment", "Оборудование");
            dataGridView1.Columns.Add("address", "Адрес");
            dataGridView1.Columns.Add("login", "Логин"); // Скрытый столбец для связи

            // Скрываем столбец с логином
            dataGridView1.Columns["login"].Visible = false;

            // Создаем ListBox для событий
            listBoxEvents = new ListBox();
            listBoxEvents.Location = new Point(665, 93); // Выравниваем под заголовком "События"
            listBoxEvents.Size = new Size(200, 300);
            listBoxEvents.BackColor = Color.White;
            listBoxEvents.BorderStyle = BorderStyle.FixedSingle;
            listBoxEvents.Font = new Font("Microsoft Sans Serif", 10f);

            // Добавляем пустые элементы (пока нет событий)
            listBoxEvents.Items.Add("Нет событий");

            PictureBox pictureBox1 = new PictureBox();
            pictureBox1.Location = new Point(-5, -1);
            pictureBox1.Size = new Size(100, 88);
            pictureBox1.BackColor = Color.White;

            this.Controls.Add(pictureBox1);
            this.Controls.Add(refreshButton);
            this.Controls.Add(button1);
            this.Controls.Add(label1);
            this.Controls.Add(label2);
            this.Controls.Add(dataGridView1);
            this.Controls.Add(listBoxEvents);
        }

        private void DataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Проверяем, что клик не по заголовку
            if (e.RowIndex >= 0)
            {
                // Получаем логин пользователя из скрытого столбца
                string login = dataGridView1.Rows[e.RowIndex].Cells["login"].Value?.ToString();

                if (!string.IsNullOrEmpty(login))
                {
                    // Открываем форму с информацией о пользователе
                    UserInfoForm userInfoForm = new UserInfoForm(login);
                    userInfoForm.Show();
                }
            }
        }

        private void DataGridView1_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            // Получаем логин пользователя из скрытого столбца
            string login = row.Cells["login"].Value?.ToString();

            if (!string.IsNullOrEmpty(login))
            {
                // Проверяем, есть ли неработающие услуги у этого пользователя
                bool hasProblem = CheckForServiceProblems(login);

                // Подсвечиваем строку в зависимости от статуса
                if (hasProblem)
                {
                    // Красный - если есть проблемы
                    row.DefaultCellStyle.BackColor = Color.LightCoral;
                    row.DefaultCellStyle.ForeColor = Color.DarkRed;
                    row.DefaultCellStyle.Font = new Font(dataGridView1.Font, FontStyle.Bold);
                }
                else
                {
                    // Зеленый - если всё работает
                    row.DefaultCellStyle.BackColor = Color.LightGreen;
                    row.DefaultCellStyle.ForeColor = Color.DarkGreen;
                    row.DefaultCellStyle.Font = new Font(dataGridView1.Font, FontStyle.Bold);
                }
            }
            else
            {
                // Зеленый по умолчанию, если логин не найден
                row.DefaultCellStyle.BackColor = Color.LightGreen;
                row.DefaultCellStyle.ForeColor = Color.DarkGreen;
                row.DefaultCellStyle.Font = new Font(dataGridView1.Font, FontStyle.Bold);
            }
        }

        private bool CheckForServiceProblems(string login)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string query = @"SELECT internet, mobile_connection, television, video_surveillance 
                                 FROM users 
                                 WHERE login = @login";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@login", login);

                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Проверяем каждую услугу на наличие проблем
                                // Важно: учитываем случай, когда значение NULL (по умолчанию TRUE)
                                bool internetWorking = reader["internet"] == DBNull.Value || Convert.ToBoolean(reader["internet"]);
                                bool mobileWorking = reader["mobile_connection"] == DBNull.Value || Convert.ToBoolean(reader["mobile_connection"]);
                                bool tvWorking = reader["television"] == DBNull.Value || Convert.ToBoolean(reader["television"]);
                                bool videoWorking = reader["video_surveillance"] == DBNull.Value || Convert.ToBoolean(reader["video_surveillance"]);

                                // Возвращаем true если хотя бы одна услуга НЕ работает
                                return !internetWorking || !mobileWorking || !tvWorking || !videoWorking;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Ошибка проверки статуса услуг: " + ex.Message);
                }
            }

            return false;
        }

        private void LoadUsersData()
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string query = @"SELECT 
                                    s.name, 
                                    s.personal_account, 
                                    s.services, 
                                    s.equipment, 
                                    s.address,
                                    s.login
                                 FROM support_users s
                                 INNER JOIN users u ON s.login = u.login
                                 WHERE u.role = 'абонент'";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        dataGridView1.Rows.Clear();

                        while (reader.Read())
                        {
                            string name = reader["name"] != DBNull.Value ? reader["name"].ToString() : "";
                            string personalAccount = reader["personal_account"] != DBNull.Value ? reader["personal_account"].ToString() : "";
                            string services = reader["services"] != DBNull.Value ? reader["services"].ToString() : "";
                            string equipment = reader["equipment"] != DBNull.Value ? reader["equipment"].ToString() : "";
                            string address = reader["address"] != DBNull.Value ? reader["address"].ToString() : "";
                            string login = reader["login"] != DBNull.Value ? reader["login"].ToString() : "";

                            dataGridView1.Rows.Add(name, personalAccount, services, equipment, address, login);
                        }
                    }

                    label1.Text = $"Абоненты ({dataGridView1.Rows.Count})";

                    // Обновляем подсветку
                    dataGridView1.Refresh();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
                }
            }
        }

        // Или добавить таймер для автоматического обновления
        private void InitializeAutoRefresh()
        {
            Timer refreshTimer = new Timer();
            refreshTimer.Interval = 30000; 
            refreshTimer.Tick += (s, e) => LoadUsersData();
            refreshTimer.Start();
        }
    }
}