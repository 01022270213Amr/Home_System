using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Home_System
{
    public partial class Budgets : Form
    {
        private readonly Houses_SystemEntities houses_ = new Houses_SystemEntities();
        private readonly Houses houses = new Houses();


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
            Box_year.SelectedIndexChanged += (s, e) => { FillDays(); UpdateText(); };
            Box_Manth.SelectedIndexChanged += (s, e) => { FillDays(); UpdateText(); };
            Box_Date.SelectedIndexChanged += (s, e) => UpdateText();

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
            } ).ToList();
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

            Box_year.SelectedItem = DateTime.Today.Year;
            Box_Manth.SelectedItem = DateTime.Today.Month;
            Box_Date.SelectedItem = DateTime.Today.Day;
            textAmount.Maximum = Convert.ToInt64(houses_.Budgets.Sum(p => p.BudgetAmount));
            
            FillYears();
            FillMonths();
            FillDays();
            
            Box_year.SelectedIndexChanged += (s, e) => { FillDays(); UpdateText(); };
            Box_Manth.SelectedIndexChanged += (s, e) => { FillDays(); UpdateText(); };
            Box_Date.SelectedIndexChanged += (s, e) => UpdateText();

            UpdateText();
            GetCol();
            GetTabel();
            Cleate();
        }

        private void FillYears()
        {
            for (int i = 1973; i <= DateTime.Today.Year; i++)
                Box_year.Items.Add(i);
        }

        private void FillMonths()
        {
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
                Box_Budget.SelectedValue = BudgetId;   // keep the same bill selected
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
                Box_Budget.SelectedValue = BudgetId;   // keep the same bill selected
                GetTabel();
                GetDate();
                Cleate();

                var house = Box_House.SelectedItem as House;
                var Bud = Box_Budget.SelectedItem as Budget;

                MessageBox.Show($"{butDelete.Text} is :-\n" +
                       $"Budget id is \t{Bud.BudgetID}\n" +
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
            Box_year.SelectedItem = DateTime.Today.Year;
            Box_Manth.SelectedItem = DateTime.Today.Month;
            Box_Date.SelectedItem = DateTime.Today.Day;
            
            FillYears();
            FillMonths();
            FillDays();
            UpdateText();
        }

        private void butClear_Click(object sender, EventArgs e)
        {
            ResetDate();
            GetCol();
            GetTabel();
            Cleate();
        }
    }
}
