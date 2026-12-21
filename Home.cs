using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Home_System
{
    public partial class Home : Form
    {
        private readonly Houses_SystemEntities houses_ = new Houses_SystemEntities();
        private readonly Bills bills = new Bills();
        private  readonly Expenses expenses = new Expenses();
        private readonly Payments payments = new Payments();
        private readonly FamilyMembers member = new FamilyMembers();
        private readonly ExpenseCategories expense_ = new ExpenseCategories();
        private readonly Houses houses = new Houses();
        private readonly Budgets budgets1 = new Budgets();


        private TabControl tabControlMain;

        private const int StartDay = 26; // change to 27 if needed

        // Returns the budget month and the payment date range for a given date
        private static (DateTime BudgetMonth, DateTime PeriodStart, DateTime PeriodEnd) GetBudgetPeriod(DateTime date)
        {
            // On or after the start day, we are already in the next month's budget
            var budgetDate = date.Day >= StartDay ? date.AddMonths(1) : date;

            var periodEnd = new DateTime(budgetDate.Year, budgetDate.Month, StartDay); // exclusive
            var periodStart = periodEnd.AddMonths(-1);                                 // inclusive
            var budgetMonth = new DateTime(budgetDate.Year, budgetDate.Month, 1);

            return (budgetMonth, periodStart, periodEnd);
        }

        private void LoadTotals()
        {
            try
            {
                var (budgetMonth, periodStart, periodEnd) = GetBudgetPeriod(DateTime.Now);

                // fresh context on every refresh so changes from other users are visible
                using (var db = new Houses_SystemEntities())
                {
                    var budgets = db.Budgets
                        .AsNoTracking()
                        .Where(d => d.BudgetMonth.HasValue
                                 && d.BudgetMonth.Value.Month == budgetMonth.Month
                                 && d.BudgetMonth.Value.Year == budgetMonth.Year)
                        .Sum(d => d.BudgetAmount) ?? 0m;

                    var payment = db.Payments
                        .AsNoTracking()
                        .Where(p => p.PaymentDate.HasValue
                                 && p.PaymentDate.Value >= periodStart
                                 && p.PaymentDate.Value < periodEnd)
                        .Sum(p => p.AmountPaid) ?? 0m;

                    var residual = budgets - payment;

                    textTotal.Text = budgets.ToString("c");
                    textPayment.Text = payment.ToString("c");
                    textresidual.Text = residual.ToString("c");
                }

                MinPrice.Text = houses_.Payments.Select(s => s.AmountPaid ?? 0).DefaultIfEmpty().Min().ToString("C");
                AVGPrice.Text = houses_.Payments.Select(s => s.AmountPaid ?? 0).DefaultIfEmpty().Average().ToString("C");
                MaxPrice.Text = houses_.Payments.Select(s => s.AmountPaid ?? 0).DefaultIfEmpty().Max().ToString("C");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
        }

        public Home()
        {
            InitializeComponent();
            this.IsMdiContainer = false;
            InitializeTabs();
            LoadTotals();
        }

        private void InitializeTabs()
        {
            tabControlMain = new TabControl
            {
                Dock = DockStyle.Fill,
                DrawMode = TabDrawMode.OwnerDrawFixed,
                Padding = new Point(16, 4)
            };

            tabControlMain.DrawItem += TabControlMain_DrawItem;
            tabControlMain.MouseDown += TabControlMain_MouseDown;

            this.Controls.Add(tabControlMain);
            // BringToFront ensures Dock.Fill uses only the space left by docked panels/menus
            tabControlMain.BringToFront();
        }

        private void OpenChild<T>() where T : Form, new()
        {
            // If a tab for this form type is already open, select it
            foreach (TabPage page in tabControlMain.TabPages)
            {
                if (page.Tag as Type == typeof(T))
                {
                    tabControlMain.SelectedTab = page;
                    return;
                }
            }

            T child = new T
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };

            var tabPage = new TabPage(string.IsNullOrWhiteSpace(child.Text) ? typeof(T).Name : child.Text)
            {
                Tag = typeof(T)
            };

            // Remove the tab if the child form calls this.Close() internally
            child.FormClosed += (s, e) => CloseTab(tabPage);

            tabPage.Controls.Add(child);
            tabControlMain.TabPages.Add(tabPage);
            tabControlMain.SelectedTab = tabPage;
            child.Show();
        }

        private void CloseTab(TabPage tabPage)
        {
            if (tabPage == null || !tabControlMain.TabPages.Contains(tabPage))
                return;

            var childForm = tabPage.Controls.OfType<Form>().FirstOrDefault();
            tabControlMain.TabPages.Remove(tabPage);

            if (childForm != null && !childForm.IsDisposed)
                childForm.Dispose();

            tabPage.Dispose();
        }

        private Rectangle GetCloseButtonRect(int tabIndex)
        {
            var tabRect = tabControlMain.GetTabRect(tabIndex);
            return new Rectangle(tabRect.Right - 18, tabRect.Top + (tabRect.Height - 12) / 2, 12, 12);
        }

        private void TabControlMain_DrawItem(object sender, DrawItemEventArgs e)
        {
            var tabPage = tabControlMain.TabPages[e.Index];
            var tabRect = tabControlMain.GetTabRect(e.Index);
            bool isSelected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            using (var backBrush = new SolidBrush(isSelected ? SystemColors.Window : SystemColors.Control))
            {
                e.Graphics.FillRectangle(backBrush, tabRect);
            }

            var textRect = new Rectangle(tabRect.Left + 6, tabRect.Top, tabRect.Width - 24, tabRect.Height);
            TextRenderer.DrawText(
                e.Graphics,
                tabPage.Text,
                tabControlMain.Font,
                textRect,
                tabPage.ForeColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

            var closeRect = GetCloseButtonRect(e.Index);
            TextRenderer.DrawText(
                e.Graphics,
                "×",
                tabControlMain.Font,
                closeRect,
                Color.Gray,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private void TabControlMain_MouseDown(object sender, MouseEventArgs e)
        {
            for (int i = 0; i < tabControlMain.TabPages.Count; i++)
            {
                var tabRect = tabControlMain.GetTabRect(i);
                var closeRect = GetCloseButtonRect(i);

                if ((e.Button == MouseButtons.Left && closeRect.Contains(e.Location)) ||
                    (e.Button == MouseButtons.Middle && tabRect.Contains(e.Location)))
                {
                    CloseTab(tabControlMain.TabPages[i]);
                    break;
                }
            }
        }

        private void Bill_Click(object sender, EventArgs e) => OpenChild<Bills>();
        private void butPayment_Click(object sender, EventArgs e) => OpenChild<Payments>();
        private void butCategories_Click(object sender, EventArgs e) => OpenChild<ExpenseCategories>();
        private void butExpenses_Click(object sender, EventArgs e) => OpenChild<Expenses>();
        private void butFamily_Click(object sender, EventArgs e) => OpenChild<FamilyMembers>();
        private void butHouses_Click(object sender, EventArgs e) => OpenChild<Houses>();
        private void butBudgets_Click(object sender, EventArgs e) => OpenChild<Budgets>();
        private void butDailypurchases_Click(object sender, EventArgs e) => OpenChild<Dailypurchases>();

        private void Home_Load_1(object sender, EventArgs e)
        {
            Date.Text = DateTime.Now.ToString("yyyy-MM-dd");
            button1.Text = bills.Text;
            button2.Text = payments.Text;
            button3.Text = expense_.Text;
            button4.Text = expenses.Text;
            button5.Text = member.Text;
            button6.Text = houses.Text;
            butBudgets.Text = budgets1.Text;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            LoadTotals();
        }
    }
}