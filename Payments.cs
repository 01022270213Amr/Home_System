using System;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Home_System
{
    public partial class Payments : Form
    {
        private readonly Date date1 = new Date();

        private const string DateFormat = "yyyy-MM-dd hh:mm:ss tt";
        private bool _loading;
        private DateTime _selectedDate;

        // On/off switch for each EventArgs event (true = on, false = off)
        private bool _onInsert = true;
        private bool _onUpdate = true;
        private bool _onDelete = true;
        private bool _onClear = true;
        private bool _onPaymentChanged = true;
        private bool _onDateBoxes = true;

        private DateTime SelectedDate
        {
            get { return _selectedDate; }
            set
            {
                _selectedDate = value;
                ShowDate();
            }
        }

        public Payments()
        {
            InitializeComponent();

            textAmount.DecimalPlaces = 2;
            textAmount.Minimum = 0;
            textAmount.Maximum = 999999999;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            lodeDate();

            foreach (var box in new[] { Box_Date, Box_Manth, Box_year, Box_Houers, Box_Mentes, Box_tt })
                box.SelectionChangeCommitted += DateBoxes_Changed;

            Reload();
        }

        private void DateBoxes_Changed(object sender, EventArgs e)
        {
            if (!_onDateBoxes) return;
            SetDateFromBoxes();
        }

        private void lodeDate()
        {
            Box_Date.DataSource = date1.DayList();
            Box_Manth.DataSource = date1.MonthList();
            Box_year.DataSource = date1.yearList();
            Box_Houers.DataSource = date1.HouerList();
            Box_Mentes.DataSource = date1.MintesList();
            Box_tt.DataSource = date1.TTList();
        }

        private void SetDateFromBoxes()
        {
            int year = (int)Box_year.SelectedItem;
            int month = (int)Box_Manth.SelectedItem;
            int day = Math.Min((int)Box_Date.SelectedItem, DateTime.DaysInMonth(year, month));
            int hour = (int)Box_Houers.SelectedItem % 12;
            if ((string)Box_tt.SelectedItem == "PM") hour += 12;
            int minute = int.Parse((string)Box_Mentes.SelectedItem);

            SelectedDate = new DateTime(year, month, day, hour, minute, 0);
        }

        private void ShowDate()
        {
            DateTime d = SelectedDate;

            pickPayment.Text = d.ToString(DateFormat, CultureInfo.InvariantCulture);

            Box_year.SelectedItem = d.Year;
            Box_Manth.SelectedItem = d.Month;
            Box_Date.SelectedItem = d.Day;
            Box_Houers.SelectedItem = d.Hour % 12 == 0 ? 12 : d.Hour % 12;
            Box_Mentes.SelectedItem = d.ToString("mm");
            Box_tt.SelectedItem = d.Hour < 12 ? "AM" : "PM";
        }

        private void LoadCombos()
        {
            using (var db = new Houses_SystemEntities())
            {
                Box_Payment.DisplayMember = "PaymentID";
                Box_Payment.ValueMember = "PaymentID";
                Box_Payment.DataSource = db.Payments.AsNoTracking().ToList();

                Box_Member.DisplayMember = "Full_Name";
                Box_Member.ValueMember = "MemberID";
                Box_Member.DataSource = db.FamilyMembers.AsNoTracking().ToList();

                Box_Bill.DisplayMember = "BillID";
                Box_Bill.ValueMember = "BillID";
                Box_Bill.DataSource = db.Bills.AsNoTracking().ToList();
            }
        }

        private void LoadGrid()
        {
            using (var db = new Houses_SystemEntities())
            {
                dataPayment.DataSource = db.Payments.Select(p => new
                {
                    p.PaymentID,
                    p.BillID,
                    p.FamilyMember.Full_Name,
                    p.AmountPaid,
                    p.PaymentMethod,
                    p.PaymentDate,
                    p.Notes
                }).ToList();
            }
        }

        private void ClearInputs()
        {
            textAmount.Value = 0;
            textMethod.Clear();
            textNotes.Clear();
            SelectedDate = DateTime.Now;
        }

        private void Reload()
        {
            _loading = true;
            try
            {
                LoadCombos();
                Box_Payment.SelectedIndex = -1;
                LoadGrid();
                ClearInputs();
            }
            finally
            {
                _loading = false;
            }
        }

        private bool HasBillAndMember()
        {
            return Box_Bill.SelectedValue != null && Box_Member.SelectedValue != null;
        }

        private static void ShowWarning(string message)
        {
            MessageBox.Show(message, "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private bool Confirm(string action)
        {
            return MessageBox.Show(action + " this payment?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        private string BuildSummary(string action, int? paymentId)
        {
            var nl = Environment.NewLine;
            var text = action + " is:" + nl +
                       "Member name: " + Box_Member.Text + nl +
                       "Bill id: " + Box_Bill.Text + nl;

            if (paymentId.HasValue)
                text += "Payment id: " + paymentId.Value + nl;

            text += "Amount: " + textAmount.Value.ToString("C", CultureInfo.CurrentCulture) + nl +
                    "Date: " + pickPayment.Text + nl +
                    "Method: " + textMethod.Text + nl +
                    "Notes: " + textNotes.Text;
            return text;
        }

        private void RunAction(string action, int? paymentId, Action<Houses_SystemEntities> work)
        {
            try
            {
                var summary = BuildSummary(action, paymentId);

                using (var db = new Houses_SystemEntities())
                {
                    work(db);
                }

                Reload();
                MessageBox.Show(summary, action + " is done",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.GetBaseException().Message, action + " is error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void butInsert_Click(object sender, EventArgs e)
        {
            if (!_onInsert) return;

            if (!HasBillAndMember())
            {
                ShowWarning("Please choose a bill and a family member.");
                return;
            }

            RunAction(butInsert.Text, null, db => db.insert_Payment(
                (int)Box_Bill.SelectedValue,
                (int)Box_Member.SelectedValue,
                textAmount.Value,
                SelectedDate,
                textMethod.Text,
                textNotes.Text));
        }

        private void butUpdate_Click(object sender, EventArgs e)
        {
            if (!_onUpdate) return;

            if (Box_Payment.SelectedValue == null || !HasBillAndMember())
            {
                ShowWarning("Please choose a payment, a bill and a family member.");
                return;
            }

            if (!Confirm(butUpdate.Text)) return;

            int paymentId = (int)Box_Payment.SelectedValue;

            RunAction(butUpdate.Text, paymentId, db => db.Update_Payment(
                paymentId,
                (int)Box_Bill.SelectedValue,
                (int)Box_Member.SelectedValue,
                textAmount.Value,
                SelectedDate,
                textMethod.Text,
                textNotes.Text));
        }

        private void butDelete_Click(object sender, EventArgs e)
        {
            if (!_onDelete) return;

            if (Box_Payment.SelectedValue == null)
            {
                ShowWarning("Please choose a payment.");
                return;
            }

            if (!Confirm(butDelete.Text)) return;

            int paymentId = (int)Box_Payment.SelectedValue;

            RunAction(butDelete.Text, paymentId, db => db.Delete_Payment(paymentId));
        }

        private void butClear_Click(object sender, EventArgs e)
        {
            if (!_onClear) return;

            Reload();
        }

        private void Box_Payment_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_onPaymentChanged) return;
            if (_loading) return;
            if (!(Box_Payment.SelectedValue is int id)) return;

            using (var db = new Houses_SystemEntities())
            {
                var p = db.Payments.AsNoTracking().FirstOrDefault(x => x.PaymentID == id);
                if (p == null) return;

                Box_Bill.SelectedValue = p.BillID;
                Box_Member.SelectedValue = p.MemberID;

                var amount = Convert.ToDecimal((object)p.AmountPaid);
                textAmount.Value = Math.Min(Math.Max(amount, textAmount.Minimum), textAmount.Maximum);

                textMethod.Text = p.PaymentMethod;
                textNotes.Text = p.Notes;

                SelectedDate = p.PaymentDate as DateTime? ?? DateTime.Now;
            }
        }
    }
}