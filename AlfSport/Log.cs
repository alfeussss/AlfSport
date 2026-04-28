using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlfSport
{
    public partial class Log : Form
    {
        public static Form1 mainForm;
        public Log()
        {
            InitializeComponent();
        }

        private void registerlabel_Click(object sender, EventArgs e)
        {
            Reg registrationForm = new Reg();
            registrationForm.Show();
        }


        private void loginButton_Click(object sender, EventArgs e)
        {
            string username = userNameTextBox.Text;
            string password = passwordTextBox.Text;

            using (var conn = new NpgsqlConnection("Host=localhost;Username=postgres;Password=qwerty;Database=alfsportdb"))
            {
                conn.Open();

                // Проверка на существование пользователя
                string checkUserQuery = "SELECT COUNT(*) FROM Учётные_записи WHERE (ФИО = @username AND Пароль = @password)";
                using (NpgsqlCommand checkUserCmd = new NpgsqlCommand(checkUserQuery, conn))
                {
                    checkUserCmd.Parameters.AddWithValue("@username", username);
                    checkUserCmd.Parameters.AddWithValue("@password", password);
                    int userCount = Convert.ToInt32(checkUserCmd.ExecuteScalar());

                    if (userCount > 0)
                    {
                        var sql = "SELECT id_УчётнойЗаписи FROM Учётные_записи WHERE (ФИО = @username AND Пароль = @password)";
                        using (var cmd = new NpgsqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@username", username);
                            cmd.Parameters.AddWithValue("@password", password);
                            User.userid = Convert.ToInt32(cmd.ExecuteScalar());
                        }
                        var sql1 = "SELECT COUNT(*) FROM Учётные_записи WHERE (ФИО = @username AND Пароль = @password AND Администратор = true)";
                        using (var cmd = new NpgsqlCommand(sql1, conn))
                        {
                            cmd.Parameters.AddWithValue("@username", username);
                            cmd.Parameters.AddWithValue("@password", password);
                            int adminCount = Convert.ToInt32(cmd.ExecuteScalar());
                            if (adminCount > 0)
                            {
                                User.admin = true;
                            }
                        }
                        this.Close();
                    }
                    else
                    {
                        string checkPasswordQuery = "SELECT COUNT(*) FROM Учётные_записи WHERE ФИО = @username";
                        using (NpgsqlCommand checkPasswordCmd = new NpgsqlCommand(checkPasswordQuery, conn))
                        {
                            checkPasswordCmd.Parameters.AddWithValue("@username", username);
                            int usernameCount = Convert.ToInt32(checkPasswordCmd.ExecuteScalar());

                            if (usernameCount > 0)
                            {
                                MessageBox.Show("Пароль неверный!", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                passwordTextBox.Clear();
                            }
                            else
                            {
                                MessageBox.Show("Данного пользователя не существует.\nПройдите регистрацию!", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                passwordTextBox.Clear();
                                userNameTextBox.Clear();
                            }
                        }
                        return;
                    }
                }
                conn.Close();
            }
        }
        private void ShowPasswordCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            passwordTextBox.PasswordChar = ShowPasswordCheckBox.Checked ? '\0' : '*';
        }
    }
    public static class User
    {
        public static int userid = -1;
        public static bool admin = false;
    }
}
