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
    public partial class idOrders : Form
    {
        public idOrders()
        {
            InitializeComponent();
            dataGridView1.DataSource = dtid1.Table;
            dataGridView2.DataSource = dtid2.Table;
            dt1.Refresh();
            dt2.Refresh();
            dtid1.Init();
            dtid2.Init();
        }
    }
}
