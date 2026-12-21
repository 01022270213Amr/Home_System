using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Home_System
{
    public partial class Budgets : Form
    {
        private readonly Houses_SystemEntities houses_ = new Houses_SystemEntities();
        private readonly Houses houses = new Houses();

        // On/off switch for each event (true = on, false = off)
        private bool _onInsert = true;
        private bool _onUpdate = true;
        private bool _onDelete = true;
        private bool _onClear = true;
        private bool _onBudgetChanged = true;
        private bool _onYearChanged = true;
        private bool _onMonthChanged = true;
        private bool _onDayChanged = true;

        private void GetCol()
        {
            Box_House.DataSource = null;
            Box_House.DataSource = houses_.Houses.AsNoTracking().ToList();
            Box_House.DisplayMember = "HouseName";
            Box_House.ValueMember = "HouseID";

            Box_Budget.DataSource = null;
            Box_Budget.DataSource = houses_.Budgets.AsNoTracking().ToList();
            Box_Budget.DisplayMember = "BudgetMonth";
            Box_Budget.ValueMember = "BudgetID";
        }

        private void GetDate()
        {
            FillYears();
            FillMonths();
            Box_year.SelectedItem = DateTime.Today.Year;
            Box_Manth.SelectedItem = DateTime.Today.Month;
            FillDays();
            Box_Date.SelectedItem = DateTime.Today.Day;

            UpdateText();
        }

        private void GetTabel()
        {
            dataBudget.DataSource = null;
            dataBudget.DataSource = houses_.Budgets.Select(b => new
            {
                b.House.HouseName,
                b.BudgetMonth,
                b.BudgetAmount,
            }).ToList();
        }

        private void Cleate()
        {
            Box_Budget.SelectedValue = 1;
            textMonth.Text = DateTime.Now.ToString("yyyy-MM-dd");
            textAmount.Text = "0.00";
        }

        public Budgets()
        {
            InitializeComponent();

            textAmount.Maximum = Convert.ToInt64(houses_.Budgets.Sum(p => p.BudgetAmount));

            FillYears();
            FillMonths();
            Box_year.SelectedItem = DateTime.Today.Year;
            Box_Manth.SelectedItem = DateTime.Today.Month;
            FillDays();
            Box_Date.SelectedItem = DateTime.Today.Day;

            // wired once here, not inside GetDate
            Box_year.SelectedIndexChanged += Box_year_Changed;
            Box_Manth.SelectedIndexChanged += Box_Manth_Changed;
            Box_Date.SelectedIndexChanged += Box_Date_Changed;

            UpdateText();
            GetCol();
            GetTabel();
            Cleate();
        }

        private void Box_year_Changed(object sender, EventArgs e)
        {
            if (!_onYearChanged) return;
            FillDays();
            UpdateText();
        }

        private void Box_Manth_Changed(object sender, EventArgs e)
        {
            if (!_onMonthChanged) return;
            FillDays();
            UpdateText();
        }

        private void Box_Date_Changed(object sender, EventArgs e)
        {
            if (!_onDayChanged) return;
            UpdateText();
        }

        private void FillYears()
        {
            Box_year.Items.Clear();
            for (int i = 1973; i <= DateTime.Today.Year; i++)
                Box_year.Items.Add(i);
        }

        private void FillMonths()
        {
            Box_Manth.Items.Clear();
            for (int i = 1; i <= 12; i++)
                Box_Manth.Items.Add(i);
        }

        private void FillDays()
        {
            int year = Box_year.SelectedItem is int y ? y : DateTime.Today.Year;
            int month = Box_Manth.SelectedItem is int m ? m : DateTime.Today.Month;
            int days = DateTime.DaysInMonth(year, month);

            int? previousDay = Box_Date.SelectedItem as int?;

            Box_Date.Items.Clear();
            for (int i = 1; i <= days; i++)
                Box_Date.Items.Add(i);

            // keep the old day if it still exists (e.g. 31 -> Feb becomes 28)
            if (previousDay.HasValue)
                Box_Date.SelectedItem = Math.Min(previousDay.Value, days);
        }

        private void UpdateText()
        {
            if (Box_year.SelectedItem != null &&
                Box_Manth.SelectedItem != null &&
                Box_Date.SelectedItem != null)
            {
                textMonth.Text = $"{Box_year.SelectedItem}-{Box_Manth.SelectedItem}-{Box_Date.SelectedItem}";
            }
        }

        private void butInsert_Click(object sender, EventArgs e)
        {
            if (!_onInsert) return;

            try
            {
                houses_.insert_Budget((int)Box_House.SelectedValue, Convert.ToDateTime(textMonth.Text), Convert.ToDecimal(textAmount.Value));

                var house = Box_House.SelectedItem as House;
                GetCol();
                GetTabel();
                GetDate();
                Cleate();

                MessageBox.Show($"{butInsert.Text} is :-\n" +
                    $"House is : \t{house?.HouseName}\n" +
                    $"Manth is : \t{textMonth.Text:MMMM yyyy}\n" +
                    $"Amount is: \t{textAmount.Value:c}", $"{butInsert.Text} is done", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                if (Box_Budget.SelectedValue == null || Box_House.SelectedValue == null)
                {
                    MessageBox.Show($"Please choose a {this.Text.ToLower()} and {houses.Text.ToLower()}.", "Invaled input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int BudgetId = (int)Box_Budget.SelectedValue;

                houses_.Update_Budget(BudgetId, (int)Box_House.SelectedValue, Convert.ToDateTime(textMonth.Text), Convert.ToDecimal(textAmount.Value));

                GetCol();
                Box_Budget.SelectedValue = BudgetId;   // keep the same budget selected
                GetTabel();
                GetDate();
                Cleate();

                var house = Box_House.SelectedItem as House;
                var Bud = Box_Budget.SelectedItem as Budget;

                MessageBox.Show($"{butUpdate.Text} is :-\n" +
                       $"Budget id is \t{Bud.BudgetID}\n" +
                       $"House is :   \t{house?.HouseName}\n" +
                       $"Manth is :   \t{textMonth.Text:MMMM yyyy}\n" +
                       $"Amount is:   \t{textAmount.Value:c}", $"{butUpdate.Text} is done", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                if (Box_Budget.SelectedValue == null)
                {
                    MessageBox.Show($"Please choose a {this.Text.ToLower()} and {houses.Text.ToLower()}.", "Invaled input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int BudgetId = (int)Box_Budget.SelectedValue;

                houses_.Delete_Budget(BudgetId);

                GetCol();
                Box_Budget.SelectedValue = BudgetId;
                GetTabel();
                GetDate();
                Cleate();

                var house = Box_House.SelectedItem as House;
                var Bud = Box_Budget.SelectedItem as Budget;

                MessageBox.Show($"{butDelete.Text} is :-\n" +
                       $"Budget id is \t{Bud?.BudgetID}\n" +
                       $"House is :   \t{house?.HouseName}\n" +
                       $"Manth is :   \t{textMonth.Text:MMMM yyyy}\n" +
                       $"Amount is:   \t{textAmount.Value:c}", $"{butDelete.Text} is done", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error is:\t\r {ex.Message}\t\r {ex.Data}", $"{butDelete.Text} is error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Box_Budget_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_onBudgetChanged) return;

            if (Box_Budget.SelectedValue == null) return;
            if (!(Box_Budget.SelectedItem is Budget budget)) return;

            if (budget.HouseID.HasValue)
                Box_House.SelectedValue = budget.HouseID.Value;
            else
                Box_House.SelectedIndex = -1;

            textMonth.Text = budget.BudgetMonth?.ToString("yyyy-MM-dd") ?? string.Empty;
            textAmount.Value = (decimal)budget.BudgetAmount;
        }

        private void ResetDate()
        {
            FillYears();
            FillMonths();
            Box_year.SelectedItem = DateTime.Today.Year;
            Box_Manth.SelectedItem = DateTime.Today.Month;
            FillDays();
            Box_Date.SelectedItem = DateTime.Today.Day;
            UpdateText();
        }

        private void butClear_Click(object sender, EventArgs e)
        {
            if (!_onClear) return;

            ResetDate();
            GetCol();
            GetTabel();
            Cleate();
        }
    }
}