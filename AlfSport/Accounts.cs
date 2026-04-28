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
    public partial class Accounts : Form
    {
        public Accounts()
        {
            InitializeComponent();
            dataGridView1.DataSource = acc.Table;
            acc.Init();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string sql = "DELETE FROM Учётные_записи WHERE (id_УчётнойЗаписи = @ID)";
            string connString = "Host=localhost;Username=postgres;Password=qwerty;Database=alfsportdb";
            using (NpgsqlConnection conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                foreach (DataGridViewRow row in dataGridView1.SelectedRows)
                {
                    if (Convert.ToInt32(row.Cells[0].Value) != User.userid)
                    {
                        using (NpgsqlCommand command = new NpgsqlCommand(sql, conn))
                        {
                            command.Parameters.AddWithValue("@ID", Convert.ToInt32(row.Cells[0].Value));
                            command.ExecuteNonQuery();
                        }
                    }
                    else MessageBox.Show("Вы не можете удалить свою учётную запись в этом окне! Перейдите во вкладку \"Личный кабинет\" чтобы удалить свою учётную запись.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); ;
                }
                conn.Close();
                acc.Refresh();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string sql = "UPDATE Учётные_записи SET Администратор = true WHERE (id_УчётнойЗаписи = @ID)";
            string connString = "Host=localhost;Username=postgres;Password=qwerty;Database=alfsportdb";
            using (NpgsqlConnection conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                foreach (DataGridViewRow row in dataGridView1.SelectedRows)
                {
                    if (Convert.ToBoolean(row.Cells[2].Value) != true)
                    {
                        using (NpgsqlCommand command = new NpgsqlCommand(sql, conn))
                        {
                            command.Parameters.AddWithValue("@ID", Convert.ToInt32(row.Cells[0].Value));
                            command.ExecuteNonQuery();
                        }
                    }
                    else MessageBox.Show($"Пользователь \"{Convert.ToString(row.Cells[1].Value)}\" уже является администратором!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                conn.Close();
                acc.Refresh();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string sql = "UPDATE Учётные_записи SET Администратор = false WHERE (id_УчётнойЗаписи = @ID)";
            string connString = "Host=localhost;Username=postgres;Password=qwerty;Database=alfsportdb";
            using (NpgsqlConnection conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                foreach (DataGridViewRow row in dataGridView1.SelectedRows)
                {
                    if (Convert.ToBoolean(row.Cells[2].Value) != false)
                    {
                        if (Convert.ToInt32(row.Cells[0].Value) != User.userid)
                        {
                            using (NpgsqlCommand command = new NpgsqlCommand(sql, conn))
                            {
                                command.Parameters.AddWithValue("@ID", Convert.ToInt32(row.Cells[0].Value));
                                command.ExecuteNonQuery();
                            }
                        }
                        else MessageBox.Show($"Вы не можете снять с себя права администратора!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else MessageBox.Show($"Пользователь \"{Convert.ToString(row.Cells[1].Value)}\" не является администратором!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                conn.Close();
                acc.Refresh();
            }
        }
    }
    public class acc
    {
        private static DataTable DT = new DataTable();

        public static DataTable Table
        {
            get { return DT; }
        }

        public static void Init()
        {
            string connString = "Host=localhost;Username=postgres;Password=qwerty;Database=alfsportdb";
            using (NpgsqlConnection conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                string man = "SELECT id_УчётнойЗаписи, ФИО, Администратор, Кошелёк FROM Учётные_записи";
                using (NpgsqlCommand mantable = new NpgsqlCommand(man, conn))
                {
                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(mantable))
                    {
                        DT.Clear();
                        adapter.Fill(DT);
                    }
                }
                conn.Close();
            }
        }
        public static void Refresh()
        {
            DT.Clear();
            Init();
        }
    }
}
