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
    public partial class Screen : Form
    {
        public Screen()
        {
            InitializeComponent();
            timer1.Start();   // start the loading here
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            progressBar1.Increment(2);
            label2.Text = "Loading. . ." + progressBar1.Value + "%";

            if (progressBar1.Value >= progressBar1.Maximum)
            {
                timer1.Stop();
                Home home = new Home();
                home.FormClosed += (s, args) => this.Close();   // exit when Home closes
                home.Show();
                this.Hide();
            }
        }
    }
}
