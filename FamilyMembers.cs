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
    public partial class FamilyMembers : Form
    {
        private readonly Houses_SystemEntities houses_ = new Houses_SystemEntities();
        private readonly Houses houses = new Houses();

        private void GetCol()
        {
            Box_House.DataSource = null;
            Box_House.DisplayMember = "HouseName";
            Box_House.ValueMember = "HouseID";
            Box_House.DataSource = houses_.Houses.AsNoTracking().ToList();

            Box_Member.DataSource = null;
            Box_Member.DisplayMember = "Full_Name";
            Box_Member.ValueMember = "MemberID";
            Box_Member.DataSource = houses_.FamilyMembers.AsNoTracking().ToList();
        }

        private void GetTabel()
        {
            dataFamily.DataSource = null;
            dataFamily.DataSource = houses_.FamilyMembers.Select(f => new 
                {
                    f.House.HouseName,
                    f.Full_Name,
                    f.Phone,
                    f.Relationship
                }).ToList();
        }
        
        private void Clear() 
        {
            Box_House.SelectedValue = 1;
            Box_Member.SelectedValue = 1;
            textName.Text = string.Empty;
            textPhone.Text = string.Empty;
            textRelationship.Text = string.Empty;
        }

        public FamilyMembers()
        {
            InitializeComponent();
            GetCol();
            GetTabel();
            Clear();
        }

        private void butinsert_Click(object sender, EventArgs e)
        {
            try
            {
                if (Box_House.SelectedValue == null)
                {
                    MessageBox.Show($"Please choose a {houses.Text.ToLower()}.", "Invaled input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                houses_.Insert_FamilyMembers((int)Box_House.SelectedValue, textName.Text, textPhone.Text, textRelationship.Text);
                GetCol();
                GetTabel();
                Clear();

                var house = Box_House.SelectedItem as House;

                MessageBox.Show($"{butinsert.Text} is:\t\r" +
                    $"House Name   is: \t{house.HouseName}\r" +
                    $"Full Name    is:  \t{textName.Text}\r" +
                    $"Phone        is:   \t{textPhone.Text}\r" +
                    $"Relationship is:    \t{textRelationship.Text}", $"{butinsert.Text} is done", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                    MessageBox.Show($"Please choose a {this.Text.ToLower()} and {houses.Text.ToLower()}.", "Invaled input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show($"{butUpdate.Text} this {this.Text.ToLower()}?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                    return;

                int Member = (int)Box_Member.SelectedValue;

                houses_.Update_FamilyMembers(Member, (int)Box_House.SelectedValue, textName.Text, textPhone.Text, textRelationship.Text);

                GetCol();
                Box_Member.SelectedValue = Member;
                GetTabel();
                Clear();

                var house = Box_House.SelectedItem as House;
                var family = Box_Member.SelectedItem as FamilyMember;

                MessageBox.Show($"{butUpdate.Text} is:\t\r" +
                    $"Member ID    is:  \t{family.MemberID}\r" +
                    $"House Name   is:   \t{house.HouseName}\r" +
                    $"Full Name    is:    \t{textName.Text}\r" +
                    $"Phone        is:     \t{textPhone.Text}\r" +
                    $"Relationship is:      \t{textRelationship.Text}", $"{butUpdate.Text} is done", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                    MessageBox.Show($"Please choose a {this.Text.ToLower()}.","Invaled input",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show($"{butDelete.Text} this {this.Text.ToLower()}?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                    return;

                int Member = (int)Box_Member.SelectedValue;

                houses_.Delete_FamilyMembers(Member);

                GetCol();
                GetTabel();
                Clear();

                var family = Box_Member.SelectedItem as FamilyMember;
                var house = Box_House.SelectedItem as House;

                MessageBox.Show($"{butDelete.Text} is:\t\r" +
                   $"Member ID    is: \t{family.MemberID}\r" +
                   $"House Name   is:  \t{house.HouseName}\r" +
                   $"Full Name    is:   \t{textName.Text}\r" +
                   $"Phone        is:    \t{textPhone.Text}\r" +
                   $"Relationship is:     \t{textRelationship.Text}", $"{butDelete.Text} is done", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error is:\t\r {ex.Message}\t\r {ex.Data}", $"{butDelete.Text} is error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Box_Member_SelectedIndexChanged(object sender, EventArgs e)
        {
                if (Box_Member.SelectedValue == null) return;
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
            GetCol();
            GetTabel();
            Clear();
        }
    }
}
