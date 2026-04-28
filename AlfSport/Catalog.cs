using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;

namespace AlfSport
{
    public partial class Catalog : Form
    {
        private NpgsqlConnection conn;
        public Catalog()
        {
            InitializeComponent();
            string connString = "Host=localhost;Username=postgres;Password=qwerty;Database=alfsportdb";
            conn = new NpgsqlConnection(connString);
        }

        public void Man_Load(object sender, EventArgs e)
        {
            conn.Open();

            // Загружаем данные из источника данных
            string man = "SELECT * FROM спортивные_товары";
            using (NpgsqlCommand mantable = new NpgsqlCommand(man, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(mantable))
                {   
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                //// Проверить, что индекс выбранной строки находится в пределах диапазона
                // Получить выбранную строку
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                int id = Convert.ToInt32(row.Cells[0].Value.ToString());

                // Получить форму Корзина
                Inf inf = new Inf();

                // Добавить название и цену выбранной модели обуви в форму Корзина
                inf.AddItem(id);
                inf.Show();
            }
        }

        private void Man_FormClosed(object sender, FormClosedEventArgs e)
        {
            conn.Close();
        }

        private void велосипедыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Велосипеды";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void брендToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Велосипеды ORDER BY Бренд";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void trekToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Велосипеды WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Trek");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void specializedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Велосипеды WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Specialized");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void giantToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Велосипеды WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Giant");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void royalBabyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Велосипеды WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "RoyalBaby");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void meridaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Велосипеды WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Merida");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void scottToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Велосипеды WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Scott");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void cannondaleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Велосипеды WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Cannondale");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void bianchiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Велосипеды WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Bianchi");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void santaCruzToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Велосипеды WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Santa Cruz");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void bMCToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Велосипеды WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "BMC");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void материалРамыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Велосипеды ORDER BY Материал_рамы";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void алюминийToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Велосипеды WHERE Материал_рамы = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Алюминий");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void стальToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Велосипеды WHERE Материал_рамы = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Сталь");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void титанToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Велосипеды WHERE Материал_рамы = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Титан");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void углеродноеВолокноToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Велосипеды WHERE Материал_рамы = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Углеродное волокно");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void диаметрКолёсToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Велосипеды ORDER BY Диаметр_колёс";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Велосипеды WHERE Диаметр_колёс = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", 20);
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Велосипеды WHERE Диаметр_колёс = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", 26);
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Велосипеды WHERE Диаметр_колёс = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", 27);
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void toolStripMenuItem5_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Велосипеды WHERE Диаметр_колёс = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", 28);
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void toolStripMenuItem6_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Велосипеды WHERE Диаметр_колёс = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", 29);
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void типToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Велосипеды ORDER BY Тип";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void гибридныйToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Велосипеды WHERE Тип = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Гибридный");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void горныйToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Велосипеды WHERE Тип = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Горный");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void детскийToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Велосипеды WHERE Тип = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Детский");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void шоссейныйToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Велосипеды WHERE Тип = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Шоссейный");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void электровелосипедToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Велосипеды WHERE Тип = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Электровелосипед");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void цветToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Велосипеды ORDER BY Цвет";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void жёлтыйToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Велосипеды WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Жёлтый");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void зелёныйToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Велосипеды WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Зелёный");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void красныйToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Велосипеды WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Красный");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void синийToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Велосипеды WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Синий");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void чёрныйToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Велосипеды WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Чёрный");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void поВозрастаниюToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Велосипеды ORDER BY Цена";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void поУбываниюToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Велосипеды ORDER BY Цена DESC";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void защитаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Защита";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void брендToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Защита ORDER BY Бренд";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void adidasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Защита WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Adidas");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void bellToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Защита WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Bell");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void nikeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Защита WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Nike");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void underArmourToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Защита WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Under Armour");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void wilsonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Защита WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Wilson");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void видСпортаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Защита ORDER BY Вид_спорта";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void bMXToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Защита WHERE Вид_спорта = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "BMX");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void баскетболToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Защита WHERE Вид_спорта = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Баскетбол");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void бейсболToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Защита WHERE Вид_спорта = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Бейсбол");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void регбиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Защита WHERE Вид_спорта = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Регби");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void теннисToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Защита WHERE Вид_спорта = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Теннис");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void футболToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Защита WHERE Вид_спорта = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Футбол");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void типToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Защита ORDER BY Тип";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void коленнаяToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Защита WHERE Тип = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Коленная");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void локтеваяToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Защита WHERE Тип = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Локтевая");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void перчаткиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Защита WHERE Тип = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Перчатки");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void шейнаяToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Защита WHERE Тип = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Шейная");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void шлемToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Защита WHERE Тип = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Шлем");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void щиткиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Защита WHERE Тип = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Щитки");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void материалToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Защита ORDER BY Материал";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void кожаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Защита WHERE Материал = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Кожа");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void пластикToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Защита WHERE Материал = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Пластик");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void полиэстерToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Защита WHERE Материал = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Полиэстер");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void силиконToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Защита WHERE Материал = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Силикон");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void тканьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Защита WHERE Материал = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Ткань");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void цветToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Защита ORDER BY Цвет";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void жёлтыйToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Защита WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Жёлтый");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void коричневыйToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Защита WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Коричневый");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void красныйToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Защита WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Красный");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void синийToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Защита WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Синий");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void чёрныйToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Защита WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Чёрный");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void поВозрастаниюToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Защита ORDER BY Цена";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void поУбываниюToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Защита ORDER BY Цена DESC";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void клюшкиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Клюшки";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void брендToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Клюшки ORDER BY Бренд";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void bauerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Клюшки WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Bauer");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void callawayToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Клюшки WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Callaway");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void cCMToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Клюшки WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "CCM");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void eastonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Клюшки WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Easton");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void reebokToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Клюшки WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Reebok");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void sherwoodToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Клюшки WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Sherwood");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void taylorMadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Клюшки WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "TaylorMade");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void warriorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Клюшки WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Warrior");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void типToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Клюшки ORDER BY Тип";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void гольфToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Клюшки WHERE Тип = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Гольф");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void хоккейнаяToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Клюшки WHERE Тип = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Хоккейная");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void жёсткостьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Клюшки ORDER BY Жёсткость";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void toolStripMenuItem7_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Клюшки WHERE Жёсткость = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", 70);
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void toolStripMenuItem8_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Клюшки WHERE Жёсткость = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", 85);
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void toolStripMenuItem9_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Клюшки WHERE Жёсткость = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", 90);
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void toolStripMenuItem10_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Клюшки WHERE Жёсткость = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", 95);
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void toolStripMenuItem11_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Клюшки WHERE Жёсткость = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", 100);
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void цветToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Клюшки ORDER BY Цвет";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void зелёныйToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Клюшки WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Зелёный");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void красныйToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Клюшки WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Красный");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void оранжевыйToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Клюшки WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Оранжевый");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void синийToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Клюшки WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Синий");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void чёрныйToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Клюшки WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Чёрный");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void поВозрастаниюToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Клюшки ORDER BY Цена";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void поУбываниюToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Клюшки ORDER BY Цена DESC";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void мячиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Мячи";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void брендToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Мячи ORDER BY Бренд";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void adidasToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Мячи WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Adidas");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void babolatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Мячи WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Babolat");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void callawayToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Мячи WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Callaway");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void cCMToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Мячи WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "CCM");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void mikasaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Мячи WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Mikasa");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void moltenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Мячи WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Molten");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void nikeToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Мячи WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Nike");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void reebokToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Мячи WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Reebok");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void sherwoodToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Мячи WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Sherwood");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void slazengerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Мячи WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Slazenger");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void spaldingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Мячи WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Spalding");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void tachikaraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Мячи WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Tachikara");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void titleistToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Мячи WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Titleist");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void wilsonToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Мячи WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Wilson");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void видСпортаToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Мячи ORDER BY Вид_спорта";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void баскетболToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Мячи WHERE Вид_спорта = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Баскетбол");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void волейболToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Мячи WHERE Вид_спорта = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Волейбол");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void гольфToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Мячи WHERE Вид_спорта = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Гольф");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void теннисToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Мячи WHERE Вид_спорта = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Теннис");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void футболToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Мячи WHERE Вид_спорта = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Футбол");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void хоккейToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Мячи WHERE Вид_спорта = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Хоккей");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void цветToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Мячи ORDER BY Цвет";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void белыйToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Мячи WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Белый");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void жёлтыйToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Мячи WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Жёлтый");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void зелёныйToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Мячи WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Зелёный");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void оранжевыйToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Мячи WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Оранжевый");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void чёрнобелыйToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Мячи WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Чёрно-белый");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void чёрныйToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Мячи WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Чёрный");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void диаметрToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Мячи ORDER BY Диаметр";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void toolStripMenuItem12_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Мячи WHERE Диаметр = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", 4);
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void toolStripMenuItem13_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Мячи WHERE Диаметр = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", 6);
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void toolStripMenuItem14_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Мячи WHERE Диаметр = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", 7);
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void toolStripMenuItem15_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Мячи WHERE Диаметр = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", 21);
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void toolStripMenuItem16_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Мячи WHERE Диаметр = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", 22);
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void toolStripMenuItem17_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Мячи WHERE Диаметр = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", 24);
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void поВозрастаниюToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Мячи ORDER BY Цена";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void поУбываниюToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Мячи ORDER BY Цена DESC";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void обувьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Обуви";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void брендToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Обуви ORDER BY Бренд";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void adidasToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Обуви WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Adidas");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void asicsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Обуви WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Asics");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void bauerToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Обуви WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Bauer");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void cCMToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Обуви WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "CCM");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void k2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Обуви WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "K2");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void mizunoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Обуви WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Mizuno");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void newBalanceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Обуви WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "New Balance");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void nikeToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Обуви WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Nike");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void pumaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Обуви WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Puma");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void reebokToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Обуви WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Reebok");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void rollerbladeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Обуви WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Rollerblade");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void salomonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Обуви WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Salomon");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void underArmourToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Обуви WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Under Armour");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void видСпортаToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Обуви ORDER BY Вид_спорта";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void бегToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Обуви WHERE Вид_спорта = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Бег");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void роликиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Обуви WHERE Вид_спорта = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Ролики");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void фитнесToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Обуви WHERE Вид_спорта = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Фитнес");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void футболToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Обуви WHERE Вид_спорта = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Футбол");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void хоккейToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Обуви WHERE Вид_спорта = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Хоккей");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void полToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Обуви ORDER BY Пол";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void мужскойToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Обуви WHERE Пол = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Мужской");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void женскийToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Обуви WHERE Пол = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Женский");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void типToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Обуви ORDER BY Тип";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void бутсыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Обуви WHERE Тип = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Бутсы");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void конькиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Обуви WHERE Тип = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Коньки");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void кроссовкиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Обуви WHERE Тип = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Кроссовки");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void роликовыеКонькиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Обуви WHERE Тип = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Роликовые коньки");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void цветToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Обуви ORDER BY Цвет";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void белыйToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Обуви WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Белый");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void голубойToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Обуви WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Голубой");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void жёлтыйToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Обуви WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Жёлтый");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void зелёныйToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Обуви WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Зелёный");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void красныйToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Обуви WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Красный");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void розовыйToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Обуви WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Розовый");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void серыйToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Обуви WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Серый");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void синийToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Обуви WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Синий");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void тёмносинийToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Обуви WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Тёмно-синий");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void фиолетовыйToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Обуви WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Фиолетовый");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void чёрныйToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Обуви WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Чёрный");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void поВозрастаниюToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Обуви ORDER BY Цена";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void поУбываниюToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Обуви ORDER BY Цена DESC";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void одеждаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void брендToolStripMenuItem5_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда ORDER BY Бренд";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void adidasToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Adidas");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void nikeToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Nike");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void pumaToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Puma");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void reebokToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Reebok");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void underArmourToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Under Armour");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void видСпортаToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда ORDER BY Вид_спорта";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void баскетболToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда WHERE Вид_спорта = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Баскетбол");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void бегToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда WHERE Вид_спорта = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Бег");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void боксToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда WHERE Вид_спорта = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Бокс");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void гольфToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда WHERE Вид_спорта = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Гольф");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void йогаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда WHERE Вид_спорта = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Йога");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void плаваниеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда WHERE Вид_спорта = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Плавание");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void теннисToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда WHERE Вид_спорта = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Теннис");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void тренировкаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда WHERE Вид_спорта = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Тренировка");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void фитнесToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда WHERE Вид_спорта = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Фитнес");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void футболToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда WHERE Вид_спорта = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Футбол");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void полToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда ORDER BY Пол";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void мужскойToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда WHERE Пол = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Мужской");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void женскийToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда WHERE Пол = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Женский");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void типToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда ORDER BY Тип";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void костюмToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда WHERE Тип = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Костюм");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void курткаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда WHERE Тип = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Куртка");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void леггинсыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда WHERE Тип = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Леггинсы");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void термобельёToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда WHERE Тип = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Термобельё");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void футболкаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда WHERE Тип = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Футболка");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void шортыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда WHERE Тип = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Шорты");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void материалToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда ORDER BY Материал";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void полиэстерToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда WHERE Материал = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Полиэстер");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void синтетикаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда WHERE Материал = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Синтетика");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void тканьAEROREACTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда WHERE Материал = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Ткань AEROREACT");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void тканьClimaliteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда WHERE Материал = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Ткань Climalite");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void тканьDriFITToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда WHERE Материал = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Ткань Dri-FIT");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void тканьPrimeknitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда WHERE Материал = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Ткань Primeknit");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void тканьThermaFITToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда WHERE Материал = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Ткань Therma-FIT");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void хлопокToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда WHERE Материал = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Хлопок");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void цветToolStripMenuItem5_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда ORDER BY Цвет";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void белыйToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Белый");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void жёлтыйToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Жёлтый");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void красныйToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Красный");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void розовыйToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Розовый");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void серыйToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Серый");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void синийToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Синий");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void тёмносинийToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Тёмно-синий");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void чёрныйToolStripMenuItem5_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Чёрный");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void поВозрастаниюToolStripMenuItem5_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда ORDER BY Цена";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void поУбываниюToolStripMenuItem5_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Одежда ORDER BY Цена DESC";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void ракеткиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Ракетки";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void брендToolStripMenuItem6_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Ракетки ORDER BY Бренд";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void babolatToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Ракетки WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Babolat");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void butterflyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Ракетки WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Butterfly");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void dunlopToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Ракетки WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Dunlop");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void headToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Ракетки WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Head");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void karakalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Ракетки WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Karakal");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void princeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Ракетки WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Prince");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void stigaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Ракетки WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Stiga");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void victorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Ракетки WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Victor");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void wilsonToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Ракетки WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Wilson");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }

        }

        private void yonexToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Ракетки WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Yonex");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void видСпортаToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Ракетки ORDER BY Вид_спорта";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void большойТеннисToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Ракетки WHERE Вид_спорта = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Большой теннис");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void настольныйТеннисToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Ракетки WHERE Вид_спорта = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Настольный теннис");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void сквошToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Ракетки WHERE Вид_спорта = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Сквош");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void размерToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Ракетки ORDER BY Размер_см";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void toolStripMenuItem18_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Ракетки WHERE Размер_см = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", 25);
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void toolStripMenuItem19_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Ракетки WHERE Размер_см = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", 68);
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void toolStripMenuItem20_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Ракетки WHERE Размер_см = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", 69);
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void toolStripMenuItem21_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Ракетки WHERE Размер_см = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", 70);
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void типПокрытияToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Ракетки ORDER BY Тип_покрытия";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void карбонToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Ракетки WHERE Тип_покрытия = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Карбон");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void кевларToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Ракетки WHERE Тип_покрытия = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Кевлар");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void резиновоеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Ракетки WHERE Тип_покрытия = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Резиновое");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void тканевоеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Ракетки WHERE Тип_покрытия = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Тканевое");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void цветToolStripMenuItem6_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Ракетки ORDER BY Цвет";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void жёлтыйToolStripMenuItem5_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Ракетки WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Жёлтый");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void зелёныйToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Ракетки WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Зелёный");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void красныйToolStripMenuItem5_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Ракетки WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Красный");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void синийToolStripMenuItem5_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Ракетки WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Синий");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void чёрносерыйToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Ракетки WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Чёрно-серый");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void чёрныйToolStripMenuItem6_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Ракетки WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Чёрный");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void поВозрастаниюToolStripMenuItem6_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Ракетки ORDER BY Цена";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void поУбываниюToolStripMenuItem6_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Ракетки ORDER BY Цена DESC";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void самокатыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Самокаты";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void брендToolStripMenuItem7_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Самокаты ORDER BY Бренд";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void fuzionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Самокаты WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Fuzion");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void hudoraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Самокаты WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Hudora");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void kaaboToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Самокаты WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Kaabo");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void microToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Самокаты WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Micro");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void razorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Самокаты WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Razor");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void segwayToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Самокаты WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Segway");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void swagtronToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Самокаты WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Swagtron");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void xiaomiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Самокаты WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Xiaomi");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void размерToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Самокаты ORDER BY Размер_см";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void toolStripMenuItem22_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Самокаты WHERE Размер_см = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", 80);
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void toolStripMenuItem23_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Самокаты WHERE Размер_см = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", 85);
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void toolStripMenuItem24_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Самокаты WHERE Размер_см = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", 100);
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void toolStripMenuItem25_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Самокаты WHERE Размер_см = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", 105);
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void toolStripMenuItem26_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Самокаты WHERE Размер_см = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", 110);
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void toolStripMenuItem27_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Самокаты WHERE Размер_см = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", 120);
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void типToolStripMenuItem5_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Самокаты ORDER BY Тип";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void складнойToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Самокаты WHERE Тип = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Складной");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void трюковойToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Самокаты WHERE Тип = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Трюковой");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void электрическийToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Самокаты WHERE Тип = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Электрический");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void диаметрКолёсToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Самокаты ORDER BY Диаметр_колёс";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void toolStripMenuItem28_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Самокаты WHERE Диаметр_колёс = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", 6);
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void toolStripMenuItem29_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Самокаты WHERE Диаметр_колёс = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", 8);
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void toolStripMenuItem30_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Самокаты WHERE Диаметр_колёс = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", 10);
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void цветToolStripMenuItem7_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Самокаты ORDER BY Цвет";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void зелёныйToolStripMenuItem5_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Самокаты WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Зелёный");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void красныйToolStripMenuItem6_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Самокаты WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Красный");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void серебристыйToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Самокаты WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Серебристый");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void синийToolStripMenuItem6_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Самокаты WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Синий");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void чёрныйToolStripMenuItem7_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Самокаты WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Чёрный");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void поВозрастаниюToolStripMenuItem7_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Самокаты ORDER BY Цена";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void поУбываниюToolStripMenuItem7_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Самокаты ORDER BY Цена DESC";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void скейтыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Скейты";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void брендToolStripMenuItem8_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Скейты ORDER BY Бренд";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void almostToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Скейты WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Almost");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void bakerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Скейты WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Baker");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void blindToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Скейты WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Blind");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void chocolateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Скейты WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Chocolate");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void creatureToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Скейты WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Creature");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void elementToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Скейты WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Element");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void enjoiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Скейты WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Enjoi");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void powellPeraltaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Скейты WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Powell Peralta");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void santaCruzToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Скейты WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Santa Cruz");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void zeroToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Скейты WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Zero");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void типToolStripMenuItem6_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Скейты ORDER BY Тип";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void лонгбордToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Скейты WHERE Тип = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Лонгборд");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void стритToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Скейты WHERE Тип = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Стрит");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void фристайлToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Скейты WHERE Тип = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Фристайл");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void размерToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Скейты ORDER BY Размер_см";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void toolStripMenuItem31_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Скейты WHERE Размер_см = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", 92);
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void toolStripMenuItem32_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Скейты WHERE Размер_см = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", 93);
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void toolStripMenuItem33_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Скейты WHERE Размер_см = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", 94);
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void toolStripMenuItem34_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Скейты WHERE Размер_см = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", 95);
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void toolStripMenuItem35_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Скейты WHERE Размер_см = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", 96);
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void toolStripMenuItem36_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Скейты WHERE Размер_см = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", 97);
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void toolStripMenuItem37_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Скейты WHERE Размер_см = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", 98);
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void toolStripMenuItem38_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Скейты WHERE Размер_см = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", 99);
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void toolStripMenuItem39_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Скейты WHERE Размер_см = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", 102);
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void материалДекиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Скейты ORDER BY Материал_деки";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void бамбукToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Скейты WHERE Материал_деки = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Бамбук");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void кленToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Скейты WHERE Материал_деки = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Клен");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void цветToolStripMenuItem8_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Скейты ORDER BY Цвет";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void белыйToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Скейты WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Белый");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void жёлтыйToolStripMenuItem6_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Скейты WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Жёлтый");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void зелёныйToolStripMenuItem6_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Скейты WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Зелёный");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void красныйToolStripMenuItem7_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Скейты WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Красный");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void синийToolStripMenuItem7_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Скейты WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Синий");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void чёрныйToolStripMenuItem8_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Скейты WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Чёрный");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void поВозрастаниюToolStripMenuItem8_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Скейты ORDER BY Цена";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void поУбываниюToolStripMenuItem8_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Скейты ORDER BY Цена DESC";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void сумкиИЧехлыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Сумки_и_чехлы";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void брендToolStripMenuItem9_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Сумки_и_чехлы ORDER BY Бренд";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void adidasToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Сумки_и_чехлы WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Adidas");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void babolatToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Сумки_и_чехлы WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Babolat");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void eastonToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Сумки_и_чехлы WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Easton");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void filaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Сумки_и_чехлы WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Fila");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void mizunoToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Сумки_и_чехлы WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Mizuno");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void nikeToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Сумки_и_чехлы WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Nike");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void underArmourToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Сумки_и_чехлы WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Under Armour");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void wilsonToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Сумки_и_чехлы WHERE Бренд = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Wilson");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void видСпортаToolStripMenuItem5_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Сумки_и_чехлы ORDER BY Вид_спорта";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void баскетболToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Сумки_и_чехлы WHERE Вид_спорта = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Баскетбол");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void бегToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Сумки_и_чехлы WHERE Вид_спорта = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Бег");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void бейсболToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Сумки_и_чехлы WHERE Вид_спорта = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Бейсбол");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void гольфToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Сумки_и_чехлы WHERE Вид_спорта = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Гольф");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void теннисToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Сумки_и_чехлы WHERE Вид_спорта = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Теннис");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void футболToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Сумки_и_чехлы WHERE Вид_спорта = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Футбол");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void материалToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Сумки_и_чехлы ORDER BY Материал";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void кожаToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Сумки_и_чехлы WHERE Материал = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Кожа");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void нейлонToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Сумки_и_чехлы WHERE Материал = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Нейлон");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void неопренToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Сумки_и_чехлы WHERE Материал = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Неопрен");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void полимерToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Сумки_и_чехлы WHERE Материал = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Полимер");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void полиэстерToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Сумки_и_чехлы WHERE Материал = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Полиэстер");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void цветToolStripMenuItem9_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Сумки_и_чехлы ORDER BY Цвет";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void жёлтыйToolStripMenuItem7_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Сумки_и_чехлы WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Жёлтый");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void зелёныйToolStripMenuItem7_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Сумки_и_чехлы WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Зелёный");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void красныйToolStripMenuItem8_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Сумки_и_чехлы WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Красный");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void синийToolStripMenuItem8_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Сумки_и_чехлы WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Синий");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void фиолетовыйToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Сумки_и_чехлы WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Фиолетовый");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void чёрныйToolStripMenuItem9_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Сумки_и_чехлы WHERE Цвет = @item";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                table.Parameters.AddWithValue("@item", "Чёрный");
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void поВозрастаниюToolStripMenuItem9_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Сумки_и_чехлы ORDER BY Цена";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void поУбываниюToolStripMenuItem9_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Сумки_и_чехлы ORDER BY Цена DESC";
            using (NpgsqlCommand table = new NpgsqlCommand(sql, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(table))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void всеТоварыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string man = "SELECT * FROM спортивные_товары";
            using (NpgsqlCommand mantable = new NpgsqlCommand(man, conn))
            {
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(mantable))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }
    }
}
