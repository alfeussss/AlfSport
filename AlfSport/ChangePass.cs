using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace AlfSport
{
    public partial class ChangePass : Form
    {
        public ChangePass()
        {
            InitializeComponent();
        }

        private void ShowPasswordCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            passwordTextBox.PasswordChar = ShowPasswordCheckBox.Checked ? '\0' : '*';
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            textBox1.PasswordChar = checkBox1.Checked ? '\0' : '*';
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Проверка, чтобы все поля были заполнены
            if (string.IsNullOrWhiteSpace(passwordTextBox.Text) ||
                string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(confirmPasswordTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, заполните все поля.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Проверка, что новый пароль и подтверждение пароля совпадают
            if (textBox1.Text != confirmPasswordTextBox.Text)
            {
                MessageBox.Show("Пароли не совпадают.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Получаем старый пароль и проверяем его в базе данных
            string oldPassword = passwordTextBox.Text;
            string newPassword = textBox1.Text;

            // SQL-запрос для проверки старого пароля
            string query = "SELECT Пароль FROM Учётные_записи WHERE id_УчётнойЗаписи = @accountId";
            using (var conn = new NpgsqlConnection("Host=localhost;Username=postgres;Password=qwerty;Database=alfsportdb"))
            {
                conn.Open();

                using (NpgsqlCommand changePassCmd = new NpgsqlCommand(query, conn))
                {
                    changePassCmd.Parameters.AddWithValue("@accountId", User.userid);
                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(changePassCmd))
                    {
                        DataTable passdt = new DataTable();
                        adapter.Fill(passdt);
                        DataRow row = passdt.Rows[0];
                        string pass = row[0].ToString();
                        // Проверка совпадения старого пароля
                        if (pass == null || pass != oldPassword)
                        {
                            MessageBox.Show("Неверный старый пароль.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        // Если старый пароль правильный, обновляем пароль
                        string updateQuery = "UPDATE Учётные_записи SET Пароль = @newPassword WHERE id_УчётнойЗаписи = @accountId";

                        using (NpgsqlCommand updateCommand = new NpgsqlCommand(updateQuery, conn))
                        {
                            updateCommand.Parameters.AddWithValue("@newPassword", newPassword);
                            updateCommand.Parameters.AddWithValue("@accountId", User.userid);
                            updateCommand.ExecuteNonQuery();
                        }
                        MessageBox.Show("Пароль успешно изменен.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                conn.Close();
            }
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

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
