using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlfSport
{
    public partial class Orders : Form
    {
        public Orders()
        {
            InitializeComponent();
            dataGridView1.DataSource = dt1.Table;
            dataGridView2.DataSource = dt2.Table;
            dt1.Refresh();
            dt2.Refresh();
            dt1.Init();
            dt2.Init();
        }

        public void button1_Click(object sender, EventArgs e)
        {
            string sql = "DELETE FROM Заказы WHERE (id_Заказа = @ID_Заказа)";
            string sql1 = "DELETE FROM tableid WHERE (id_Заказа = @ID_Заказа)";
            string connString = "Host=localhost;Username=postgres;Password=qwerty;Database=alfsportdb";
            using (NpgsqlConnection conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                foreach (DataGridViewRow row in dataGridView1.SelectedRows)
                {
                    using (NpgsqlCommand command = new NpgsqlCommand(sql, conn))
                    {
                        command.Parameters.AddWithValue("@ID_Заказа", Convert.ToInt32(row.Cells[0].Value));
                        command.ExecuteNonQuery();
                    }
                    using (NpgsqlCommand command1 = new NpgsqlCommand(sql1, conn))
                    {
                        command1.Parameters.AddWithValue("@ID_Заказа", Convert.ToInt32(row.Cells[0].Value));
                        command1.ExecuteNonQuery();
                    }
                }
                conn.Close();
                dt1.Refresh();
                dt2.Refresh();
            }
        }

        private void button_otch_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "All files (*.*)|*.*",
                Title = "Сохранить таблицу",
                FileName = "Таблица_товаров.txt"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    SaveDataGridViewToCSV(dataGridView1, saveFileDialog.FileName);
                    MessageBox.Show("Таблица успешно сохранена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void SaveDataGridViewToCSV(DataGridView dgv, string filePath)
        {
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                // Записываем заголовки столбцов
                for (int i = 0; i < dgv.Columns.Count; i++)
                {
                    if (i > 0)
                        writer.Write(",");
                    writer.Write(dgv.Columns[i].HeaderText);
                }
                writer.WriteLine();

                // Записываем данные строк
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (!row.IsNewRow) // Пропускаем строку для ввода новой записи
                    {
                        for (int i = 0; i < dgv.Columns.Count; i++)
                        {
                            if (i > 0)
                                writer.Write(",");
                            writer.Write(row.Cells[i].Value?.ToString() ?? string.Empty);
                        }
                        writer.WriteLine();
                    }
                }
            }
        }
    }
    public class dt1
    {
        private static DataTable DT = new DataTable();

        public static DataTable Table
        {
            get { return DT; }
        }

        public static void Init()
        {
            string sql = "SELECT * FROM Заказы";
            string connString = "Host=localhost;Username=postgres;Password=qwerty;Database=alfsportdb";
            using (NpgsqlConnection conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                using (NpgsqlCommand command = new NpgsqlCommand(sql, conn))
                {
                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(command))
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
    public class dt2
    {
        private static DataTable DT = new DataTable();

        public static DataTable Table
        {
            get { return DT; }
        }

        public static void Init()
        {
            string sql = "SELECT tableid.*, спортивные_товары.Название, спортивные_товары.Тип_товара FROM (tableid INNER JOIN спортивные_товары ON tableid.id_Товара = спортивные_товары.id_Товара)";
            string connString = "Host=localhost;Username=postgres;Password=qwerty;Database=alfsportdb";
            using (NpgsqlConnection conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                using (NpgsqlCommand command = new NpgsqlCommand(sql, conn))
                {
                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(command))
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
    public class dtid1
    {
        private static DataTable DT = new DataTable();

        public static DataTable Table
        {
            get { return DT; }
        }
        public static void Init()
        {
            string sql = "SELECT * FROM Заказы WHERE id_УчетнойЗаписи = @userid";
            string connString = "Host=localhost;Username=postgres;Password=qwerty;Database=alfsportdb";
            using (NpgsqlConnection conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                using (NpgsqlCommand command = new NpgsqlCommand(sql, conn))
                {
                    command.Parameters.AddWithValue("@userid", User.userid);
                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(command))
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
    public class dtid2
    {
        private static DataTable DT = new DataTable();

        public static DataTable Table
        {
            get { return DT; }
        }
        public static void Init()
        {
            string sql = "SELECT t.*, st.Название, st.Тип_товара FROM tableid t INNER JOIN спортивные_товары st ON t.id_Товара = st.id_Товара INNER JOIN Заказы z ON t.id_Заказа = z.id_Заказа WHERE z.id_УчетнойЗаписи = @userid;";
            string connString = "Host=localhost;Username=postgres;Password=qwerty;Database=alfsportdb";
            using (NpgsqlConnection conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                using (NpgsqlCommand command = new NpgsqlCommand(sql, conn))
                {
                    command.Parameters.AddWithValue("@userid", User.userid);
                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(command))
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
