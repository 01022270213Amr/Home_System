using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Home_System
{
    public partial class Dailypurchases : Form
    {
        private readonly Houses_SystemEntities houses_ = new Houses_SystemEntities();

        private void getTable() 
        {
            dataDailypurchases.DataSource = houses_.Dayle_Payment();
        }

        public Dailypurchases()
        {
            InitializeComponent();
            getTable();
        }

        private void butClear_Click(object sender, EventArgs e)
        {
            getTable();
        }
    }
}
