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
    public partial class Reg : Form
    {
        public Reg()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string username = tbReg.Text.Trim();
            string password = tbPass.Text.Trim();

            // Проверка на корректность введенных данных
            if (string.IsNullOrWhiteSpace(username))
            {
                ShowMessage("Введите имя пользователя!", Color.Red);
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                ShowMessage("Введите пароль!", Color.Red);
                return;
            }

            if (password.Length < 4)
            {
                ShowMessage("Пароль должен содержать минимум 4 символа!", Color.Red);
                return;
            }

            using (OleDbConnection conn = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\\Users.accdb"))
            {
                try
                {
                    conn.Open();
                    Console.WriteLine("Соединение успешно открыто.");

                    // Проверяем, существует ли пользователь с таким именем уже
                    string checkQuery = "SELECT COUNT(*) FROM Users WHERE [Login] = ?";
                    using (OleDbCommand checkCmd = new OleDbCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@Login", username);
                        int userCount = (int)checkCmd.ExecuteScalar();

                        if (userCount > 0)
                        {
                            ShowMessage("Пользователь с таким именем уже зарегистрирован!", Color.Red);
                            Console.WriteLine("Пользователь с таким именем уже существует.");
                            return;
                        }
                    }

                    // SQL-запрос для вставки данных пользователя (с ролью)
                    string insertQuery = "INSERT INTO Users ([Login], [Password], [Role]) VALUES (?, ?, ?)";

                    using (OleDbCommand insertCmd = new OleDbCommand(insertQuery, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@Login", username);
                        insertCmd.Parameters.AddWithValue("@Password", password);
                        insertCmd.Parameters.AddWithValue("@Role", "user");

                        int rowsAffected = insertCmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            ShowMessage("Регистрация успешна!", Color.Green);
                            Console.WriteLine("Регистрация прошла успешно.");
                            ResetForm();
                        }
                        else
                        {
                            ShowMessage("Ошибка при регистрации!", Color.Red);
                            Console.WriteLine("Ошибка при регистрации.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    ShowMessage("Ошибка: " + ex.Message, Color.Red);
                    MessageBox.Show($"Полная ошибка:\n{ex.ToString()}", "Детали ошибки",
                                     MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Console.WriteLine($"Общая ошибка в процессе регистрации: {ex.ToString()}");
                }
            }
        }

        private void ShowMessage(string message, Color color)
        {
            MessageBox.Show(message, "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ResetForm()
        {
            tbReg.Text = ""; // Сброс текста поля логина
            tbPass.Text = ""; // Сброс текста поля пароля
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Close();
        }
    }
}
