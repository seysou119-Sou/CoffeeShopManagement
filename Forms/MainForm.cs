using CoffeeShopManagement.Data;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CoffeeShopManagement.Forms
{
    public class MainForm : Form
    {
        private readonly AuthenticatedUser _user;
        private readonly Panel _content = new() { Dock = DockStyle.Fill, Padding = new Padding(26) };
        private readonly Label _pageTitle = new() { AutoSize = true, Font = new Font("Segoe UI Semibold", 16F), ForeColor = UiTheme.Coffee };
        private readonly Label _clock = new() { AutoSize = true, ForeColor = UiTheme.Muted, TextAlign = ContentAlignment.MiddleRight };
        private readonly System.Windows.Forms.Timer _timer = new() { Interval = 1000 };
        private string _activePage = "Dashboard";

        public MainForm(AuthenticatedUser user)
        {
            _user = user;
            Text = "Coffee House | Management";
            UiTheme.StyleForm(this);
            MinimumSize = new Size(1080, 700);
            Size = new Size(1440, 900);
            BuildShell();
            _clock.Text = DateTime.Now.ToString("ddd, MMM d  |  h:mm tt");
            ShowDashboard();
            _timer.Tick += (_, _) => _clock.Text = DateTime.Now.ToString("ddd, MMM d  |  h:mm tt");
            _timer.Start();
            FormClosed += (_, _) => _timer.Dispose();
        }

        private void BuildShell()
        {
            var sidebar = new Panel { Dock = DockStyle.Left, Width = 238, BackColor = UiTheme.Coffee, Padding = new Padding(16, 20, 12, 14) };
            var brand = new Panel { Dock = DockStyle.Top, Height = 86 };
            brand.Controls.Add(new Label { Text = "☕", Font = new Font("Segoe UI Emoji", 24F), ForeColor = Color.White, Location = new Point(2, 5), AutoSize = true });
            brand.Controls.Add(new Label { Text = "COFFEE HOUSE", Font = new Font("Segoe UI Semibold", 11F), ForeColor = Color.White, Location = new Point(48, 12), AutoSize = true });
            brand.Controls.Add(new Label { Text = "MANAGEMENT", Font = new Font("Segoe UI", 8F), ForeColor = Color.FromArgb(218, 196, 177), Location = new Point(49, 35), AutoSize = true });
            sidebar.Controls.Add(brand);

            var nav = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, BackColor = UiTheme.Coffee, Padding = new Padding(0, 8, 0, 0) };
            AddNav(nav, "OVERVIEW", null);
            AddNav(nav, "⌂   Dashboard", ShowDashboard);
            AddNav(nav, "OPERATIONS", null);
            AddNav(nav, "▦   Products", () => OpenManagement("Products"));
            AddNav(nav, "◈   Categories", () => OpenManagement("Categories"));
            AddNav(nav, "▤   Orders / POS", OpenPos);
            AddNav(nav, "♙   Customers", () => OpenManagement("Customers"));
            AddNav(nav, "◷   Sales", ShowSales);
            AddNav(nav, "▥   Inventory", OpenInventory);
            AddNav(nav, "INSIGHTS", null);
            AddNav(nav, "▧   Reports", ShowSales);
            AddNav(nav, "⚙   Settings", ShowSettings);
            sidebar.Controls.Add(nav);

            var footer = new Panel { Dock = DockStyle.Bottom, Height = 64, Padding = new Padding(0, 8, 0, 0) };
            var logout = new Button { Text = "↪   Sign out", Dock = DockStyle.Fill, FlatStyle = FlatStyle.Flat, ForeColor = Color.White, BackColor = UiTheme.Coffee, TextAlign = ContentAlignment.MiddleLeft, Font = UiTheme.BodyFont, Cursor = Cursors.Hand };
            logout.FlatAppearance.BorderSize = 0;
            logout.FlatAppearance.MouseOverBackColor = UiTheme.Brown;
            logout.Click += (_, _) => Close();
            footer.Controls.Add(logout);
            sidebar.Controls.Add(footer);

            var top = new Panel { Dock = DockStyle.Top, Height = 76, BackColor = Color.White, Padding = new Padding(28, 12, 28, 10) };
            _pageTitle.Location = new Point(0, 7);
            top.Controls.Add(_pageTitle);
            var profile = new Label { Text = $"●   {_user.Username}  ·  {_user.Role}", AutoSize = true, ForeColor = UiTheme.Brown, Font = new Font("Segoe UI Semibold", 9F), Anchor = AnchorStyles.Top | AnchorStyles.Right, Location = new Point(720, 15) };
            top.Controls.Add(profile);
            _clock.Location = new Point(720, 40);
            top.Controls.Add(_clock);
            top.Resize += (_, _) => { profile.Left = top.ClientSize.Width - profile.Width; _clock.Left = top.ClientSize.Width - _clock.Width; };
            Controls.Add(_content);
            Controls.Add(top);
            Controls.Add(sidebar);
        }

        private static void AddNav(FlowLayoutPanel panel, string text, Action? action)
        {
            if (action == null)
            {
                panel.Controls.Add(new Label { Text = text, AutoSize = true, ForeColor = Color.FromArgb(194, 169, 148), Font = new Font("Segoe UI Semibold", 8F), Padding = new Padding(10, 14, 0, 6), Margin = new Padding(0, 0, 0, 2) });
                return;
            }

            var button = new Button { Text = text, Width = 202, Height = 42, TextAlign = ContentAlignment.MiddleLeft, FlatStyle = FlatStyle.Flat, ForeColor = Color.White, BackColor = UiTheme.Coffee, Font = UiTheme.BodyFont, Cursor = Cursors.Hand, Margin = new Padding(0, 2, 0, 2), Padding = new Padding(10, 0, 0, 0) };
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = UiTheme.Brown;
            button.Click += (_, _) => action();
            panel.Controls.Add(button);
        }

        private void ShowDashboard()
        {
            _activePage = "Dashboard";
            _pageTitle.Text = "Dashboard";
            _content.Controls.Clear();

            var page = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, BackColor = UiTheme.Cream };
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 132));
            page.RowStyles.Add(new RowStyle(SizeType.Percent, 58));
            page.RowStyles.Add(new RowStyle(SizeType.Percent, 42));
            var welcome = new Panel { Dock = DockStyle.Fill };
            welcome.Controls.Add(new Label { Text = $"Good day, {_user.Username}", AutoSize = true, Font = new Font("Segoe UI Semibold", 21F), ForeColor = UiTheme.Coffee, Location = new Point(0, 0) });
            welcome.Controls.Add(new Label { Text = "Here's what's happening at your coffee shop today.", AutoSize = true, ForeColor = UiTheme.Muted, Location = new Point(2, 40) });
            page.Controls.Add(welcome, 0, 0);

            var metrics = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, BackColor = UiTheme.Cream, Padding = new Padding(0, 8, 0, 12) };
            for (int i = 0; i < 4; i++) metrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            var snapshot = GetSnapshot();
            metrics.Controls.Add(Metric("TODAY'S REVENUE", snapshot.Revenue.ToString("C2"), "↗", UiTheme.Green), 0, 0);
            metrics.Controls.Add(Metric("ORDERS TODAY", snapshot.Orders.ToString(), "▤", UiTheme.Caramel), 1, 0);
            metrics.Controls.Add(Metric("ACTIVE PRODUCTS", snapshot.Products.ToString(), "▦", UiTheme.Brown), 2, 0);
            metrics.Controls.Add(Metric("CUSTOMERS", snapshot.Customers.ToString(), "♙", UiTheme.Coffee), 3, 0);
            page.Controls.Add(metrics, 0, 1);

            var middle = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = UiTheme.Cream, Padding = new Padding(0, 4, 0, 12) };
            middle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64));
            middle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36));
            middle.Controls.Add(BuildRecentOrders(), 0, 0);
            middle.Controls.Add(BuildLowStock(), 1, 0);
            page.Controls.Add(middle, 0, 2);

            var insights = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = UiTheme.Cream, Padding = new Padding(0, 4, 0, 0) };
            insights.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66));
            insights.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
            insights.Controls.Add(BuildMonthlySalesChart(), 0, 0);
            insights.Controls.Add(BuildBestSellers(), 1, 0);
            page.Controls.Add(insights, 0, 3);
            _content.Controls.Add(page);
        }

        private static Control Metric(string title, string value, string icon, Color accent)
        {
            var card = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(0, 0, 12, 0), Padding = new Padding(16) };
            card.Controls.Add(new Label { Text = icon, AutoSize = true, ForeColor = accent, Font = new Font("Segoe UI", 17F), Location = new Point(0, 0) });
            card.Controls.Add(new Label { Text = title, AutoSize = true, ForeColor = UiTheme.Muted, Font = new Font("Segoe UI Semibold", 8F), Location = new Point(38, 6) });
            card.Controls.Add(new Label { Text = value, AutoSize = true, ForeColor = UiTheme.Coffee, Font = new Font("Segoe UI Semibold", 18F), Location = new Point(0, 42) });
            return card;
        }

        private Control BuildRecentOrders()
        {
            var panel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(16), Margin = new Padding(0, 0, 12, 0) };
            panel.Controls.Add(new Label { Text = "Recent orders", AutoSize = true, ForeColor = UiTheme.Coffee, Font = new Font("Segoe UI Semibold", 12F), Dock = DockStyle.Top, Height = 28 });
            var grid = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, DataSource = OrderService.GetRecent(8).ConvertAll(o => new { Order = $"#{o.OrderId}", Date = o.Date, Customer = o.Customer ?? "Walk-in", Status = o.Status, Total = o.Total.ToString("C2") }) };
            UiTheme.StyleGrid(grid);
            panel.Controls.Add(grid);
            return panel;
        }

        private Control BuildLowStock()
        {
            var panel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(16) };
            panel.Controls.Add(new Label { Text = "Low stock alerts", AutoSize = true, ForeColor = UiTheme.Coffee, Font = new Font("Segoe UI Semibold", 12F), Dock = DockStyle.Top, Height = 28 });
            var list = new ListBox { Dock = DockStyle.Fill, BorderStyle = BorderStyle.None, IntegralHeight = false, Font = UiTheme.BodyFont, ForeColor = UiTheme.Ink, ItemHeight = 28 };
            foreach (var item in InventoryRepository.GetAll().FindAll(i => i.NeedsReorder))
                list.Items.Add($"!   {item.ProductName}  ·  {item.QuantityOnHand} in stock");
            if (list.Items.Count == 0) list.Items.Add("✓   All products are stocked");
            panel.Controls.Add(list);
            return panel;
        }

        private Control BuildMonthlySalesChart()
        {
            var card = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(16), Margin = new Padding(0, 0, 12, 0) };
            card.Controls.Add(new Label { Text = "Monthly sales", AutoSize = true, ForeColor = UiTheme.Coffee, Font = new Font("Segoe UI Semibold", 12F), Dock = DockStyle.Top, Height = 28 });
            var chart = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            var values = new double[6];
            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = @"SELECT strftime('%Y-%m', OrderDate), COALESCE(SUM(TotalAmount), 0)
