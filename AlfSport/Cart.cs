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
    public partial class Cart : Form
    {
        public Cart()
        {
            InitializeComponent();
        }

        private void Cart_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = cartTable.CartTables;
            textBox1.Text = cartTable.sums.ToString();
            textBox2.Text = cartTable.CartTables.Rows.Count.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.SelectedRows)
            {
                cartTable.DeleteItem(row.Index);
            }
            int sum = 0;
            foreach (DataRow row in cartTable.CartTables.Rows)
            {
                sum += Convert.ToInt32(row[5]);
            }
            textBox1.Text = sum.ToString();
            textBox2.Text = cartTable.CartTables.Rows.Count.ToString();
        }

        private void Cart_Click(object sender, EventArgs e)
        {
            int sum = 0;
            foreach (DataRow row in cartTable.CartTables.Rows)
            {
                sum += Convert.ToInt32(row[5]);
            }
            textBox1.Text = sum.ToString();
            textBox2.Text = cartTable.CartTables.Rows.Count.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (cartTable.CartTables.Rows.Count > 0)
            {
                if (wallet.walletGet >= cartTable.sums)
                {
                    string sql = "SELECT * FROM Заказы";
                    string sql1 = "INSERT INTO Заказы (id_Заказа, id_УчетнойЗаписи, Сумма, Количество, Дата, Время) VALUES (@ID_Заказа, @ID_УчетнойЗаписи, @Сумма, @Количество, @Дата, @Время)";
                    string sql2 = "INSERT INTO tableid (id_Заказа, id_Товара, Номер_товара) VALUES (@ID_Заказа, @ID_Товара, @Номер_товара)";
                    string connString = "Host=localhost;Username=postgres;Password=qwerty;Database=alfsportdb";

                    using (NpgsqlConnection conn = new NpgsqlConnection(connString))
                    {
                        conn.Open();
                        using (NpgsqlCommand command = new NpgsqlCommand(sql, conn))
                        {
                            using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(command))
                            {
                                DataTable dt = new DataTable();
                                adapter.Fill(dt);

                                int id;
                                if (dt.Rows.Count == 0)
                                {
                                    using (NpgsqlCommand command1 = new NpgsqlCommand(sql1, conn))
                                    {
                                        command1.Parameters.AddWithValue("@ID_Заказа", 1);
                                        command1.Parameters.AddWithValue("@ID_УчетнойЗаписи", User.userid);
                                        command1.Parameters.AddWithValue("@Сумма", cartTable.sums);
                                        command1.Parameters.AddWithValue("@Количество", cartTable.CartTables.Rows.Count);
                                        command1.Parameters.AddWithValue("@Дата", DateTime.Now.Date);
                                        TimeSpan timeWithoutMilliseconds = new TimeSpan(
                                            DateTime.Now.Hour,
                                            DateTime.Now.Minute,
                                            DateTime.Now.Second
                                        );
                                        command1.Parameters.AddWithValue("@Время", timeWithoutMilliseconds);
                                        command1.ExecuteNonQuery();
                                    }
                                    id = 1;
                                    int num = 1;
                                    foreach (DataGridViewRow row in dataGridView1.Rows)
                                    {
                                        using (NpgsqlCommand command2 = new NpgsqlCommand(sql2, conn))
                                        {
                                            command2.Parameters.AddWithValue("@ID_Заказа", 1);
                                            command2.Parameters.AddWithValue("@ID_Товара", Convert.ToInt32(row.Cells[0].Value));
                                            command2.Parameters.AddWithValue("@Номер_товара", num);
                                            command2.ExecuteNonQuery();
                                        }
                                        num++;
                                    }
                                }
                                else
                                {
                                    DataRow lastRow = dt.Rows[dt.Rows.Count - 1];
                                    id = Convert.ToInt32(lastRow[0]);
                                    id++;
                                    using (NpgsqlCommand command1 = new NpgsqlCommand(sql1, conn))
                                    {
                                        command1.Parameters.AddWithValue("@ID_Заказа", id);
                                        command1.Parameters.AddWithValue("@ID_УчетнойЗаписи", User.userid);
                                        command1.Parameters.AddWithValue("@Сумма", cartTable.sums);
                                        command1.Parameters.AddWithValue("@Количество", cartTable.CartTables.Rows.Count);
                                        command1.Parameters.AddWithValue("@Дата", DateTime.Now.Date);
                                        TimeSpan timeWithoutMilliseconds = new TimeSpan(
                                            DateTime.Now.Hour,
                                            DateTime.Now.Minute,
                                            DateTime.Now.Second
                                        );
                                        command1.Parameters.AddWithValue("@Время", timeWithoutMilliseconds);
                                        command1.ExecuteNonQuery();
                                    }
                                    int num = 1;
                                    foreach (DataGridViewRow row in dataGridView1.Rows)
                                    {
                                        using (NpgsqlCommand command2 = new NpgsqlCommand(sql2, conn))
                                        {
                                            command2.Parameters.AddWithValue("@ID_Заказа", id);
                                            command2.Parameters.AddWithValue("@ID_Товара", Convert.ToInt32(row.Cells[0].Value));
                                            command2.Parameters.AddWithValue("@Номер_товара", num);
                                            command2.ExecuteNonQuery();
                                        }
                                        num++;
                                    }
                                }
                                dt1.Init();
                                dt2.Init();
                                dtid1.Init();
                                dtid2.Init();
                                Order.Init();
                                MessageBox.Show($"Заказ №{id} оформлен. Сумма заказа: {cartTable.sums}. Товаров заказано: {cartTable.CartTables.Rows.Count}", "Заказ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                wallet.Sub(cartTable.sums);
                                cartTable.Clear();
                            }
                        }
                        conn.Close();
                    }
                }
                else
                {
                    MessageBox.Show("Недостаточно средств! Пополните счёт.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Корзина пуста!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    public class cartTable
    {
        private static DataTable CartTable = new DataTable();
        private static int Sum = 0;

        public static DataTable CartTables
        {
            get { return CartTable; }
        }

        public static int sums
        {
            get { return Sum; }
        }
        public static void Init()
        {
            CartTable.Columns.Add("id_Товара", typeof(int));
            CartTable.Columns.Add("Название", typeof(string));
            CartTable.Columns.Add("Бренд", typeof(string));
            CartTable.Columns.Add("Тип_товара", typeof(string));
            CartTable.Columns.Add("Цвет", typeof(string));
            CartTable.Columns.Add("Цена", typeof(int));
        }
        public static void AddItem(int id, string name, string brand, string type, string colour, int price)
        {
            CartTable.Rows.Add(new object[] { id, name, brand, type, colour, price });
            sum();
        }
        public static void DeleteItem(int id)
        {
            CartTable.Rows.RemoveAt(id);
            sum();
        }
        public static void sum()
        {
            Sum = 0;
            foreach (DataRow row in cartTable.CartTables.Rows)
            {
                Sum += Convert.ToInt32(row[5]);
            }
        }
        public static void Clear()
        {
            CartTable.Rows.Clear();
            Sum = 0;
        }
    }
}
