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
using System.Data;
using System.Security.Cryptography;

namespace WindowsFormsApp4
{
    public partial class Form1 : Form
    {
        private string connectionString = "server=localhost;database=db1;uid=m3400;pwd=ItsMySql22052008;";

        private TextBox txt1;
        private TextBox txt2;
        private ComboBox cb;

        public Form1()
        {
            InitializeComponent();
            CreateControls();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        public void CreateControls()
        {
            // Заголовок формы
            Label titleLabel = new Label();
            titleLabel.Text = "Авторизация";
            titleLabel.Font = new Font("Microsoft Sans Serif", 24f, FontStyle.Bold);
            titleLabel.ForeColor = Color.DarkBlue;
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(100, 20);

            // Логин
            Label label1 = new Label();
            label1.BackColor = Color.Transparent;
            label1.Text = "Логин:";
            label1.Location = new Point(50, 100);
            label1.Size = new Size(80, 25);
            label1.Font = new Font("Microsoft Sans Serif", 12f);
            label1.TextAlign = ContentAlignment.MiddleRight;

            txt1 = new TextBox();
            txt1.Name = "txtLogin";
            txt1.Size = new Size(200, 25);
            txt1.Location = new Point(140, 100);
            txt1.Font = new Font("Microsoft Sans Serif", 10f);

            // Пароль
            Label label2 = new Label();
            label2.BackColor = Color.Transparent;
            label2.Size = new Size(80, 25);
            label2.Location = new Point(50, 150);
            label2.Text = "Пароль:";
            label2.Font = new Font("Microsoft Sans Serif", 12f);
            label2.TextAlign = ContentAlignment.MiddleRight;

            txt2 = new TextBox();
            txt2.Name = "txtPassword";
            txt2.Size = new Size(200, 25);
            txt2.Location = new Point(140, 150);
            txt2.Font = new Font("Microsoft Sans Serif", 10f);
            txt2.PasswordChar = '*';

            // Комбобокс с ролью
            Label roleLabel = new Label();
            roleLabel.BackColor = Color.Transparent;
            roleLabel.Text = "Роль:";
            roleLabel.Size = new Size(80, 25);
            roleLabel.Location = new Point(50, 200);
            roleLabel.Font = new Font("Microsoft Sans Serif", 12f);
            roleLabel.TextAlign = ContentAlignment.MiddleRight;

            cb = new ComboBox();
            cb.Name = "comboRole";
            cb.Size = new Size(200, 25);
            cb.Location = new Point(140, 200);
            cb.Font = new Font("Microsoft Sans Serif", 10f);
            cb.DropDownStyle = ComboBoxStyle.DropDownList;
            cb.Items.Add("абонент");
            cb.Items.Add("оператор");
            cb.Items.Add("администратор");
            cb.SelectedIndex = 0;

            // Кнопка входа
            Button loginButton = new Button();
            loginButton.Text = "Войти";
            loginButton.Size = new Size(120, 35);
            loginButton.Location = new Point(140, 260);
            loginButton.Font = new Font("Microsoft Sans Serif", 12f);
            loginButton.BackColor = Color.SteelBlue;
            loginButton.ForeColor = Color.White;
            loginButton.FlatStyle = FlatStyle.Flat;
            loginButton.Click += LoginButton_Click;

            // Добавляем элементы на форму
            this.Controls.Add(titleLabel);
            this.Controls.Add(label1);
            this.Controls.Add(txt1);
            this.Controls.Add(label2);
            this.Controls.Add(txt2);
            this.Controls.Add(roleLabel);
            this.Controls.Add(cb);
            this.Controls.Add(loginButton);
        }

        private void LoginButton_Click(object sender, EventArgs e)
        {
            string login = txt1.Text;
            string password = txt2.Text;
            string role = cb.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            // Проверяем аутентификацию
            if (AuthenticateUser(login, password, role))
            {
                MessageBox.Show("Авторизация успешна!");

                // В зависимости от роли открываем соответствующую форму
                switch (role?.ToLower())
                {
                    case "абонент":
                        Form3 form3 = new Form3(login); // Передаем логин в Form3
                        form3.Show();
                        break;
                    case "оператор":
                        Form2 form2 = new Form2();
                        form2.Show();
                        break;
                    case "администратор":
                        Form2 form2Admin = new Form2();
                        form2Admin.Show();
                        break;
                    default:
                        MessageBox.Show("Неизвестная роль!");
                        return;
                }

                this.Hide();
            }
            else
            {
                MessageBox.Show("Неверные логин, пароль или роль!");
            }
        }

        // Метод для хеширования пароля
        private string HashPassword(string password)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        private bool AuthenticateUser(string login, string password, string role)
        {
            string hashedPassword = HashPassword(password);

            string query = "SELECT COUNT(*) FROM users WHERE login = @login AND passwordHash = @password AND LOWER(role) = LOWER(@role)";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@login", login);
                        command.Parameters.AddWithValue("@password", hashedPassword);
                        command.Parameters.AddWithValue("@role", role);

                        int count = Convert.ToInt32(command.ExecuteScalar());
                        return count > 0;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка аутентификации: " + ex.Message);
                    return false;
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void vScrollBar1_Scroll(object sender, ScrollEventArgs e)
        {

        }
    }
}