FROM Orders WHERE date(OrderDate) >= date('now','start of month','-5 months')
GROUP BY strftime('%Y-%m', OrderDate);";
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    if (DateTime.TryParseExact(reader.GetString(0), "yyyy-MM", null, System.Globalization.DateTimeStyles.None, out var month))
                    {
                        int index = (DateTime.Now.Year - month.Year) * 12 + DateTime.Now.Month - month.Month;
                        if (index >= 0 && index < values.Length) values[5 - index] = reader.GetDouble(1);
                    }
                }
            }
            chart.Paint += (_, e) =>
            {
                var graphics = e.Graphics;
                graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                float left = 32, bottom = chart.ClientSize.Height - 28, top = 14;
                float available = Math.Max(20, bottom - top);
                double max = Math.Max(1, values.Max());
                using var barBrush = new SolidBrush(UiTheme.Caramel);
                using var textBrush = new SolidBrush(UiTheme.Muted);
                using var gridPen = new Pen(UiTheme.Border);
                using var monthFont = new Font("Segoe UI", 8F);
                graphics.DrawLine(gridPen, left, bottom, chart.ClientSize.Width - 8, bottom);
                float slot = Math.Max(18, (chart.ClientSize.Width - left - 12) / 6F);
                for (int i = 0; i < values.Length; i++)
                {
                    float height = (float)(values[i] / max * (available - 14));
                    float x = left + i * slot + slot * .22F;
                    graphics.FillRectangle(barBrush, x, bottom - height, slot * .56F, Math.Max(2, height));
                    var label = DateTime.Now.AddMonths(i - 5).ToString("MMM");
                    graphics.DrawString(label, monthFont, textBrush, x - 3, bottom + 5);
                }
            };
            card.Controls.Add(chart);
            return card;
        }

        private Control BuildBestSellers()
        {
            var card = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(16) };
            card.Controls.Add(new Label { Text = "Best sellers", AutoSize = true, ForeColor = UiTheme.Coffee, Font = new Font("Segoe UI Semibold", 12F), Dock = DockStyle.Top, Height = 28 });
            var list = new ListBox { Dock = DockStyle.Fill, BorderStyle = BorderStyle.None, IntegralHeight = false, Font = UiTheme.BodyFont, ForeColor = UiTheme.Ink, ItemHeight = 30 };
            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = @"SELECT p.ProductName, SUM(d.Quantity) AS Sold
