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
    public partial class Houses : Form
    {
        private readonly Houses_SystemEntities houses_ = new Houses_SystemEntities();

        private void GetCol()
        {
            Box_House.DataSource = null;
            Box_House.DataSource = houses_.Houses.ToList();
            Box_House.DisplayMember = "HouseName";
            Box_House.ValueMember = "HouseID";
        }

        private void GetTable() 
        {
            dataHouse.DataSource = null;
            dataHouse.DataSource = houses_.Houses.Select(h => new 
            {
                h.HouseName,
                h.Address
            }).ToList();
        }

        public Houses()
        {
            InitializeComponent();
            GetCol();
            GetTable();
            Clear();
        }

        private void Clear() 
        {
            Box_House.SelectedValue = 1;
            textName.Text = string.Empty;
            textAdress.Text = string.Empty;
        }

        private void butDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (Box_House.SelectedValue == null)
                {
                    MessageBox.Show($"Please choose a {this.Text.ToLower()}.", "Invaled input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int houses = (int)Box_House.SelectedValue;

                houses_.Delete_House(houses);

                GetCol();
                Box_House.SelectedValue = houses;
                GetTable();
                Clear();

                var house = Box_House.SelectedItem as House;

                MessageBox.Show($"{butDelete.Text} is:\t\r" +
                      $"House Name   is: \t{house.HouseName}\r" +
                      $"Full Name    is:  \t{textName.Text}\r" +
                      $"Adress       is:   \t{textAdress.Text}\r", $"{butDelete.Text} is done", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) 
            {
                MessageBox.Show($"Error is:\t\r {ex.Message}\t\r {ex.Data}", $"{butDelete.Text} is error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void butUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (Box_House.SelectedValue == null)
                {
                    MessageBox.Show($"Please choose a {this.Text.ToLower()}.", "Invaled input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int houses = (int)Box_House.SelectedValue;

                houses_.Update_House(houses, textName.Text, textAdress.Text);

                GetCol();
                Box_House.SelectedValue = houses;
                GetTable();
                Clear();

                var house = Box_House.SelectedItem as House;

                MessageBox.Show($"{butUpdate.Text} is:\t\r" +
                      $"House Name   is: \t{house.HouseName}\r" +
                      $"Full Name    is:  \t{textName.Text}\r" +
                      $"Adress       is:   \t{textAdress.Text}\r" , $"{butUpdate.Text} is done", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) 
            {
                MessageBox.Show($"Error is:\t\r {ex.Message}\t\r {ex.Data}", $"{butUpdate.Text} is error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void butInsert_Click(object sender, EventArgs e)
        {
            try
            {
                houses_.Insert_House(textName.Text, textAdress.Text);

                GetCol();
                GetTable();
                Clear();

                MessageBox.Show($"{butInsert.Text} is:\t\r" +
                     $"Full Name    is:  \t{textName.Text}\r" +
                     $"Adress       is:   \t{textAdress.Text}\r", $"{butInsert.Text} is done", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error is:\t\r {ex.Message}\t\r {ex.Data}", $"{butInsert.Text} is error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Box_House_SelectedIndexChanged(object sender, EventArgs e)
        {
                if (Box_House.SelectedItem is House house) // use your entity's real type name
                {
                    textName.Text = house.HouseName;
                    textAdress.Text = house.Address;
                }
        }

        private void butClear_Click(object sender, EventArgs e)
        {
            GetCol();
            GetTable();
            Clear();
        }
    }
}
