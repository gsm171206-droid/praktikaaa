using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Login : Form
    {
        private string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\Users.accdb;";

        public Login()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Reg sf = new Reg();
            sf.Owner = this;
            sf.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = tbLogin.Text.Trim();
            string password = tbPass.Text; // Пароль, введенный пользователем

            // Проверка на пустые поля
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                label1.Text = "Заполните все поля!";
                return;
            }

            // Проверка в базе данных и получение роли
            string userRole = GetUserRole(username, password);

            if (userRole != null)
            {
                // Перенаправление на форму в зависимости от роли
                if (userRole == "admin")
                {
                    Form1 adminForm = new Form1();
                    adminForm.Show();
                }
                else
                {
                    FormUser1 userForm = new FormUser1();
                    userForm.Show();
                }

                this.Hide(); // Скрываем форму логина
            }
            else
            {
                label1.Text = "Неправильный логин или пароль";
            }
        }

        // Получение роли пользователя из базы данных + проверка пароля
        private string GetUserRole(string username, string password)
        {
            try
            {
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    Console.WriteLine("Попытка открытия соединения...");

                    conn.Open();
                    Console.WriteLine("Соединение успешно открыто.");

                    // Получаем пароль и роль из базы данных для данного пользователя
                    string query = "SELECT [Password], Role FROM Users WHERE [Login] = ?";
                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Login", username);

                        using (OleDbDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string passwordFromDb = reader["Password"].ToString(); // Пароль из базы
                                string role = reader["Role"].ToString(); // Роль из базы

                                // Сравниваем введенный пароль с паролем из базы данных
                                if (password == passwordFromDb)
                                {
                                    Console.WriteLine("Пользователь успешно аутентифицирован.");
                                    return role; // Возвращаем роль
                                }
                                else
                                {
                                    Console.WriteLine("Неправильный пароль.");
                                    return null;
                                }
                            }
                            else
                            {
                                Console.WriteLine("Пользователь не найден.");
                                return null;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при проверке пользователя: " + ex.Message, "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                Console.WriteLine($"Общая ошибка в процессе аутентификации: {ex.ToString()}");
                return null;
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            Reg af = new Reg();
            af.Owner = this;
            af.Show();
        }
    }
}
