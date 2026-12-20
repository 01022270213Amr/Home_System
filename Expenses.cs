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
    public partial class Expenses : Form
    {
        private readonly Houses_SystemEntities houses_ = new Houses_SystemEntities();
        private readonly ExpenseCategories expense_ = new ExpenseCategories();
        private readonly Houses houses = new Houses();


        private void GetCol()
        {
            Box_House.DataSource = null;
            Box_House.DisplayMember = "HouseName";
            Box_House.ValueMember = "HouseID";
            Box_House.DataSource = houses_.Houses.AsNoTracking().ToList();

            Box_Category.DataSource = null;
            Box_Category.DisplayMember = "CategoryName";
            Box_Category.ValueMember = "CategoryID";
            Box_Category.DataSource = houses_.ExpenseCategories.AsNoTracking().ToList();

            Box_Expense.DataSource = null;
            Box_Expense.DisplayMember = "Description";
            Box_Expense.ValueMember = "ExpenseID";
            Box_Expense.DataSource = houses_.Expenses.AsNoTracking().ToList();
        }

        private void GetTabel()
        {
            dataExpenses.DataSource = null;
            dataExpenses.DataSource = houses_.Expenses.Select(E => new 
            {
                E.House.HouseName,
                E.ExpenseCategory.CategoryName,
                E.Description,
                E.Amount,
                E.ExpenseDate,
            }).ToList();
        }

        private void Clear()
        {
            Box_Expense.SelectedValue = 1;
            Box_House.SelectedValue = 1;
            Box_Category.SelectedValue = 1;
            textDescription.Text = string.Empty;
            textAmount.Value = 0;
            dateExpense.Value = DateTime.Now; 
        }

        public Expenses()
        {
            InitializeComponent();
            textAmount.Maximum = Convert.ToInt64(houses_.Expenses.Sum(E => E.Amount));
            GetCol();
            GetTabel();
            Clear();
        }

        private void butInsert_Click(object sender, EventArgs e)
        {
            try
            {
                if (Box_House.SelectedValue == null || Box_Category.SelectedValue == null)
                {
                    MessageBox.Show($"Please choose a {houses.Text.ToLower()} and {expense_.Text.ToLower()}.", "Invaled input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                houses_.Insert_Expenses(
                    (int)Box_House.SelectedValue,
                    (int)Box_Category.SelectedValue,
                    textDescription.Text,
                    textAmount.Value,
                    dateExpense.Value);

                GetCol();
                GetTabel();
                Clear();

                var house = Box_House.SelectedItem as House;
                var category = Box_Category.SelectedItem as ExpenseCategory;

                MessageBox.Show($"{butInsert.Text} is:\t\r" +
                    $"House    Name is: \t{house.HouseName}\r" +
                    $"Category Name is: \t{category.CategoryName}\r" +
                    $"Description   is: \t{textDescription.Text:50}\r" +
                    $"Amount        is: \t{textAmount.Value:c}\r" +
                    $"Date Expense  is: \t{dateExpense.Value}", $"{butInsert.Text} is done", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                if (Box_Expense.SelectedValue == null || Box_House.SelectedValue == null || Box_Category.SelectedValue == null)
                {
                    MessageBox.Show($"Please choose an {this.Text.ToLower()}, {houses.Text.ToLower()}, and {expense_.Text.ToLower()}.", "Invaled input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }


                if (MessageBox.Show($"{butUpdate.Text} this {this.Text.ToLower()}?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                    return;

                int EX = (int)Box_Expense.SelectedValue;

                houses_.Update_Expenses(
                    EX,
                    (int)Box_House.SelectedValue,
                    (int)Box_Category.SelectedValue,
                    textDescription.Text,
                    textAmount.Value,
                    dateExpense.Value);

                GetCol();
                Box_Expense.SelectedValue = EX;
                GetTabel();
                Clear();

                var expense = Box_Expense.SelectedItem as Expens;
                var house = Box_House.SelectedItem as House;
                var category = Box_Category.SelectedItem as ExpenseCategory;

                MessageBox.Show($"{butUpdate.Text} is:\t\r" +
                    $"Expense  Id   is: \t{expense.ExpenseID}\r" +
                    $"House    Name is: \t{house.HouseName}\r" +
                    $"Category Name is: \t{category.CategoryName}\r" +
                    $"Description   is: \t{textDescription.Text:50}\r" +
                    $"Amount        is: \t{textAmount.Value:c}\r" +
                    $"Date Expense  is: \t{dateExpense.Value}", $"{butUpdate.Text} is done", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                if (Box_Expense.SelectedValue == null)
                {
                    MessageBox.Show($"Please choose an {this.Text.ToLower()}.", "Invaled input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show($"{butDelete.Text} this {this.Text.ToLower()}?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                    return;

                int EX = (int)Box_Expense.SelectedValue;

                houses_.Delete_Expenses(EX);

                GetCol();
                GetTabel();
                Clear();

                var expense = Box_Expense.SelectedItem as Expens;
                var house = Box_House.SelectedItem as House;
                var category = Box_Category.SelectedItem as ExpenseCategory;

                MessageBox.Show($"{butDelete.Text} is:\t\r" +
                    $"Expense  Id   is: \t{expense.ExpenseID}\r" +
                    $"House    Name is: \t{house.HouseName}\r" +
                    $"Category Name is: \t{category.CategoryName}\r" +
                    $"Description   is: \t{textDescription.Text:50}\r" +
                    $"Amount        is: \t{textAmount.Value:c}\r" +
                    $"Date Expense  is: \t{dateExpense.Value}", $"{butDelete.Text} is done", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error is:\t\r {ex.Message}\t\r {ex.Data}", $"{butInsert.Text} is error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Box_Expense_SelectedIndexChanged(object sender, EventArgs e)
        {
                if (Box_Expense.SelectedValue == null) return;
                if (!(Box_Expense.SelectedItem is Expens exp)) return;

                if (Box_House.DataSource != null)
                    Box_House.SelectedValue = exp.HouseID;

                if (Box_Category.DataSource != null)
                    Box_Category.SelectedValue = exp.CategoryID;

                textDescription.Text = exp.Description ?? string.Empty;
                textAmount.Text = exp.Amount.ToString();

                if (exp.ExpenseDate >= dateExpense.MinDate && exp.ExpenseDate <= dateExpense.MaxDate)
                    dateExpense.Value = exp.ExpenseDate;
        }

        private void butClear_Click(object sender, EventArgs e)
        {
            GetCol();
            GetTabel();
            Clear();
        }
    }
}
