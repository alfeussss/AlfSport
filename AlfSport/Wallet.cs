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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace AlfSport
{
    public partial class Wallet : Form
    {
        public Wallet()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox2.Text != "")
            {
                wallet.Add(Convert.ToInt32(textBox2.Text));
                textBox1.Text = wallet.walletGet.ToString();
            }
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= '0') && (e.KeyChar <= '9')) return;
            else textBox2.Text = "";
            e.Handled = true;
        }

        private void Wallet_Click(object sender, EventArgs e)
        {
            textBox1.Text = wallet.walletGet.ToString();
        }

        private void Wallet_Load(object sender, EventArgs e)
        {
            textBox1.Text = wallet.walletGet.ToString();
        }
    }

    public class wallet
    {
        private static int Wallet;
        public static int walletGet
        {
            get { return Wallet; }
        }
        public static void Init()
        {
            using (var conn = new NpgsqlConnection("Host=localhost;Username=postgres;Password=qwerty;Database=alfsportdb"))
            {
                conn.Open();

                // Проверка на существование пользователя
                string checkUserQuery = "SELECT Кошелёк FROM Учётные_записи WHERE id_УчётнойЗаписи = @userid;";
                using (NpgsqlCommand cmd = new NpgsqlCommand(checkUserQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@userid", User.userid);
                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        Wallet = Convert.ToInt32(dt.Rows[0][0]);
                    }
                }
                conn.Close();
            }
        }
        public static void Add(int add)
        {
            Wallet += add;
            Update();
        }
        public static void Sub(int sub)
        {
            Wallet -= sub;
            Update();
        }
        public static void Update()
        {
            using (var conn = new NpgsqlConnection("Host=localhost;Username=postgres;Password=qwerty;Database=alfsportdb"))
            {
                conn.Open();

                // Проверка на существование пользователя
                string checkUserQuery = "UPDATE Учётные_записи SET Кошелёк = @wallet WHERE id_УчётнойЗаписи = @userid;";
                using (NpgsqlCommand cmd = new NpgsqlCommand(checkUserQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@wallet", Wallet);
                    cmd.Parameters.AddWithValue("@userid", User.userid);
                    cmd.ExecuteNonQuery();
                }
                conn.Close();
            }
        }
    }
}