FROM OrderDetails d JOIN Products p ON p.ProductId = d.ProductId
GROUP BY p.ProductId, p.ProductName ORDER BY Sold DESC LIMIT 5;";
                using var reader = cmd.ExecuteReader();
                while (reader.Read()) list.Items.Add($"{reader.GetString(0)}   ·   {reader.GetInt64(1)} sold");
            }
            if (list.Items.Count == 0) list.Items.Add("No sales recorded yet");
            card.Controls.Add(list);
            return card;
        }

        private static (double Revenue, long Orders, long Products, long Customers) GetSnapshot()
        {
            using var conn = DatabaseConnection.GetConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"SELECT
(SELECT COALESCE(SUM(TotalAmount), 0) FROM Orders WHERE date(OrderDate) = date('now','localtime')),
(SELECT COUNT(*) FROM Orders WHERE date(OrderDate) = date('now','localtime')),
(SELECT COUNT(*) FROM Products WHERE IsAvailable = 1),
(SELECT COUNT(*) FROM Customers);";
            using var reader = cmd.ExecuteReader();
            reader.Read();
            return (reader.GetDouble(0), reader.GetInt64(1), reader.GetInt64(2), reader.GetInt64(3));
        }

        private void OpenPos()
        {
            using var form = new OrderForm(_user);
            form.ShowDialog(this);
            if (_activePage == "Dashboard") ShowDashboard();
        }

        private void OpenInventory()
        {
            using var form = new InventoryForm();
            form.ShowDialog(this);
            if (_activePage == "Dashboard") ShowDashboard();
        }

        private void OpenManagement(string section)
        {
            using var form = new ManagementForm(section);
            form.ShowDialog(this);
            if (_activePage == "Dashboard") ShowDashboard();
        }

        private void ShowSales()
        {
            _activePage = "Sales";
            _pageTitle.Text = "Sales & reports";
            _content.Controls.Clear();
            var panel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(22) };
            panel.Controls.Add(new Label { Text = "Sales overview", Dock = DockStyle.Top, Height = 38, Font = UiTheme.HeadingFont, ForeColor = UiTheme.Coffee });
            var total = new Label { Text = "", Dock = DockStyle.Top, Height = 32, Font = new Font("Segoe UI Semibold", 12F), ForeColor = UiTheme.Brown };
            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT COALESCE(SUM(TotalAmount),0), COUNT(*) FROM Orders;";
                using var reader = cmd.ExecuteReader();
                reader.Read();
                total.Text = $"Lifetime revenue  {reader.GetDouble(0):C2}     ·     Transactions  {reader.GetInt64(1)}";
            }
            panel.Controls.Add(total);
            var grid = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, DataSource = OrderService.GetRecent(250).ConvertAll(o => new { Order = $"#{o.OrderId}", Date = o.Date, Customer = o.Customer ?? "Walk-in", Status = o.Status, Total = o.Total.ToString("C2") }) };
            UiTheme.StyleGrid(grid);
            panel.Controls.Add(grid);
            _content.Controls.Add(panel);
        }

        private void ShowSettings()
        {
            _pageTitle.Text = "Settings";
            _content.Controls.Clear();
            var panel = new Panel { Dock = DockStyle.Top, Height = 170, BackColor = Color.White, Padding = new Padding(20) };
            panel.Controls.Add(new Label { Text = "Account", AutoSize = true, Font = UiTheme.HeadingFont, ForeColor = UiTheme.Coffee, Location = new Point(20, 20) });
            panel.Controls.Add(new Label { Text = $"Signed in as {_user.Username}  ·  {_user.Role}", AutoSize = true, ForeColor = UiTheme.Muted, Location = new Point(22, 65) });
            var change = UiTheme.Button("Change password", true);
            change.Location = new Point(20, 100);
            change.Click += (_, _) => ChangePassword();
            panel.Controls.Add(change);
            _content.Controls.Add(panel);
        }

        private void ChangePassword()
        {
            using var dialog = new Form { Text = "Change password", Width = 390, Height = 250, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, StartPosition = FormStartPosition.CenterParent, BackColor = UiTheme.Cream, Font = UiTheme.BodyFont };
            var current = new TextBox { Left = 130, Top = 24, Width = 210, UseSystemPasswordChar = true };
            var next = new TextBox { Left = 130, Top = 64, Width = 210, UseSystemPasswordChar = true };
            var confirm = new TextBox { Left = 130, Top = 104, Width = 210, UseSystemPasswordChar = true };
            dialog.Controls.AddRange(new Control[] { new Label { Text = "Current", Left = 25, Top = 28, AutoSize = true }, current, new Label { Text = "New password", Left = 25, Top = 68, AutoSize = true }, next, new Label { Text = "Confirm", Left = 25, Top = 108, AutoSize = true }, confirm });
            var save = UiTheme.Button("Update password", true); save.Location = new Point(210, 155);
            save.Click += (_, _) =>
            {
                if (string.IsNullOrWhiteSpace(next.Text) || next.Text != confirm.Text) { MessageBox.Show(dialog, "New passwords do not match.", "Check password", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                try
                {
                    var verified = AuthService.Login(_user.Username, current.Text);
                    if (verified == null) { MessageBox.Show(dialog, "Current password is incorrect.", "Check password", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                    AuthService.ChangePassword(_user.UserId, next.Text);
                    MessageBox.Show(dialog, "Password updated.", "Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dialog.DialogResult = DialogResult.OK;
                    dialog.Close();
                }
                catch (Exception ex) { MessageBox.Show(dialog, ex.Message, "Could not update password", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            };
            dialog.Controls.Add(save);
            dialog.ShowDialog(this);
        }
    }
}
