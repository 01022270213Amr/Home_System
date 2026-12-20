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
    public partial class ExpenseCategories : Form
    {
        private readonly Houses_SystemEntities houses_ = new Houses_SystemEntities();

        private void GetCol()
        {
            Box_Category.DataSource = null;
            Box_Category.DataSource = houses_.ExpenseCategories.ToList();
            Box_Category.DisplayMember = "CategoryName";
            Box_Category.ValueMember = "CategoryID";
        }

        private void Cleear() 
        {
            Box_Category.SelectedValue = 1;
            textName.Text = string.Empty;
        }

        private void GetTable()
        {
            dataCategories.DataSource = null;
            dataCategories.DataSource = houses_.ExpenseCategories.Select(c => new
            {
                c.CategoryID,
                c.CategoryName
            }).ToList();
        }

        public ExpenseCategories()
        {
            InitializeComponent();
            GetCol();
            GetTable();
            Cleear();
        }

        private void butInsert_Click(object sender, EventArgs e)
        {
            try
            {
                houses_.insert_Categories(textName.Text);
                GetCol();
                GetTable();
                Cleear();

                MessageBox.Show($"{butInsert.Text} is:\t\r" +
                    $"Category Name is:\t{textName.Text}", $"{butInsert.Text} is done", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) 
            {
                MessageBox.Show($"Error is:\t\r {ex.Message}\t\r {ex.Data}", $"{butInsert.Text} is error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void butUpdate_Click(object sender, EventArgs e)
        {
            try 
            {
                if (Box_Category.SelectedValue == null)
                {
                    MessageBox.Show($"Please choose a {this.Text.ToLower()}.","Invaled input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var Cat = (int)Box_Category.SelectedValue;
                houses_.Update_Categories(Cat, textName.Text);

                GetCol();
                Box_Category.SelectedValue = Cat;
                GetTable();
                Cleear();

                var category = Box_Category.SelectedItem as ExpenseCategory;

                MessageBox.Show($"{butDelete.Text} is:\t\r" +
                       $"Category ID   is:\t{category.CategoryName}\r" +
                       $"Category Name is:\t{textName.Text}", $"{butDelete.Text} is done", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) 
            {
                MessageBox.Show($"Error is:\t\r {ex.Message}\t\r {ex.Data}", $"{butDelete.Text} is error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void butDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (Box_Category.SelectedValue == null)
                {
                    MessageBox.Show($"Please choose a {this.Text.ToLower()}.", "Invaled input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var Cat = (int)Box_Category.SelectedValue;

                houses_.Delete_Categories(Cat);

                GetCol();
                Box_Category.SelectedValue = Cat;
                GetTable();
                Cleear();
                var category = Box_Category.SelectedItem as ExpenseCategory;

                MessageBox.Show($"{butUpdate.Text} is:\t\r" +
                       $"Category ID   is:\t{category.CategoryName}\r" +
                       $"Category Name is:\t{textName.Text}", $"{butUpdate.Text} is done", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) 
            {
                MessageBox.Show($"Error is:\t\r {ex.Message}\t\r {ex.Data}", $"{butUpdate.Text} is error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Box_Category_SelectedIndexChanged(object sender, EventArgs e)
        {
                if (Box_Category.SelectedValue == null) return;
                if (!(Box_Category.SelectedItem is ExpenseCategory Categories)) return;

                textName.Text = Categories.CategoryName;
            
        }
    }
}
