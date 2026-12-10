using CoffeeShopManagement.Data;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CoffeeShopManagement.Forms
{
    internal sealed class ManagementForm : Form
    {
        private readonly string _section;
        private readonly DataGridView _grid = new() { Dock = DockStyle.Fill, ReadOnly = true };
        private readonly TextBox _search = new() { Width = 260, PlaceholderText = "Search by name..." };
        private readonly FlowLayoutPanel _actions = new() { Dock = DockStyle.Top, Height = 62, Padding = new Padding(0, 10, 0, 8), BackColor = Color.White };
        private readonly Panel _body = new() { Dock = DockStyle.Fill, Padding = new Padding(20), BackColor = UiTheme.Cream };

        public ManagementForm(string section)
        {
            _section = section;
            Text = section;
            UiTheme.StyleForm(this);
            Size = new Size(1080, 720);
            _grid.AutoGenerateColumns = true;
            UiTheme.StyleGrid(_grid);
            BuildLayout();
            RefreshData();
        }

        private void BuildLayout()
        {
            var titlePanel = new Panel { Dock = DockStyle.Top, Height = 78, BackColor = UiTheme.Cream };
            titlePanel.Controls.Add(new Label { Text = _section, AutoSize = true, Font = UiTheme.HeadingFont, ForeColor = UiTheme.Coffee, Location = new Point(0, 3) });
            titlePanel.Controls.Add(new Label { Text = _section == "Products" ? "Manage your menu and availability." : _section == "Categories" ? "Organize products into clear menu categories." : "Customer directory and loyalty details.", AutoSize = true, ForeColor = UiTheme.Muted, Location = new Point(2, 42) });

            string singular = _section switch
            {
                "Categories" => "Category",
                "Customers" => "Customer",
                _ => "Product"
            };
            var add = UiTheme.Button("＋  Add " + singular, true);
            var edit = UiTheme.Button("Edit");
            var delete = UiTheme.Button("Delete");
            var refresh = UiTheme.Button("Refresh");
            add.Click += (_, _) => AddRecord();
            edit.Click += (_, _) => EditRecord();
            delete.Click += (_, _) => DeleteRecord();
            refresh.Click += (_, _) => RefreshData();
            _search.TextChanged += (_, _) => RefreshData();
            _actions.Controls.AddRange(new Control[] { _search, add, edit, delete, refresh });

            var card = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(16) };
            card.Controls.Add(_grid);
            _body.Controls.Add(card);
            _body.Controls.Add(_actions);
            _body.Controls.Add(titlePanel);
            Controls.Add(_body);
        }

        private void RefreshData()
        {
            if (_section == "Products")
            {
                var categories = CategoryRepository.GetAll().ToDictionary(c => c.CategoryId, c => c.CategoryName);
                var rows = new ProductRepository().Search(_search.Text.Trim()).Select(p => new
                {
                    p.ProductId,
                    Product = p.ProductName,
                    Category = categories.TryGetValue(p.CategoryId, out var name) ? name : "—",
                    Price = p.Price.ToString("C2"),
                    Status = p.IsAvailable ? "Available" : "Unavailable",
                    Item = p
                }).ToList();
                _grid.DataSource = rows;
                HideColumn("Item");
            }
            else if (_section == "Categories")
            {
                var rows = CategoryRepository.Search(_search.Text.Trim()).Select(c => new
                {
                    c.CategoryId,
                    Category = c.CategoryName,
                    c.Description,
                    Products = CountProducts(c.CategoryId),
                    Item = c
                }).ToList();
                _grid.DataSource = rows;
                HideColumn("Item");
            }
            else
            {
                _grid.DataSource = CustomerRepository.Search(_search.Text.Trim()).Select(c => new
                {
                    c.CustomerId,
                    Name = c.FullName,
                    c.Phone,
                    c.Email,
                    LoyaltyPoints = c.LoyaltyPoints,
                    Item = c
                }).ToList();
                HideColumn("Item");
            }
            if (_grid.Columns.Contains("ProductId")) _grid.Columns["ProductId"].HeaderText = "ID";
            if (_grid.Columns.Contains("CategoryId")) _grid.Columns["CategoryId"].HeaderText = "ID";
            if (_grid.Columns.Contains("CustomerId")) _grid.Columns["CustomerId"].HeaderText = "ID";
        }

        private static long CountProducts(long categoryId)
        {
            using var conn = DatabaseConnection.GetConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM Products WHERE CategoryId = $id;";
            cmd.Parameters.AddWithValue("$id", categoryId);
            return (long)cmd.ExecuteScalar()!;
        }

        private void HideColumn(string name)
        {
            if (_grid.Columns.Contains(name)) _grid.Columns[name].Visible = false;
        }

        private void AddRecord()
        {
            if (_section == "Products") EditProduct(new Product { IsAvailable = true });
            else if (_section == "Categories") EditCategory(new Category());
            else EditCustomer(new Customer());
        }

        private void EditRecord()
        {
            if (_grid.CurrentRow == null) return;
            if (_section == "Products")
            {
                var item = _grid.CurrentRow.Cells["Item"].Value as Product;
                if (item != null) EditProduct(item);
            }
            else if (_section == "Categories")
            {
                var item = _grid.CurrentRow.Cells["Item"].Value as Category;
                if (item != null) EditCategory(item);
            }
            else
            {
                var item = _grid.CurrentRow.Cells["Item"].Value as Customer;
                if (item != null) EditCustomer(item);
            }
        }

        private void DeleteRecord()
        {
            if (_grid.CurrentRow == null) return;
            string itemName = _section == "Categories" ? "category" : _section == "Customers" ? "customer" : "product";
            var answer = MessageBox.Show(this, $"Delete this {itemName}? This action cannot be undone.", "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes) return;
            try
            {
                if (_section == "Products" && _grid.CurrentRow.Cells["Item"].Value is Product product)
                    new ProductRepository().Delete(product.ProductId);
                else if (_section == "Categories" && _grid.CurrentRow.Cells["Item"].Value is Category category)
                    CategoryRepository.Delete(category.CategoryId);
                else if (_grid.CurrentRow.Cells["Item"].Value is Customer customer)
                    CustomerRepository.Delete(customer.CustomerId);
                RefreshData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Could not delete", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EditProduct(Product product)
        {
            var categories = CategoryRepository.GetAll();
            if (categories.Count == 0)
            {
                MessageBox.Show(this, "Create a category before adding products.", "No categories", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using var dialog = CreateDialog(product.ProductId == 0 ? "Add product" : "Edit product");
            var name = new TextBox { Text = product.ProductName, Dock = DockStyle.Fill };
            var category = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DataSource = categories, DisplayMember = "CategoryName", ValueMember = "CategoryId", Dock = DockStyle.Fill };
            if (product.CategoryId != 0) category.SelectedValue = product.CategoryId;
            var price = new NumericUpDown { DecimalPlaces = 2, Maximum = 100000, Minimum = 0, Value = (decimal)product.Price, Dock = DockStyle.Fill };
            var available = new CheckBox { Text = "Available for sale", Checked = product.IsAvailable, AutoSize = true };
            AddField(dialog, "Product name", name, 0);
            AddField(dialog, "Category", category, 1);
            AddField(dialog, "Price", price, 2);
            AddField(dialog, "Availability", available, 3);
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            if (string.IsNullOrWhiteSpace(name.Text)) { MessageBox.Show(this, "Enter a product name.", "Required field", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            product.ProductName = name.Text.Trim();
            product.CategoryId = (long)category.SelectedValue!;
            product.Price = (double)price.Value;
            product.IsAvailable = available.Checked;
            try
            {
                var repo = new ProductRepository();
                if (product.ProductId == 0) repo.Insert(product); else repo.Update(product);
                RefreshData();
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Could not save product", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void EditCategory(Category category)
        {
            using var dialog = CreateDialog(category.CategoryId == 0 ? "Add category" : "Edit category");
            var name = new TextBox { Text = category.CategoryName, Dock = DockStyle.Fill };
            var description = new TextBox { Text = category.Description ?? "", Dock = DockStyle.Fill, Multiline = true, Height = 70 };
            AddField(dialog, "Category name", name, 0);
            AddField(dialog, "Description", description, 1);
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            if (string.IsNullOrWhiteSpace(name.Text)) { MessageBox.Show(this, "Enter a category name.", "Required field", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            category.CategoryName = name.Text.Trim();
            category.Description = string.IsNullOrWhiteSpace(description.Text) ? null : description.Text.Trim();
            try
            {
                if (category.CategoryId == 0) CategoryRepository.Insert(category); else CategoryRepository.Update(category);
                RefreshData();
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Could not save category", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void EditCustomer(Customer customer)
        {
            using var dialog = CreateDialog(customer.CustomerId == 0 ? "Add customer" : "Edit customer");
            var name = new TextBox { Text = customer.FullName, Dock = DockStyle.Fill };
            var phone = new TextBox { Text = customer.Phone ?? "", Dock = DockStyle.Fill };
            var email = new TextBox { Text = customer.Email ?? "", Dock = DockStyle.Fill };
            AddField(dialog, "Full name", name, 0);
            AddField(dialog, "Phone", phone, 1);
            AddField(dialog, "Email", email, 2);
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            if (string.IsNullOrWhiteSpace(name.Text)) { MessageBox.Show(this, "Enter the customer's name.", "Required field", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            customer.FullName = name.Text.Trim();
            customer.Phone = string.IsNullOrWhiteSpace(phone.Text) ? null : phone.Text.Trim();
            customer.Email = string.IsNullOrWhiteSpace(email.Text) ? null : email.Text.Trim();
            try
            {
                if (customer.CustomerId == 0) CustomerRepository.Insert(customer); else CustomerRepository.Update(customer);
                RefreshData();
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Could not save customer", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private static Form CreateDialog(string title)
        {
            var form = new Form { Text = title, Width = 460, Height = 330, MinimumSize = new Size(460, 300), FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, StartPosition = FormStartPosition.CenterParent, BackColor = UiTheme.Cream, Font = UiTheme.BodyFont };
            return form;
        }

        private static void AddField(Form form, string label, Control editor, int row)
        {
            var caption = new Label { Text = label, AutoSize = true, ForeColor = UiTheme.Muted, Location = new Point(24, 24 + row * 52) };
            editor.Location = new Point(140, 20 + row * 52);
            editor.Width = 275;
            UiTheme.StyleInput(editor);
            form.Controls.Add(caption);
            form.Controls.Add(editor);
            var save = form.Controls.OfType<Button>().FirstOrDefault();
            if (save == null)
            {
                save = UiTheme.Button("Save", true);
                save.Location = new Point(300, 240);
                save.DialogResult = DialogResult.OK;
                form.Controls.Add(save);
                form.AcceptButton = save;
            }
        }
    }
}
