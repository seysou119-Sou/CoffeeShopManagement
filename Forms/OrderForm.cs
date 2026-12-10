using CoffeeShopManagement.Data;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CoffeeShopManagement.Forms
{
    public class OrderForm : Form
    {
        private readonly AuthenticatedUser _user;
        private readonly List<OrderLine> _cart = new();
        private List<Product> _products = new();
        private readonly ComboBox cboProducts = new() { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
        private readonly NumericUpDown numQty = new() { Minimum = 1, Value = 1, Width = 70 };
        private readonly ListBox lstCart = new() { Dock = DockStyle.Fill, BorderStyle = BorderStyle.None, IntegralHeight = false, Font = new Font("Segoe UI", 10F), ItemHeight = 34 };
        private readonly Label lblTotal = new() { AutoSize = true, Font = new Font("Segoe UI Semibold", 22F), ForeColor = UiTheme.Coffee };
        private readonly NumericUpDown numPaid = new() { DecimalPlaces = 2, Maximum = 1000000, Minimum = 0, Width = 150 };
        private readonly ComboBox cboMethod = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 150 };
        private readonly Button btnCheckout = UiTheme.Button("Complete order", true);

        public OrderForm(AuthenticatedUser user)
        {
            _user = user;
            Text = "Point of Sale";
            UiTheme.StyleForm(this);
            MinimumSize = new Size(900, 620);
            Size = new Size(1120, 760);
            BuildLayout();
            cboMethod.Items.AddRange(new object[] { "Cash", "Card", "Mobile" });
            cboMethod.SelectedIndex = 0;
            btnCheckout.Click += BtnCheckout_Click;
            Load += (_, _) => LoadProducts();
        }

        private void BuildLayout()
        {
            var header = new Panel { Dock = DockStyle.Top, Height = 96, BackColor = UiTheme.Cream, Padding = new Padding(24, 15, 24, 12) };
            header.Controls.Add(new Label { Text = "Point of sale", AutoSize = true, Font = UiTheme.HeadingFont, ForeColor = UiTheme.Coffee, Location = new Point(0, 4) });
            header.Controls.Add(new Label { Text = "Build a ticket, take payment, and complete the order.", AutoSize = true, ForeColor = UiTheme.Muted, Location = new Point(2, 48) });
            Controls.Add(header);

            var columns = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(20, 0, 20, 20), BackColor = UiTheme.Cream };
            columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
            columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
            var menu = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(20), Margin = new Padding(0, 0, 14, 0) };
            menu.Controls.Add(new Label { Text = "Choose an item", Dock = DockStyle.Top, Height = 34, Font = new Font("Segoe UI Semibold", 13F), ForeColor = UiTheme.Coffee });
            var select = new TableLayoutPanel { Dock = DockStyle.Top, Height = 76, ColumnCount = 3, Padding = new Padding(0, 6, 0, 10) };
            select.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            select.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80));
            select.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112));
            UiTheme.StyleInput(cboProducts);
            UiTheme.StyleInput(numQty);
            select.Controls.Add(cboProducts, 0, 0);
            select.Controls.Add(numQty, 1, 0);
            var add = UiTheme.Button("＋ Add", true);
            add.Dock = DockStyle.Fill;
            add.Click += BtnAdd_Click;
            select.Controls.Add(add, 2, 0);
            menu.Controls.Add(select);
            menu.Controls.Add(new Label { Text = "Available menu items", Dock = DockStyle.Top, Height = 28, ForeColor = UiTheme.Muted });
            var hint = new Label { Text = "Choose a product above, set the quantity, then add it to the ticket. Product pricing and availability follow your current menu.", Dock = DockStyle.Top, Height = 90, Padding = new Padding(4, 12, 4, 0), ForeColor = UiTheme.Muted };
            menu.Controls.Add(hint);

            var cart = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(20) };
            cart.Controls.Add(new Label { Text = "Current ticket", Dock = DockStyle.Top, Height = 34, Font = new Font("Segoe UI Semibold", 13F), ForeColor = UiTheme.Coffee });
            var listCard = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(0, 8, 0, 8) };
            listCard.Controls.Add(lstCart);
            cart.Controls.Add(listCard);
            var remove = UiTheme.Button("Remove selected");
            remove.Dock = DockStyle.Top;
            remove.Click += (_, _) => { if (lstCart.SelectedIndex >= 0) { _cart.RemoveAt(lstCart.SelectedIndex); RefreshCart(); } };
            cart.Controls.Add(remove);
            var totals = new TableLayoutPanel { Dock = DockStyle.Bottom, Height = 184, ColumnCount = 2, RowCount = 4, Padding = new Padding(0, 12, 0, 0) };
            totals.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54));
            totals.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46));
            totals.Controls.Add(new Label { Text = "TOTAL DUE", AutoSize = true, ForeColor = UiTheme.Muted, Anchor = AnchorStyles.Left }, 0, 0);
            totals.Controls.Add(lblTotal, 1, 0);
            totals.Controls.Add(new Label { Text = "Amount received", AutoSize = true, ForeColor = UiTheme.Muted, Anchor = AnchorStyles.Left }, 0, 1);
            UiTheme.StyleInput(numPaid);
            totals.Controls.Add(numPaid, 1, 1);
            totals.Controls.Add(new Label { Text = "Payment method", AutoSize = true, ForeColor = UiTheme.Muted, Anchor = AnchorStyles.Left }, 0, 2);
            UiTheme.StyleInput(cboMethod);
            totals.Controls.Add(cboMethod, 1, 2);
            btnCheckout.Dock = DockStyle.Fill;
            totals.Controls.Add(btnCheckout, 0, 3);
            totals.SetColumnSpan(btnCheckout, 2);
            cart.Controls.Add(totals);
            columns.Controls.Add(menu, 0, 0);
            columns.Controls.Add(cart, 1, 0);
            Controls.Add(columns);
        }

        private void LoadProducts()
        {
            try
            {
                _products = new ProductRepository().GetAll().Where(p => p.IsAvailable).ToList();
                cboProducts.DataSource = _products;
                cboProducts.DisplayMember = "ProductName";
                cboProducts.ValueMember = "ProductId";
            }
            catch (Exception ex) { MessageBox.Show(this, $"Failed to load products: {ex.Message}", "Products", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (cboProducts.SelectedItem is not Product product) return;
            var existing = _cart.FirstOrDefault(line => line.ProductId == product.ProductId);
            if (existing != null) existing.Quantity += (int)numQty.Value;
            else _cart.Add(new OrderLine { ProductId = product.ProductId, ProductName = product.ProductName, Quantity = (int)numQty.Value, UnitPrice = product.Price });
            RefreshCart();
        }

        private void RefreshCart()
        {
            lstCart.Items.Clear();
            foreach (var line in _cart)
                lstCart.Items.Add($"{line.ProductName}     × {line.Quantity}       {line.Subtotal:C2}");
            double total = _cart.Sum(line => line.Subtotal);
            lblTotal.Text = total.ToString("C2");
            numPaid.Minimum = 0;
            numPaid.Value = Math.Min((decimal)total, numPaid.Maximum);
        }

        private void BtnCheckout_Click(object? sender, EventArgs e)
        {
            if (_cart.Count == 0) { MessageBox.Show(this, "Add at least one item before checkout.", "Empty ticket", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            try
            {
                long employeeId = GetEmployeeIdForUser(_user.UserId);
                long orderId = OrderService.CreateOrder(employeeId, null, _cart,
                    new PaymentInfo { Method = cboMethod.SelectedItem?.ToString() ?? "Cash", AmountPaid = (double)numPaid.Value });
                MessageBox.Show(this, $"Order #{orderId} completed successfully.", "Payment complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _cart.Clear();
                numPaid.Value = 0;
                RefreshCart();
            }
            catch (Exception ex) { MessageBox.Show(this, $"Checkout failed: {ex.Message}", "Checkout error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private static long GetEmployeeIdForUser(long userId)
        {
            using var conn = DatabaseConnection.GetConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT EmployeeId FROM Employees WHERE UserId = $uid;";
            cmd.Parameters.AddWithValue("$uid", userId);
            var result = cmd.ExecuteScalar();
            if (result == null || result == DBNull.Value)
                throw new InvalidOperationException("Current user is not linked to an employee record.");
            return (long)result;
        }
    }
}
