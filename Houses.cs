using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Home_System
{
    public partial class Houses : Form
    {
        private readonly Houses_SystemEntities houses_ = new Houses_SystemEntities();
        private bool _isLoading;

        public Houses()
        {
            InitializeComponent();
            RefreshData();
            Clear();
        }

        // Single O(H) pass: 1 query for Houses, reused for both Box_House and dataHouse.
        private void RefreshData()
        {
            _isLoading = true;
            try
            {
                var housesList = houses_.Houses.AsNoTracking().ToList();

                Box_House.DisplayMember = "HouseName";
                Box_House.ValueMember = "HouseID";
                Box_House.DataSource = housesList;

                dataHouse.DataSource = housesList.Select(h => new
                {
                    h.HouseName,
                    h.Address
                }).ToList();
            }
            finally
            {
                _isLoading = false;
            }
        }

        private void Clear()
        {
            _isLoading = true;
            try
            {
                Box_House.SelectedIndex = -1;
                textName.Text = string.Empty;
                textAdress.Text = string.Empty;
            }
            finally
            {
                _isLoading = false;
            }
        }

        private void butDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (Box_House.SelectedValue == null)
                {
                    MessageBox.Show($"Please choose a {this.Text.ToLower()}.", "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int houseId = (int)Box_House.SelectedValue;
                var houseName = (Box_House.SelectedItem as House)?.HouseName ?? string.Empty;
                string name = textName.Text;
                string address = textAdress.Text;

                houses_.Delete_House(houseId);

                RefreshData();
                Clear();

                MessageBox.Show($"{butDelete.Text} is:\t\r" +
                    $"House Name   is: \t{houseName}\r" +
                    $"Full Name    is:  \t{name}\r" +
                    $"Adress       is:   \t{address}\r", $"{butDelete.Text} is done", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                    MessageBox.Show($"Please choose a {this.Text.ToLower()}.", "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int houseId = (int)Box_House.SelectedValue;
                string name = textName.Text;
                string address = textAdress.Text;

                houses_.Update_House(houseId, name, address);

                RefreshData();
                Clear();

                MessageBox.Show($"{butUpdate.Text} is:\t\r" +
                    $"House Name   is: \t{name}\r" +
                    $"Full Name    is:  \t{name}\r" +
                    $"Adress       is:   \t{address}\r", $"{butUpdate.Text} is done", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                string name = textName.Text;
                string address = textAdress.Text;

                houses_.Insert_House(name, address);

                RefreshData();
                Clear();

                MessageBox.Show($"{butInsert.Text} is:\t\r" +
                    $"Full Name    is:  \t{name}\r" +
                    $"Adress       is:   \t{address}\r", $"{butInsert.Text} is done", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error is:\t\r {ex.Message}\t\r {ex.Data}", $"{butInsert.Text} is error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Box_House_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading) return;
            if (Box_House.SelectedItem is House house)
            {
                textName.Text = house.HouseName ?? string.Empty;
                textAdress.Text = house.Address ?? string.Empty;
            }
        }

        private void butClear_Click(object sender, EventArgs e)
        {
            RefreshData();
            Clear();
        }
    }
}