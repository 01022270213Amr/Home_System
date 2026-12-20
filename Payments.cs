using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Home_System
{
    public partial class Payments : Form
    {
        private const string DateFormat = "yyyy-MM-dd hh:mm:ss tt";
        private bool _loading;

        public Payments()
        {
            InitializeComponent();

            textAmount.DecimalPlaces = 2;
            textAmount.Minimum = 0;
            textAmount.Maximum = 999999999;

            Reload();
        }

        private void LoadCombos()
        {
            using (var db = new Houses_SystemEntities())
            {
                Box_Payment.DataSource = db.Payments.AsNoTracking().ToList();
                Box_Payment.DisplayMember = "PaymentID";
                Box_Payment.ValueMember = "PaymentID";

                Box_Member.DataSource = db.FamilyMembers.AsNoTracking().ToList();
                Box_Member.DisplayMember = "Full_Name";
                Box_Member.ValueMember = "MemberID";

                Box_Bill.DataSource = db.Bills.AsNoTracking().ToList();
                Box_Bill.DisplayMember = "BillID";
                Box_Bill.ValueMember = "BillID";
            }
        }

        private void LoadGrid()
        {
            using (var db = new Houses_SystemEntities())
            {
                dataPayment.DataSource = db.Payments.Select(p => new
                {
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
            pickPayment.Text = DateTime.Now.ToString(DateFormat, CultureInfo.InvariantCulture);
        }

        private void Reload()
        {
            _loading = true;
            try
            {
                LoadCombos();
                LoadGrid();
                ClearInputs();
            }
            finally
            {
                _loading = false;
            }
        }

        private bool TryGetPaymentDate(out DateTime date)
        {
            return DateTime.TryParseExact(
                pickPayment.Text.Trim(),
                DateFormat,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out date);
        }

        private bool HasBillAndMember()
        {
            return Box_Bill.SelectedValue != null && Box_Member.SelectedValue != null;
        }

        private void ShowBadDate()
        {
            MessageBox.Show("Please enter the date like 2026-12-20 03:30:00 PM.", "Invalid date",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                    "Method: " + textMethod.Text + nl +
                    "Notes: " + textNotes.Text;
            return text;
        }

        private static string ErrorText(Exception ex)
        {
            return ex.GetBaseException().Message;
        }

        private void butInsert_Click(object sender, EventArgs e)
        {
            if (!HasBillAndMember())
            {
                MessageBox.Show("Please choose a bill and a family member.", "Invalid input",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryGetPaymentDate(out var paymentDate))
            {
                ShowBadDate();
                return;
            }

            try
            {
                var summary = BuildSummary(butInsert.Text, null);

                using (var db = new Houses_SystemEntities())
                {
                    db.insert_Payment(
                        (int)Box_Bill.SelectedValue,
                        (int)Box_Member.SelectedValue,
                        textAmount.Value,
                        paymentDate,
                        textMethod.Text,
                        textNotes.Text);
                }

                Reload();
                MessageBox.Show(summary, butInsert.Text + " is done",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ErrorText(ex), butInsert.Text + " is error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void butUpdate_Click(object sender, EventArgs e)
        {
            if (Box_Payment.SelectedValue == null || !HasBillAndMember())
            {
                MessageBox.Show("Please choose a payment, a bill and a family member.", "Invalid input",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryGetPaymentDate(out var paymentDate))
            {
                ShowBadDate();
                return;
            }

            if (MessageBox.Show(butUpdate.Text + " this payment?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                int paymentId = (int)Box_Payment.SelectedValue;
                var summary = BuildSummary(butUpdate.Text, paymentId);

                using (var db = new Houses_SystemEntities())
                {
                    db.Update_Payment(
                        paymentId,
                        (int)Box_Bill.SelectedValue,
                        (int)Box_Member.SelectedValue,
                        textAmount.Value,
                        paymentDate,
                        textMethod.Text,
                        textNotes.Text);
                }

                Reload();
                MessageBox.Show(summary, butUpdate.Text + " is done",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ErrorText(ex), butUpdate.Text + " is error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void butDelete_Click(object sender, EventArgs e)
        {
            if (Box_Payment.SelectedValue == null)
            {
                MessageBox.Show("Please choose a payment.", "Invalid input",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show(butDelete.Text + " this payment?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                int paymentId = (int)Box_Payment.SelectedValue;
                var summary = BuildSummary(butDelete.Text, paymentId);

                using (var db = new Houses_SystemEntities())
                {
                    db.Delete_Payment(paymentId);
                }

                Reload();
                MessageBox.Show(summary, butDelete.Text + " is done",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ErrorText(ex), butDelete.Text + " is error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void butClear_Click(object sender, EventArgs e)
        {
            Reload();
        }

        private void Box_Payment_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            if (!(Box_Payment.SelectedValue is int id)) return;

            using (var db = new Houses_SystemEntities())
            {
                var p = db.Payments.AsNoTracking().FirstOrDefault(x => x.PaymentID == id);
                if (p == null) return;

                Box_Bill.SelectedValue = p.BillID;
                Box_Member.SelectedValue = p.MemberID;

                var amount = (decimal)p.AmountPaid;
                textAmount.Value = Math.Min(Math.Max(amount, textAmount.Minimum), textAmount.Maximum);

                textMethod.Text = p.PaymentMethod;
                textNotes.Text = p.Notes;

                var date = Convert.ToDateTime(p.PaymentDate);
                pickPayment.Text = date.ToString(DateFormat, CultureInfo.InvariantCulture);
            }
        }
    }
}