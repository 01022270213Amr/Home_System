using Home_System;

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
    public partial class Bills : Form
    {
        private readonly Houses_SystemEntities houses_ = new Houses_SystemEntities();
        private readonly ExpenseCategories expense_ = new ExpenseCategories();
        private readonly Houses houses = new Houses();

        private void GetCol()
        {
            Box_House.DataSource = null;
            Box_House.DataSource = houses_.Houses.AsNoTracking().ToList();
            Box_House.DisplayMember = "HouseName";
            Box_House.ValueMember = "HouseID";

            Box_Category.DataSource = null;
            Box_Category.DataSource = houses_.ExpenseCategories.AsNoTracking().ToList();
            Box_Category.DisplayMember = "CategoryName";
            Box_Category.ValueMember = "CategoryID";

            Box_Bill.DataSource = null;
            Box_Bill.DataSource = houses_.Bills.AsNoTracking().ToList();
            Box_Bill.DisplayMember = "BillID";
            Box_Bill.ValueMember = "BillID";
        }

        private void Cleear() 
        {
            Box_Bill.SelectedValue = 1;
            Box_House.SelectedValue = 1;
            Box_Category.SelectedValue = 1;
            BillMonth.Value = DateTime.Now;
            Amount.Text = "0.00";
            DueDate.Value = DateTime.Now;
            Status.Text = string.Empty;

        }

        private bool IsInputValid(string actionName)
        {
            var missing = new List<string>();

            if (Box_Bill.SelectedValue == null) missing.Add(this.Text.ToLower());
            if (Box_House.SelectedValue == null) missing.Add(houses.Text.ToLower());
            if (Box_Category.SelectedValue == null) missing.Add(expense_.Text.ToLower());

            if (Amount.Value <= 0)
                missing.Add("an amount greater than zero");

            if (string.IsNullOrWhiteSpace(Status.Text))
                missing.Add("a status");

            if (missing.Count == 0)
                return true;

            MessageBox.Show(
                $"Please provide: {string.Join(", ", missing)}.",
                $"Invalid input in {actionName.ToLower()}",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return false;
        }

        private void GetTable()
        {
            DateBills.DataSource = null;
            DateBills.DataSource = houses_.Bills.Select(b => new
            {
                b.BillID,
                b.House.HouseName,
                b.ExpenseCategory.CategoryName,
                b.BillMonth,
                b.DueDate,
                b.Amount,
                b.Status
            }).ToList();

            DateBills.Columns["BillID"].Visible = false;   // optional, remove if you want to see it
            DateBills.Columns["BillMonth"].DefaultCellStyle.Format = "MMMM yyyy";
            DateBills.Columns["DueDate"].DefaultCellStyle.Format = "d";
            DateBills.Columns["Amount"].DefaultCellStyle.Format = "c";
        }

        public Bills()
        {
            InitializeComponent();
            Amount.Maximum = Convert.ToInt64(houses_.Bills.Sum(b => b.Amount));
            GetCol();
            GetTable();
            Cleear();
        }

        private void butInsert_Click(object sender, EventArgs e)
        {
            if (!IsInputValid(butInsert.Text))
                return;

            try
            {

                houses_.insert_Bills(
                     (int)Box_House.SelectedValue,
                     (int)Box_Category.SelectedValue,
                     BillMonth.Value,
                     Amount.Value,
                     DueDate.Value,
                     Status.Text);

                GetCol();
                GetTable();
                Cleear();

                var house = Box_House.SelectedItem as House;
                var category = Box_Category.SelectedItem as ExpenseCategory;

                MessageBox.Show($"{butInsert.Text} is :-\n" +
                    $"House is:    {house?.HouseName}\n" +
                    $"Category is: {category?.CategoryName}\n" +
                    $"Bill Month:  {BillMonth.Value:MMMM yyyy}\n" +
                    $"Amount:      {Amount.Value:N2}\n" +
                    $"Date is:     {DueDate.Value:dd/MM/yyyy}",
                    $"{butInsert.Text} is done",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
            catch (Exception ex) 
            {
                MessageBox.Show($"Error is:\t\r {ex.Message}\t\r {ex.Data}", $"{butInsert.Text} error type",MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void butUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (Box_Bill.SelectedValue == null || Box_House.SelectedValue == null || Box_Category.SelectedValue == null)
                {
                    MessageBox.Show($"Please choose a {this.Name.ToLower()}, {houses.Text.ToLower()} and {expense_.Text.ToLower()}.", "Invaled input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int billId = (int)Box_Bill.SelectedValue;

                houses_.Update_Bills(
                    billId,
                    (int)Box_House.SelectedValue,
                    (int)Box_Category.SelectedValue,
                    BillMonth.Value,
                    Amount.Value,
                    DueDate.Value,
                    Status.Text);

                GetCol();
                Box_Bill.SelectedValue = billId;   // keep the same bill selected
                GetTable();
                Cleear();

                var bill = Box_Bill.SelectedItem as Bill;
                var house = Box_House.SelectedItem as House;
                var category = Box_Category.SelectedItem as ExpenseCategory;

                MessageBox.Show($"{butUpdate.Text} is :-\n" +
                    $"Bill is:      {bill?.BillID}\n"+
                    $"House is:     {house?.HouseName}\n" +
                    $"Category is:  {category?.CategoryName}\n" +
                    $"Bill Month:   {BillMonth.Value:MMMM yyyy}\n" +
                    $"Amount:       {Amount.Value:c}\n" +
                    $"Date is:      {DueDate.Value:dd/MM/yyyy}",
                    $"{butUpdate.Text} is done", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error is:\t\r {ex.Message}\t\r {ex.Data}", $"{butUpdate.Text} error type", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void butDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (Box_Bill.SelectedValue == null)
                {
                    MessageBox.Show($"Please choose a {this.Name.ToLower()}.", "Invaled input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show($"{butDelete.Text} this {this.Name.ToLower()}?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                    return;

                houses_.Delete_Bill((int)Box_Bill.SelectedValue);

                GetCol();
                GetTable();
                Cleear();

                var bill = Box_Bill.SelectedItem as Bill;
                var house = Box_House.SelectedItem as House;
                var category = Box_Category.SelectedItem as ExpenseCategory;

                MessageBox.Show($"{butDelete.Text} is :-\n" +
                       $"Bill is:     {bill?.BillID}\n" +
                       $"House is:    {house?.HouseName}\n" +
                       $"Category is: {category?.CategoryName}\n" +
                       $"Bill Month:  {BillMonth.Value:MMMM yyyy}\n" +
                       $"Amount:      {Amount.Value:c}\n" +
                       $"Date is:     {DueDate.Value:dd/MM/yyyy}",
                       $"{butDelete.Text} is done", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error is:\t\r {ex.Message}\t\r {ex.Data}", $"{butDelete.Text} error type", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Box_Bill_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Box_Bill.SelectedValue == null) return;
            if (!(Box_Bill.SelectedItem is Bill bill)) return;

            Box_House.SelectedValue = bill.HouseID;
            Box_Category.SelectedValue = bill.CategoryID;
            BillMonth.Value = bill.BillMonth;
            Amount.Value = (decimal)bill.Amount;
            DueDate.Value = bill.DueDate ?? DateTime.Today;
            Status.Text = bill.Status;
        }

        private void butClear_Click(object sender, EventArgs e)
        {
            GetCol();
            GetTable();
            Cleear();
        }
    }
}
