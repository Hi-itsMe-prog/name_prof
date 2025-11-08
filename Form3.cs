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
    public partial class Form3 : Form
    {
        private string connectionString = "server=localhost;database=db1;uid=m3400;pwd=ItsMySql22052008;";
        private string currentLogin;
        private Panel equipmentPanel;
        private Panel radioButtonsPanel;
        private string selectedService;
        private ListBox equipmentListBox;
        private Panel equipmentDetailsPanel;

        // Словарь для хранения текущего статуса услуг
        private Dictionary<string, bool> serviceStatuses = new Dictionary<string, bool>();

        public Form3(string login)
        {
            InitializeComponent();
            currentLogin = login;
            CreateControls();
            LoadSubscriberInfo();
            LoadEquipmentList();
            LoadServiceStatuses(); // Загружаем статусы услуг при создании формы
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        // Загружаем текущие статусы услуг из БД
        private void LoadServiceStatuses()
        {
            string query = @"SELECT internet, mobile_connection, television, video_surveillance 
                         FROM users 
                         WHERE login = @login";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@login", currentLogin);

                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                serviceStatuses["Интернет"] = reader["internet"] != DBNull.Value && Convert.ToBoolean(reader["internet"]);
                                serviceStatuses["Мобильная связь"] = reader["mobile_connection"] != DBNull.Value && Convert.ToBoolean(reader["mobile_connection"]);
                                serviceStatuses["Телевидение"] = reader["television"] != DBNull.Value && Convert.ToBoolean(reader["television"]);
                                serviceStatuses["Видеонаблюдение"] = reader["video_surveillance"] != DBNull.Value && Convert.ToBoolean(reader["video_surveillance"]);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки статусов услуг: " + ex.Message);
                    // Устанавливаем значения по умолчанию
                    serviceStatuses["Интернет"] = true;
                    serviceStatuses["Мобильная связь"] = true;
                    serviceStatuses["Телевидение"] = true;
                    serviceStatuses["Видеонаблюдение"] = true;
                }
            }
        }

        public void CreateControls()
        {
            PictureBox pictureBox1 = new PictureBox();
            pictureBox1.Location = new Point(-5, -1);
            pictureBox1.Size = new Size(100, 88);
            pictureBox1.BackColor = Color.White;

            Button button1 = new Button();
            button1.Text = "CRM";
            button1.Location = new Point(12, 122);
            button1.BackColor = Color.White;
            button1.Size = new Size(70, 52);

            Button button2 = new Button();
            button2.Text = "Управление оборудованием";
            button2.Location = new Point(12, 200);
            button2.BackColor = Color.White;
            button2.Size = new Size(70, 52);
            button2.Click += EquipmentButton_Click;

            Label label1 = new Label();
            label1.BackColor = Color.White;
            label1.Text = "Загрузка...";
            label1.Location = new Point(101, -1);
            label1.Size = new Size(507, 91);
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Font = new Font("Microsoft Sans Serif", 22f);
            label1.Name = "labelSubscriberInfo";

            // Список оборудования под Label
            Label equipmentLabel = new Label();
            equipmentLabel.Text = "Мое оборудование:";
            equipmentLabel.Location = new Point(101, 95);
            equipmentLabel.Size = new Size(200, 20);
            equipmentLabel.Font = new Font("Microsoft Sans Serif", 10f, FontStyle.Bold);

            equipmentListBox = new ListBox();
            equipmentListBox.Location = new Point(101, 120);
            equipmentListBox.Size = new Size(300, 150);
            equipmentListBox.Font = new Font("Microsoft Sans Serif", 10f);
            equipmentListBox.DoubleClick += EquipmentListBox_DoubleClick;

            // Панель для деталей оборудования (изначально скрыта)
            equipmentDetailsPanel = new Panel();
            equipmentDetailsPanel.Location = new Point(410, 120);
            equipmentDetailsPanel.Size = new Size(200, 150);
            equipmentDetailsPanel.BackColor = Color.LightYellow;
            equipmentDetailsPanel.Visible = false;
            equipmentDetailsPanel.BorderStyle = BorderStyle.FixedSingle;
            equipmentDetailsPanel.AutoScroll = true;

            // Панель для управления оборудованием (изначально скрыта) - РАСПОЛОЖЕНИЕ ИЗМЕНЕНО
            equipmentPanel = new Panel();
            equipmentPanel.Location = new Point(50, 50); // Ближе к центру формы
            equipmentPanel.Size = new Size(400, 250);
            equipmentPanel.BackColor = Color.LightGray;
            equipmentPanel.Visible = false;
            equipmentPanel.BorderStyle = BorderStyle.FixedSingle;
            equipmentPanel.BringToFront(); // Всегда поверх других элементов

            // Заголовок панели
            Label panelTitle = new Label();
            panelTitle.Text = "Выберите услугу:";
            panelTitle.Location = new Point(10, 10);
            panelTitle.Size = new Size(200, 20);
            panelTitle.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Bold);

            // Создаем кнопки для услуг
            string[] services = { "Интернет", "Мобильная связь", "Телевидение", "Видеонаблюдение" };
            int buttonY = 40;

            foreach (string service in services)
            {
                Button serviceButton = new Button();
                serviceButton.Text = service;
                serviceButton.Location = new Point(10, buttonY);
                serviceButton.Size = new Size(150, 30);
                serviceButton.Font = new Font("Microsoft Sans Serif", 10f);
                serviceButton.BackColor = Color.White;
                serviceButton.Tag = service; // Сохраняем название услуги в Tag
                serviceButton.Click += ServiceButton_Click;

                equipmentPanel.Controls.Add(serviceButton);
                buttonY += 35;
            }

            // Панель для радиокнопок (изначально скрыта)
            radioButtonsPanel = new Panel();
            radioButtonsPanel.Location = new Point(170, 40);
            radioButtonsPanel.Size = new Size(200, 120);
            radioButtonsPanel.BackColor = Color.White;
            radioButtonsPanel.Visible = false;
            radioButtonsPanel.BorderStyle = BorderStyle.FixedSingle;

            // Кнопка сохранения (изначально скрыта)
            Button saveButton = new Button();
            saveButton.Text = "Сохранить";
            saveButton.Location = new Point(170, 170);
            saveButton.Size = new Size(80, 25);
            saveButton.Font = new Font("Microsoft Sans Serif", 10f);
            saveButton.Visible = false;
            saveButton.Click += SaveButton_Click;
            saveButton.Name = "saveButton";

            // Кнопка закрытия
            Button closeButton = new Button();
            closeButton.Text = "Закрыть";
            closeButton.Location = new Point(260, 170);
            closeButton.Size = new Size(80, 25);
            closeButton.Font = new Font("Microsoft Sans Serif", 10f);
            closeButton.Click += (s, e) => {
                equipmentPanel.Visible = false;
                radioButtonsPanel.Visible = false;
                saveButton.Visible = false;
            };

            // Добавляем элементы на панель оборудования
            equipmentPanel.Controls.Add(panelTitle);
            equipmentPanel.Controls.Add(radioButtonsPanel);
            equipmentPanel.Controls.Add(saveButton);
            equipmentPanel.Controls.Add(closeButton);

            // Сначала добавляем основные элементы
            this.Controls.Add(pictureBox1);
            this.Controls.Add(button1);
            this.Controls.Add(button2);
            this.Controls.Add(label1);
            this.Controls.Add(equipmentLabel);
            this.Controls.Add(equipmentListBox);
            this.Controls.Add(equipmentDetailsPanel);

            // Затем добавляем панель оборудования (чтобы она была поверх)
            this.Controls.Add(equipmentPanel);
        }

        private void EquipmentButton_Click(object sender, EventArgs e)
        {
            // Показываем панель управления оборудованием ПОВЕРХ всех элементов
            equipmentPanel.Visible = true;
            equipmentPanel.BringToFront(); // Важно: выводим на передний план

            // Скрываем панель с радиокнопками при открытии
            radioButtonsPanel.Visible = false;

            // Скрываем кнопку сохранения
            Button saveButton = equipmentPanel.Controls.Find("saveButton", true).FirstOrDefault() as Button;
            if (saveButton != null)
                saveButton.Visible = false;

            ClearRadioButtons();
        }

        private void ServiceButton_Click(object sender, EventArgs e)
        {
            Button clickedButton = sender as Button;
            selectedService = clickedButton.Tag.ToString();

            ShowRadioButtons(selectedService);
        }

        private void ShowRadioButtons(string service)
        {
            // Очищаем предыдущие радиокнопки
            ClearRadioButtons();

            // Получаем текущий статус услуги
            bool isWorking = serviceStatuses.ContainsKey(service) ? serviceStatuses[service] : true;

            // Создаем радиокнопки
            RadioButton radioWorking = new RadioButton();
            radioWorking.Text = "Работает";
            radioWorking.Location = new Point(10, 40);
            radioWorking.Size = new Size(100, 20);
            radioWorking.Font = new Font("Microsoft Sans Serif", 10f);
            radioWorking.Checked = isWorking; // Устанавливаем состояние из сохраненного статуса

            RadioButton radioNotWorking = new RadioButton();
            radioNotWorking.Text = "Не работает";
            radioNotWorking.Location = new Point(10, 70);
            radioNotWorking.Size = new Size(120, 20);
            radioNotWorking.Font = new Font("Microsoft Sans Serif", 10f);
            radioNotWorking.Checked = !isWorking; // Противоположное состояние

            // Добавляем элементы на панель радиокнопок
            radioButtonsPanel.Controls.Add(radioWorking);
            radioButtonsPanel.Controls.Add(radioNotWorking);

            // Показываем панель с радиокнопками
            radioButtonsPanel.Visible = true;

            // Показываем кнопку сохранения
            Button saveButton = equipmentPanel.Controls.Find("saveButton", true).FirstOrDefault() as Button;
            if (saveButton != null)
                saveButton.Visible = true;
        }

        private void ClearRadioButtons()
        {
            // Удаляем все элементы с панели радиокнопок
            radioButtonsPanel.Controls.Clear();
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedService))
            {
                MessageBox.Show("Выберите услугу!");
                return;
            }

            string status = GetSelectedStatus();

            if (string.IsNullOrEmpty(status))
            {
                MessageBox.Show("Выберите статус работы!");
                return;
            }

            // Сохраняем статус в базу данных и в локальный словарь
            bool isWorking = (status == "Работает");
            serviceStatuses[selectedService] = isWorking; // Обновляем локальный статус
            SaveServiceStatusToDB(selectedService, isWorking);

            // Показываем сообщение с выбранными данными
            MessageBox.Show($"Услуга: {selectedService}\nСтатус: {status}");

            // Закрываем панель после сохранения
            equipmentPanel.Visible = false;
            radioButtonsPanel.Visible = false;

            Button saveButton = equipmentPanel.Controls.Find("saveButton", true).FirstOrDefault() as Button;
            if (saveButton != null)
                saveButton.Visible = false;
        }

        private void SaveServiceStatusToDB(string service, bool isWorking)
        {
            string columnName = GetColumnNameForService(service);

            string query = $"UPDATE users SET {columnName} = @isWorking WHERE login = @login";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@isWorking", isWorking);
                        command.Parameters.AddWithValue("@login", currentLogin);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            Console.WriteLine($"Статус услуги {service} обновлен: {isWorking}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка сохранения статуса в БД: " + ex.Message);
                }
            }
        }

        private string GetColumnNameForService(string service)
        {
            switch (service)
            {
                case "Интернет": return "internet";
                case "Мобильная связь": return "mobile_connection";
                case "Телевидение": return "television";
                case "Видеонаблюдение": return "video_surveillance";
                default: return "internet";
            }
        }

        private string GetSelectedStatus()
        {
            foreach (Control control in radioButtonsPanel.Controls)
            {
                if (control is RadioButton radioButton && radioButton.Checked)
                {
                    return radioButton.Text;
                }
            }
            return null;
        }

        // Остальные методы остаются без изменений...
        private void EquipmentListBox_DoubleClick(object sender, EventArgs e)
        {
            if (equipmentListBox.SelectedItem != null)
            {
                string selectedEquipment = equipmentListBox.SelectedItem.ToString();
                ShowEquipmentDetails(selectedEquipment);
            }
        }

        private void ShowEquipmentDetails(string equipmentName)
        {
            // Очищаем панель деталей
            equipmentDetailsPanel.Controls.Clear();

            // Заголовок
            Label titleLabel = new Label();
            titleLabel.Text = $"Характеристики:";
            titleLabel.Location = new Point(10, 10);
            titleLabel.Size = new Size(180, 20);
            titleLabel.Font = new Font("Microsoft Sans Serif", 10f, FontStyle.Bold);

            // Название оборудования
            Label nameLabel = new Label();
            nameLabel.Text = $"Оборудование: {equipmentName}";
            nameLabel.Location = new Point(10, 35);
            nameLabel.Size = new Size(180, 20);
            nameLabel.Font = new Font("Microsoft Sans Serif", 9f);

            // Модель (генерируем на основе названия)
            Label modelLabel = new Label();
            modelLabel.Text = $"Модель: {GenerateModel(equipmentName)}";
            modelLabel.Location = new Point(10, 60);
            modelLabel.Size = new Size(180, 20);
            modelLabel.Font = new Font("Microsoft Sans Serif", 9f);

            // Технические характеристики
            Label specsLabel = new Label();
            specsLabel.Text = $"Характеристики: {GenerateSpecs(equipmentName)}";
            specsLabel.Location = new Point(10, 85);
            specsLabel.Size = new Size(180, 40);
            specsLabel.Font = new Font("Microsoft Sans Serif", 9f);
            specsLabel.AutoSize = false;
            specsLabel.Height = 40;

            // Серийный номер
            Label serialLabel = new Label();
            serialLabel.Text = $"Серийный номер: {GenerateSerialNumber()}";
            serialLabel.Location = new Point(10, 130);
            serialLabel.Size = new Size(180, 20);
            serialLabel.Font = new Font("Microsoft Sans Serif", 9f);

            // Кнопка закрытия
            Button closeDetailsButton = new Button();
            closeDetailsButton.Text = "Закрыть";
            closeDetailsButton.Location = new Point(60, 160);
            closeDetailsButton.Size = new Size(80, 25);
            closeDetailsButton.Font = new Font("Microsoft Sans Serif", 9f);
            closeDetailsButton.Click += (s, e) => { equipmentDetailsPanel.Visible = false; };

            // Добавляем элементы на панель деталей
            equipmentDetailsPanel.Controls.Add(titleLabel);
            equipmentDetailsPanel.Controls.Add(nameLabel);
            equipmentDetailsPanel.Controls.Add(modelLabel);
            equipmentDetailsPanel.Controls.Add(specsLabel);
            equipmentDetailsPanel.Controls.Add(serialLabel);
            equipmentDetailsPanel.Controls.Add(closeDetailsButton);

            // Показываем панель деталей
            equipmentDetailsPanel.Visible = true;
        }

        private string GenerateModel(string equipmentName)
        {
            // Генерируем модель на основе названия оборудования
            var models = new Dictionary<string, string>
            {
                { "Роутер", "TP-Link Archer C7" },
                { "Модем", "D-Link DSL-2640U" },
                { "Камера", "Hikvision DS-2CD2143G0" },
                { "ТВ-приставка", "Apple TV 4K" },
                { "Смартфон", "Xiaomi Redmi Note 10" },
                { "Антенна", "Satellite DVB-S2" }
            };

            foreach (var key in models.Keys)
            {
                if (equipmentName.Contains(key))
                    return models[key];
            }

            return "Standard Model";
        }

        private string GenerateSpecs(string equipmentName)
        {
            // Генерируем характеристики на основе названия оборудования
            if (equipmentName.Contains("Роутер") || equipmentName.Contains("Модем"))
                return "Wi-Fi 5, 4xLAN порта, скорость до 1 Гбит/с";
            else if (equipmentName.Contains("Камера"))
                return "4MP, ночное видение, угол обзора 90°";
            else if (equipmentName.Contains("ТВ-приставка"))
                return "4K HDR, 32GB, поддержка Dolby Vision";
            else if (equipmentName.Contains("Смартфон"))
                return "6.43\" AMOLED, 128GB, 48MP камера";
            else if (equipmentName.Contains("Антенна"))
                return "Усиление 24 dB, защита от погоды";
            else
                return "Стандартные характеристики";
        }

        private string GenerateSerialNumber()
        {
            Random rand = new Random();
            return $"SN{rand.Next(100000, 999999)}";
        }

        private void LoadEquipmentList()
        {
            // Загружаем оборудование из базы данных или используем демо-данные
            string query = "SELECT equipment FROM support_users WHERE login = @login";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@login", currentLogin);

                        object result = command.ExecuteScalar();

                        if (result != null)
                        {
                            string equipment = result.ToString();
                            // Разделяем оборудование по запятым и добавляем в список
                            string[] equipmentItems = equipment.Split(',');
                            foreach (string item in equipmentItems)
                            {
                                string trimmedItem = item.Trim();
                                if (!string.IsNullOrEmpty(trimmedItem))
                                {
                                    equipmentListBox.Items.Add(trimmedItem);
                                }
                            }
                        }
                        else
                        {
                            // Демо-данные если в БД нет оборудования
                            equipmentListBox.Items.Add("Роутер TP-Link");
                            equipmentListBox.Items.Add("Модем D-Link");
                            equipmentListBox.Items.Add("Камера видеонаблюдения");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки оборудования: " + ex.Message);
                    // Демо-данные при ошибке
                    equipmentListBox.Items.Add("Роутер TP-Link");
                    equipmentListBox.Items.Add("Модем D-Link");
                    equipmentListBox.Items.Add("Камера видеонаблюдения");
                }
            }
        }

        // Метод для загрузки имени из таблицы support_users
        private void LoadSubscriberInfo()
        {
            string query = "SELECT name FROM support_users WHERE login = @login";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@login", currentLogin);

                        object result = command.ExecuteScalar();

                        if (result != null)
                        {
                            string name = result.ToString();
                            UpdateLabelText(name); // Просто ФИО без "Добро пожаловать"
                        }
                        else
                        {
                            UpdateLabelText("Информация не найдена");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
                    UpdateLabelText("Ошибка загрузки");
                }
            }
        }

        // Вспомогательный метод для обновления текста Label
        private void UpdateLabelText(string text)
        {
            foreach (Control control in this.Controls)
            {
                if (control is Label && control.Name == "labelSubscriberInfo")
                {
                    control.Text = text;
                    break;
                }
            }
        }
    }
}