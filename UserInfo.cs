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
    public partial class UserInfoForm : Form
    {
        private string connectionString = "server=localhost;database=db1;uid=m3400;pwd=ItsMySql22052008;";
        private string userLogin;

        public UserInfoForm(string login)
        {
            InitializeComponent();
            userLogin = login;
            CreateControls();
            LoadUserInfo();
        }

        private void CreateControls()
        {
            this.Size = new Size(600, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Информация о пользователе";

            // Основная панель
            Panel mainPanel = new Panel();
            mainPanel.Location = new Point(10, 10);
            mainPanel.Size = new Size(570, 450);
            mainPanel.BackColor = Color.White;
            mainPanel.BorderStyle = BorderStyle.FixedSingle;
            mainPanel.AutoScroll = true;

            // Заголовок
            Label titleLabel = new Label();
            titleLabel.Text = "Информация о пользователе";
            titleLabel.Location = new Point(10, 10);
            titleLabel.Size = new Size(550, 30);
            titleLabel.Font = new Font("Microsoft Sans Serif", 16f, FontStyle.Bold);
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;

            // Информация о пользователе
            Label nameLabel = new Label();
            nameLabel.Text = "ФИО:";
            nameLabel.Location = new Point(20, 60);
            nameLabel.Size = new Size(150, 20);
            nameLabel.Font = new Font("Microsoft Sans Serif", 10f, FontStyle.Bold);

            Label nameValue = new Label();
            nameValue.Location = new Point(180, 60);
            nameValue.Size = new Size(350, 20);
            nameValue.Font = new Font("Microsoft Sans Serif", 10f);
            nameValue.Name = "nameValue";

            // Лицевой счет
            Label accountLabel = new Label();
            accountLabel.Text = "Лицевой счет:";
            accountLabel.Location = new Point(20, 90);
            accountLabel.Size = new Size(150, 20);
            accountLabel.Font = new Font("Microsoft Sans Serif", 10f, FontStyle.Bold);

            Label accountValue = new Label();
            accountValue.Location = new Point(180, 90);
            accountValue.Size = new Size(350, 20);
            accountValue.Font = new Font("Microsoft Sans Serif", 10f);
            accountValue.Name = "accountValue";

            // Адрес
            Label addressLabel = new Label();
            addressLabel.Text = "Адрес:";
            addressLabel.Location = new Point(20, 120);
            addressLabel.Size = new Size(150, 20);
            addressLabel.Font = new Font("Microsoft Sans Serif", 10f, FontStyle.Bold);

            Label addressValue = new Label();
            addressValue.Location = new Point(180, 120);
            addressValue.Size = new Size(350, 40);
            addressValue.Font = new Font("Microsoft Sans Serif", 10f);
            addressValue.AutoSize = false;
            addressValue.Height = 40;
            addressValue.Name = "addressValue";

            // Оборудование
            Label equipmentLabel = new Label();
            equipmentLabel.Text = "Оборудование:";
            equipmentLabel.Location = new Point(20, 170);
            equipmentLabel.Size = new Size(150, 20);
            equipmentLabel.Font = new Font("Microsoft Sans Serif", 10f, FontStyle.Bold);

            Label equipmentValue = new Label();
            equipmentValue.Location = new Point(180, 170);
            equipmentValue.Size = new Size(350, 60);
            equipmentValue.Font = new Font("Microsoft Sans Serif", 10f);
            equipmentValue.AutoSize = false;
            equipmentValue.Height = 60;
            equipmentValue.Name = "equipmentValue";

            // Услуги
            Label servicesLabel = new Label();
            servicesLabel.Text = "Подключенные услуги:";
            servicesLabel.Location = new Point(20, 240);
            servicesLabel.Size = new Size(150, 20);
            servicesLabel.Font = new Font("Microsoft Sans Serif", 10f, FontStyle.Bold);

            Label servicesValue = new Label();
            servicesValue.Location = new Point(180, 240);
            servicesValue.Size = new Size(350, 40);
            servicesValue.Font = new Font("Microsoft Sans Serif", 10f);
            servicesValue.AutoSize = false;
            servicesValue.Height = 40;
            servicesValue.Name = "servicesValue";

            // Статус услуг
            Label statusLabel = new Label();
            statusLabel.Text = "Статус услуг:";
            statusLabel.Location = new Point(20, 290);
            statusLabel.Size = new Size(150, 20);
            statusLabel.Font = new Font("Microsoft Sans Serif", 10f, FontStyle.Bold);

            Label statusValue = new Label();
            statusValue.Location = new Point(180, 290);
            statusValue.Size = new Size(350, 100);
            statusValue.Font = new Font("Microsoft Sans Serif", 10f);
            statusValue.AutoSize = false;
            statusValue.Height = 100;
            statusValue.Name = "statusValue";

            // Кнопка закрытия
            Button closeButton = new Button();
            closeButton.Text = "Закрыть";
            closeButton.Location = new Point(230, 400);
            closeButton.Size = new Size(100, 30);
            closeButton.Font = new Font("Microsoft Sans Serif", 10f);
            closeButton.Click += (s, e) => this.Close();

            // Добавляем элементы на основную панель
            mainPanel.Controls.Add(titleLabel);
            mainPanel.Controls.Add(nameLabel);
            mainPanel.Controls.Add(nameValue);
            mainPanel.Controls.Add(accountLabel);
            mainPanel.Controls.Add(accountValue);
            mainPanel.Controls.Add(addressLabel);
            mainPanel.Controls.Add(addressValue);
            mainPanel.Controls.Add(equipmentLabel);
            mainPanel.Controls.Add(equipmentValue);
            mainPanel.Controls.Add(servicesLabel);
            mainPanel.Controls.Add(servicesValue);
            mainPanel.Controls.Add(statusLabel);
            mainPanel.Controls.Add(statusValue);
            mainPanel.Controls.Add(closeButton);

            this.Controls.Add(mainPanel);
        }

        private void LoadUserInfo()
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
                                    u.internet,
                                    u.mobile_connection,
                                    u.television,
                                    u.video_surveillance
                                 FROM support_users s
                                 INNER JOIN users u ON s.login = u.login
                                 WHERE s.login = @login";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@login", userLogin);

                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Основная информация
                                UpdateLabelText("nameValue", reader["name"] != DBNull.Value ? reader["name"].ToString() : "Не указано");
                                UpdateLabelText("accountValue", reader["personal_account"] != DBNull.Value ? reader["personal_account"].ToString() : "Не указан");
                                UpdateLabelText("addressValue", reader["address"] != DBNull.Value ? reader["address"].ToString() : "Не указан");
                                UpdateLabelText("equipmentValue", reader["equipment"] != DBNull.Value ? reader["equipment"].ToString() : "Не указано");
                                UpdateLabelText("servicesValue", reader["services"] != DBNull.Value ? reader["services"].ToString() : "Не указаны");

                                // Статус услуг
                                bool internetWorking = reader["internet"] == DBNull.Value || Convert.ToBoolean(reader["internet"]);
                                bool mobileWorking = reader["mobile_connection"] == DBNull.Value || Convert.ToBoolean(reader["mobile_connection"]);
                                bool tvWorking = reader["television"] == DBNull.Value || Convert.ToBoolean(reader["television"]);
                                bool videoWorking = reader["video_surveillance"] == DBNull.Value || Convert.ToBoolean(reader["video_surveillance"]);

                                string statusText = "";
                                statusText += $"Интернет: {(internetWorking ? "✅ Работает" : "❌ Не работает")}\n";
                                statusText += $"Мобильная связь: {(mobileWorking ? "✅ Работает" : "❌ Не работает")}\n";
                                statusText += $"Телевидение: {(tvWorking ? "✅ Работает" : "❌ Не работает")}\n";
                                statusText += $"Видеонаблюдение: {(videoWorking ? "✅ Работает" : "❌ Не работает")}";

                                UpdateLabelText("statusValue", statusText);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки информации о пользователе: " + ex.Message);
                }
            }
        }

        private void UpdateLabelText(string labelName, string text)
        {
            foreach (Control control in this.Controls[0].Controls) // Controls[0] - это mainPanel
            {
                if (control is Label && control.Name == labelName)
                {
                    control.Text = text;
                    break;
                }
            }
        }
    }
}