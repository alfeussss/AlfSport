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
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();
            cartTable.Init();
            wallet.Init();
        }
        private void корзинаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cart newMDIChild = new Cart();
            // Установить родительскую форму для дочернего окна
            newMDIChild.MdiParent = this;
            // Отобразить новую форму
            newMDIChild.Show();
        }

        private void кошелекToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Wallet newMDIChild = new Wallet();
            // Установить родительскую форму для дочернего окна
            newMDIChild.MdiParent = this;
            // Отобразить новую форму
            newMDIChild.Show();
        }

        private void заказыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Orders newMDIChild = new Orders();
            // Установить родительскую форму для дочернего окна
            newMDIChild.MdiParent = this;
            // Отобразить новую форму
            newMDIChild.Show();
        }

        private void каталогToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Catalog newMDIChild = new Catalog();
            // Установить родительскую форму для дочернего окна
            newMDIChild.MdiParent = this;
            // Отобразить новую форму
            newMDIChild.Show();
        }

        private void личныйКабинетToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PersonalAccount newMDIChild = new PersonalAccount();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        private void учётныеЗаписиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Accounts newMDIChild = new Accounts();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }
    }
}
