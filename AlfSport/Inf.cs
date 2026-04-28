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
    public partial class Inf : Form
    {
        public int ID;
        public string NAME;
        public string BRAND;
        public string TYPE;
        public string COLOUR;
        public int PRICE;
        public Inf()
        {
            InitializeComponent();
        }

        public void AddItem(int id)
        {
            DisplayImageFromResources(id, pictureBox1);
            string sql = "SELECT Все_товары.*, спортивные_товары.Тип_товара FROM Все_товары INNER JOIN спортивные_товары ON Все_товары.id_Товара = спортивные_товары.id_Товара WHERE Все_товары.id_Товара = @id_Товара;";
            string connString = "Host=localhost;Username=postgres;Password=qwerty;Database=alfsportdb";
            using (NpgsqlConnection conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                using (NpgsqlCommand command = new NpgsqlCommand(sql, conn))
                {
                    command.Parameters.AddWithValue("@id_Товара", id);
                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(command))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        if (dt.Rows.Count > 0)  // Проверяем, что в DataTable есть хотя бы одна строка
                        {
                            // Получаем первую строку
                            DataRow row = dt.Rows[0];

                            // Проходим по каждому столбцу
                            for (int i = 0; i < dt.Columns.Count; i++)
                            {
                                string str = row[i].ToString();
                                string outp = dt.Columns[i].ColumnName.Replace('_', ' ');
                                if (str != "" && i != 0)
                                {
                                    richTextBox1.Text += $"{outp}: {row[i]}\n";
                                }
                                if (dt.Columns[i].ColumnName == "id_Товара") { ID = Convert.ToInt32(row[i]); continue; }
                                if (dt.Columns[i].ColumnName == "Название") { NAME = row[i].ToString(); continue; }
                                if (dt.Columns[i].ColumnName == "Бренд") { BRAND = row[i].ToString(); continue; }
                                if (dt.Columns[i].ColumnName == "Тип_товара") { TYPE = row[i].ToString(); continue; }
                                if (dt.Columns[i].ColumnName == "Цвет") { COLOUR = row[i].ToString(); continue; }
                                if (dt.Columns[i].ColumnName == "Цена") { PRICE = Convert.ToInt32(row[i]); continue; }
                            }
                        }
                    }
                }
                conn.Close();
            }
        }

        public void button1_Click(object sender, EventArgs e)
        {
            cartTable.AddItem(ID, NAME, BRAND, TYPE, COLOUR, PRICE);
            MessageBox.Show("Товар успешно добавлен в корзину!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public void DisplayImageFromResources(int id, PictureBox pictureBox)
        {
            // Формируем имя ресурса, добавляя '_' перед id
            string resourceName = "_" + id.ToString();  // Добавляем символ '_'

            // Получаем изображение из ресурсов по имени
            Bitmap image = (Bitmap)Properties.Resources.ResourceManager.GetObject(resourceName);

            if (image != null)
            {
                // Устанавливаем изображение в PictureBox
                pictureBox.Image = image;
            }
            else
            {
                MessageBox.Show("Изображение не найдено!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}