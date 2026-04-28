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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace AlfSport
{
    public partial class PersonalAccount : Form
    {
        public PersonalAccount()
        {
            InitializeComponent();

            string sql = "SELECT Учётные_записи.ФИО FROM Учётные_записи WHERE id_УчётнойЗаписи = @userid";
            string connString = "Host=localhost;Username=postgres;Password=qwerty;Database=alfsportdb";
            using (NpgsqlConnection conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                using (NpgsqlCommand command = new NpgsqlCommand(sql, conn))
                {
                    command.Parameters.AddWithValue("@userid", User.userid);
                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(command))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        userNameTextBox.Text = dt.Rows[0][0].ToString();
                    }
                }
                conn.Close();
            }
            // Подписываемся на событие PropertyChanged класса Order
            Order.PropertyChanged += Order_PropertyChanged;

            // Инициализируем значение _count
            Order.Init();
        }

        // Обработчик события, когда изменяется Count
        private void Order_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "Count")
            {
                // Обновляем TextBox при изменении Count
                textBox3.Text = Order.Count.ToString();
            }
        }

        private void changeDlnLabel_Click(object sender, EventArgs e)
        {
            ChangePass changePass = new ChangePass();
            changePass.Show();
        }

        private void моиЗаказыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            idOrders idOrders = new idOrders();
            idOrders.MdiParent = this.MdiParent as Form1;
            idOrders.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ChangePass changePass = new ChangePass();
            changePass.MdiParent = this.MdiParent as Form1;
            changePass.Show();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Вы уверены, что хотите удалить свою учётную запись?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            // Проверка нажатой кнопки
            if (result == DialogResult.Yes)
            {
                // Код для удаления учётной записи
                string sql = "DELETE FROM Учётные_записи WHERE id_УчётнойЗаписи = @userId";
                string sql1 = "SELECT COUNT(*) FROM Учётные_записи WHERE Администратор = true";
                string connString = "Host=localhost;Username=postgres;Password=qwerty;Database=alfsportdb";

                using (NpgsqlConnection conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    if (User.admin == false)
                    {
                        using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@userId", User.userid); // Указание ID пользователя
                            cmd.ExecuteNonQuery(); // Выполнение запроса
                        }
                        conn.Close();
                        // Сообщение об успешном удалении
                        MessageBox.Show("Ваша учётная запись успешно удалена.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Закрытие приложения или переход на другую форму
                        Application.Exit(); // Завершение приложения
                    }
                    else
                    {
                        using (NpgsqlCommand cmd = new NpgsqlCommand(sql1, conn))
                        {
                            cmd.Parameters.AddWithValue("@userId", User.userid); // Указание ID пользователя
                            int userCount = Convert.ToInt32(cmd.ExecuteScalar());

                            if (userCount == 1)
                            {
                                // Сообщение, если пользователь отказался от удаления
                                MessageBox.Show("Вы не можете удалить свою учётную запись, так как вы являетесь единственным администратором!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else
                            {
                                using (NpgsqlCommand cmd1 = new NpgsqlCommand(sql, conn))
                                {
                                    cmd1.Parameters.AddWithValue("@userId", User.userid); // Указание ID пользователя
                                    cmd1.ExecuteNonQuery(); // Выполнение запроса
                                }
                                conn.Close();
                                // Сообщение об успешном удалении
                                MessageBox.Show("Ваша учётная запись успешно удалена.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                // Закрытие приложения или переход на другую форму
                                Application.Exit(); // Завершение приложения
                            }
                        }
                    }
                }
            }
        }
    }
    public static class Order
    {
        private static string _count;

        public static string Count
        {
            get { return _count; }
            set
            {
                if (_count != value)
                {
                    _count = value;
                    OnPropertyChanged("Count"); // Оповещаем об изменении
                }
            }
        }

        // Статическое событие для уведомления об изменении Count
        public static event PropertyChangedEventHandler PropertyChanged;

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
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        _count = Convert.ToString(dt.Rows.Count);
                        OnPropertyChanged("Count");
                    }
                }
                conn.Close();
            }
        }
        // Статический метод для вызова события об изменении свойства
        private static void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(null, new PropertyChangedEventArgs(propertyName));
        }
    }
}
