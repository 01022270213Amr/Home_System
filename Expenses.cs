using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Home_System
{
    public partial class Expenses : Form
    {
        private readonly Houses_SystemEntities houses_ = new Houses_SystemEntities();
        private readonly ExpenseCategories expense_ = new ExpenseCategories();
        private readonly Houses houses = new Houses();

        // On/off switch for each event (true = on, false = off)
        private bool _onInsert = true;
        private bool _onUpdate = true;
        private bool _onDelete = true;
        private bool _onClear = true;
        private bool _onExpenseChanged = true;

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

        // Builds the message text from the current inputs (call it before Clear)
        private string BuildSummary(string action, int? expenseId)
        {
            var house = Box_House.SelectedItem as House;
            var category = Box_Category.SelectedItem as ExpenseCategory;

            var text = $"{action} is:\t\r";
            if (expenseId.HasValue)
                text += $"Expense  Id   is: \t{expenseId.Value}\r";

            text += $"House    Name is: \t{house?.HouseName}\r" +
                    $"Category Name is: \t{category?.CategoryName}\r" +
                    $"Description   is: \t{textDescription.Text}\r" +
                    $"Amount        is: \t{textAmount.Value:c}\r" +
                    $"Date Expense  is: \t{dateExpense.Value}";
            return text;
        }

        private void butInsert_Click(object sender, EventArgs e)
        {
            if (!_onInsert) return;

            try
            {
                if (Box_House.SelectedValue == null || Box_Category.SelectedValue == null)
                {
                    MessageBox.Show($"Please choose a {houses.Text.ToLower()} and {expense_.Text.ToLower()}.", "Invaled input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var summary = BuildSummary(butInsert.Text, null);

                houses_.Insert_Expenses(
                    (int)Box_House.SelectedValue,
                    (int)Box_Category.SelectedValue,
                    textDescription.Text,
                    textAmount.Value,
                    dateExpense.Value);

                GetCol();
                GetTabel();
                Clear();

                MessageBox.Show(summary, $"{butInsert.Text} is done", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error is:\t\r {ex.Message}\t\r {ex.Data}", $"{butInsert.Text} is error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void butUpdate_Click(object sender, EventArgs e)
        {
            if (!_onUpdate) return;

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
                var summary = BuildSummary(butUpdate.Text, EX);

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

                MessageBox.Show(summary, $"{butUpdate.Text} is done", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error is:\t\r {ex.Message}\t\r {ex.Data}", $"{butUpdate.Text} is error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void butDelete_Click(object sender, EventArgs e)
        {
            if (!_onDelete) return;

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
                var summary = BuildSummary(butDelete.Text, EX);

                houses_.Delete_Expenses(EX);

                GetCol();
                GetTabel();
                Clear();

                MessageBox.Show(summary, $"{butDelete.Text} is done", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error is:\t\r {ex.Message}\t\r {ex.Data}", $"{butDelete.Text} is error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Box_Expense_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_onExpenseChanged) return;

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
            if (!_onClear) return;

            GetCol();
            GetTabel();
            Clear();
        }
    }
}