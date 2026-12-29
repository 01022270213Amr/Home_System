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
        private readonly Expenses expenses = new Expenses();
        private readonly Payments payments = new Payments();
        private readonly FamilyMembers member = new FamilyMembers();
        private readonly ExpenseCategories expense_ = new ExpenseCategories();
        private readonly Houses houses = new Houses();
        private readonly Budgets budgets1 = new Budgets();

        private TabControl tabControlMain;

        // On/off switch for each event (true = on, false = off)
        private bool _onBill = true;
        private bool _onPayment = true;
        private bool _onCategories = true;
        private bool _onExpenses = true;
        private bool _onFamily = true;
        private bool _onHouses = true;
        private bool _onBudgets = true;
        private bool _onDailypurchases = true;
        private bool _onHomeLoad = true;
        private bool _onRefresh = true;
        private bool _onTabDraw = true;
        private bool _onTabMouseDown = true;

        private const int StartDay = 28;
        private (DateTime budgetMonth, DateTime periodStart, DateTime periodEnd) GetBudgetPeriod(DateTime date)
        {
            var today = date.Date;

            DateTime periodStart = today.Day >= StartDay
                ? new DateTime(today.Year, today.Month, StartDay)
                : new DateTime(today.Year, today.Month, StartDay).AddMonths(-1);

            DateTime periodEnd = periodStart.AddMonths(1);
            DateTime budgetMonth = new DateTime(periodStart.Year, periodStart.Month, 1);

            return (budgetMonth, periodStart, periodEnd);
        }

        private void LoadTotals()
        {
            try
            {
                var (budgetMonth, periodStart, periodEnd) = GetBudgetPeriod(DateTime.Now);

                using (var db = new Houses_SystemEntities())
                {
                    var budgetMonthEnd = budgetMonth.AddMonths(1);
                    var budgets = db.Budgets
                        .AsNoTracking()
                        .Where(d => d.BudgetMonth.HasValue
                                 && d.BudgetMonth.Value >= budgetMonth
                                 && d.BudgetMonth.Value < budgetMonthEnd)
                        .OrderByDescending(d => d.BudgetID)
                        .Select(d => d.BudgetAmount)
                        .FirstOrDefault() ?? 0m;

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

                    MinPrice.Text = db.Payments.Select(s => s.AmountPaid ?? 0).DefaultIfEmpty().Min().ToString("C");
                    AVGPrice.Text = db.Payments.Select(s => s.AmountPaid ?? 0).DefaultIfEmpty().Average().ToString("C");
                    MaxPrice.Text = db.Payments.Select(s => s.AmountPaid ?? 0).DefaultIfEmpty().Max().ToString("C");
                }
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
            tabControlMain.BringToFront();
        }

        private void OpenChild<T>() where T : Form, new()
        {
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
            if (!_onTabDraw) return;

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
            if (!_onTabMouseDown) return;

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

        private void Bill_Click(object sender, EventArgs e)
        {
            if (!_onBill) return;
            OpenChild<Bills>();
        }

        private void butPayment_Click(object sender, EventArgs e)
        {
            if (!_onPayment) return;
            OpenChild<Payments>();
        }

        private void butCategories_Click(object sender, EventArgs e)
        {
            if (!_onCategories) return;
            OpenChild<ExpenseCategories>();
        }

        private void butExpenses_Click(object sender, EventArgs e)
        {
            if (!_onExpenses) return;
            OpenChild<Expenses>();
        }

        private void butFamily_Click(object sender, EventArgs e)
        {
            if (!_onFamily) return;
            OpenChild<FamilyMembers>();
        }

        private void butHouses_Click(object sender, EventArgs e)
        {
            if (!_onHouses) return;
            OpenChild<Houses>();
        }

        private void butBudgets_Click(object sender, EventArgs e)
        {
            if (!_onBudgets) return;
            OpenChild<Budgets>();
        }

        private void butDailypurchases_Click(object sender, EventArgs e)
        {
            if (!_onDailypurchases) return;
            OpenChild<Dailypurchases>();
        }

        private void Home_Load_1(object sender, EventArgs e)
        {
            if (!_onHomeLoad) return;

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
            if (!_onRefresh) return;
            LoadTotals();
        }
    }
}
