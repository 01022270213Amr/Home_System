using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Home_System
{
    public partial class FamilyMembers : Form
    {
        private readonly Houses_SystemEntities houses_ = new Houses_SystemEntities();
        private bool _isLoading;

        public FamilyMembers()
        {
            InitializeComponent();
            RefreshData();
            Clear();
        }

        // Single O(H + M) pass: 1 query for Houses, 1 query for FamilyMembers, O(1) dictionary lookup for the grid.
        private void RefreshData()
        {
            _isLoading = true;
            try
            {
                var housesList = houses_.Houses.AsNoTracking().ToList();
                var membersList = houses_.FamilyMembers.AsNoTracking().ToList();

                var houseNames = housesList.ToDictionary(h => h.HouseID, h => h.HouseName);

                Box_House.DisplayMember = "HouseName";
                Box_House.ValueMember = "HouseID";
                Box_House.DataSource = housesList;

                Box_Member.DisplayMember = "Full_Name";
                Box_Member.ValueMember = "MemberID";
                Box_Member.DataSource = membersList;

                dataFamily.DataSource = membersList.Select(f => new
                {
                    HouseName = f.HouseID.HasValue && houseNames.TryGetValue(f.HouseID.Value, out var name) ? name : string.Empty,
                    f.Full_Name,
                    f.Phone,
                    f.Relationship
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
                Box_Member.SelectedIndex = -1;
                textName.Text = string.Empty;
                textPhone.Text = string.Empty;
                textRelationship.Text = string.Empty;
            }
            finally
            {
                _isLoading = false;
            }
        }

        private void butinsert_Click(object sender, EventArgs e)
        {
            try
            {
                if (Box_House.SelectedValue == null)
                {
                    MessageBox.Show("Please choose a house.", "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int houseId = (int)Box_House.SelectedValue;
                var houseName = (Box_House.SelectedItem as House)?.HouseName ?? string.Empty;
                string fullName = textName.Text;
                string phone = textPhone.Text;
                string relationship = textRelationship.Text;

                houses_.Insert_FamilyMembers(houseId, fullName, phone, relationship);
                RefreshData();
                Clear();

                MessageBox.Show($"{butinsert.Text} is:\t\r" +
                    $"House Name   is: \t{houseName}\r" +
                    $"Full Name    is:  \t{fullName}\r" +
                    $"Phone        is:   \t{phone}\r" +
                    $"Relationship is:    \t{relationship}", $"{butinsert.Text} is done", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error is:\t\r {ex.Message}\t\r {ex.Data}", $"{butinsert.Text} is error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void butUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (Box_Member.SelectedValue == null || Box_House.SelectedValue == null)
                {
                    MessageBox.Show($"Please choose a {this.Text.ToLower()} and house.", "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show($"{butUpdate.Text} this {this.Text.ToLower()}?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                    return;

                int memberId = (int)Box_Member.SelectedValue;
                int houseId = (int)Box_House.SelectedValue;
                var houseName = (Box_House.SelectedItem as House)?.HouseName ?? string.Empty;
                string fullName = textName.Text;
                string phone = textPhone.Text;
                string relationship = textRelationship.Text;

                houses_.Update_FamilyMembers(memberId, houseId, fullName, phone, relationship);

                RefreshData();
                Clear();

                MessageBox.Show($"{butUpdate.Text} is:\t\r" +
                    $"Member ID    is:  \t{memberId}\r" +
                    $"House Name   is:   \t{houseName}\r" +
                    $"Full Name    is:    \t{fullName}\r" +
                    $"Phone        is:     \t{phone}\r" +
                    $"Relationship is:      \t{relationship}", $"{butUpdate.Text} is done", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error is:\t\r {ex.Message}\t\r {ex.Data}", $"{butUpdate.Text} is error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void butDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (Box_Member.SelectedValue == null)
                {
                    MessageBox.Show($"Please choose a {this.Text.ToLower()}.", "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show($"{butDelete.Text} this {this.Text.ToLower()}?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                    return;

                int memberId = (int)Box_Member.SelectedValue;
                var houseName = (Box_House.SelectedItem as House)?.HouseName ?? string.Empty;
                string fullName = textName.Text;
                string phone = textPhone.Text;
                string relationship = textRelationship.Text;

                houses_.Delete_FamilyMembers(memberId);

                RefreshData();
                Clear();

                MessageBox.Show($"{butDelete.Text} is:\t\r" +
                   $"Member ID    is: \t{memberId}\r" +
                   $"House Name   is:  \t{houseName}\r" +
                   $"Full Name    is:   \t{fullName}\r" +
                   $"Phone        is:    \t{phone}\r" +
                   $"Relationship is:     \t{relationship}", $"{butDelete.Text} is done", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error is:\t\r {ex.Message}\t\r {ex.Data}", $"{butDelete.Text} is error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Box_Member_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading || Box_Member.SelectedValue == null) return;
            if (!(Box_Member.SelectedItem is FamilyMember member)) return;

            if (Box_House.DataSource != null)
            {
                if (member.HouseID.HasValue)
                    Box_House.SelectedValue = member.HouseID.Value;
                else
                    Box_House.SelectedIndex = -1;
            }

            textName.Text = member.Full_Name ?? string.Empty;
            textPhone.Text = member.Phone ?? string.Empty;
            textRelationship.Text = member.Relationship ?? string.Empty;
        }

        private void butClear_Click(object sender, EventArgs e)
        {
            RefreshData();
            Clear();
        }
    }
}