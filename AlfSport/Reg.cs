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
    public partial class Reg : Form
    {
        private NpgsqlConnection conn;
        public Reg()
        {
            InitializeComponent();
            string connString = "Host=localhost;Username=postgres;Password=qwerty;Database=alfsportdb";
            conn = new NpgsqlConnection(connString);
        }

        private void registerButton_Click(object sender, EventArgs e)
        {
            conn.Open();

            string username = userNameTextBox.Text;
            string password = passwordTextBox.Text;
            string confirmPassword = confirmPasswordTextBox.Text;

            if (password == "" || password == "")
            {
                conn.Close();
                MessageBox.Show("Нужные поля пусты.\nПожалйста, попробуйте ещё раз.", "Ошибка данных!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (password != confirmPassword)
            {
                conn.Close();
                MessageBox.Show("Пароль не совпадает.\nПожалйста, попробуйте ещё раз.", "Ошибка пароля!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Проверка на существование пользователя
            string checkUserQuery = "SELECT COUNT(*) FROM Учётные_записи WHERE ФИО = @username";
            using (NpgsqlCommand checkUserCmd = new NpgsqlCommand(checkUserQuery, conn))
            {
                checkUserCmd.Parameters.AddWithValue("@username", username);
                int userCount = Convert.ToInt32(checkUserCmd.ExecuteScalar());

                if (userCount > 0)
                {
                    conn.Close();
                    MessageBox.Show("Пользователь с этим именем уже существует.", "Ошибка регистрации", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }


            // Вставка нового пользователя
            var sql = "INSERT INTO Учётные_записи (ФИО, Пароль) VALUES (@username, @password)";
            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("username", username);
                cmd.Parameters.AddWithValue("password", password);
                cmd.ExecuteNonQuery();
            }

            var sql1 = "SELECT id_УчётнойЗаписи FROM Учётные_записи WHERE (ФИО = @username AND Пароль = @password)";
            using (var cmd = new NpgsqlCommand(sql1, conn))
            {
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);
                User.userid = Convert.ToInt32(cmd.ExecuteScalar());
            }
            conn.Close();

            MessageBox.Show("Пользователь зарегистрирован успешно.", "Поздравляем", MessageBoxButtons.OK);
            Application.OpenForms["Log"].Close();
        }

        private void ShowPasswordCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            passwordTextBox.PasswordChar = ShowPasswordCheckBox.Checked ? '\0' : '*';
        }

        private void confirmPasswordTextBox_TextChanged(object sender, EventArgs e)
        {
            if (confirmPasswordTextBox.Text == passwordTextBox.Text)
            {
                confirmLabel.Text = "✔️";
            }
            else
            {
                confirmLabel.Text = "❌";
            }
        }
    }
}
