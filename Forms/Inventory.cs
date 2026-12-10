using CoffeeShopManagement.Data;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CoffeeShopManagement.Forms
{
    public class InventoryForm : Form
    {
        private readonly DataGridView grid = new() { Dock = DockStyle.Fill, ReadOnly = true };

        public InventoryForm()
        {
            Text = "Inventory";
            UiTheme.StyleForm(this);
            Size = new Size(1080, 700);
            grid.AutoGenerateColumns = true;
            UiTheme.StyleGrid(grid);
            grid.CellFormatting += FormatStockStatus;

            var page = new Panel { Dock = DockStyle.Fill, BackColor = UiTheme.Cream, Padding = new Padding(22) };
            var title = new Panel { Dock = DockStyle.Top, Height = 90 };
            title.Controls.Add(new Label { Text = "Inventory", AutoSize = true, Font = UiTheme.HeadingFont, ForeColor = UiTheme.Coffee, Location = new Point(0, 2) });
            title.Controls.Add(new Label { Text = "Monitor on-hand stock and receive products into your store.", AutoSize = true, ForeColor = UiTheme.Muted, Location = new Point(2, 42) });
            var refresh = UiTheme.Button("Refresh");
            refresh.Location = new Point(820, 8);
            refresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            refresh.Click += (_, _) => LoadData();
            title.Controls.Add(refresh);
            var card = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(18) };
            card.Controls.Add(grid);
            var actions = new Panel { Dock = DockStyle.Bottom, Height = 64, BackColor = Color.White, Padding = new Padding(0, 10, 0, 0) };
            var stockIn = UiTheme.Button("＋  Stock in selected product", true);
            stockIn.Dock = DockStyle.Right;
            stockIn.Click += BtnStockIn_Click;
            actions.Controls.Add(stockIn);
            page.Controls.Add(card);
            page.Controls.Add(actions);
            page.Controls.Add(title);
            Controls.Add(page);
            Load += (_, _) => LoadData();
        }

        private void LoadData()
        {
            try
            {
                grid.DataSource = InventoryRepository.GetAll();
                if (grid.Columns.Contains("ProductId")) grid.Columns["ProductId"].HeaderText = "ID";
                if (grid.Columns.Contains("ProductName")) grid.Columns["ProductName"].HeaderText = "Product";
                if (grid.Columns.Contains("QuantityOnHand")) grid.Columns["QuantityOnHand"].HeaderText = "On hand";
                if (grid.Columns.Contains("ReorderLevel")) grid.Columns["ReorderLevel"].HeaderText = "Reorder at";
                if (grid.Columns.Contains("NeedsReorder"))
                {
                    grid.Columns["NeedsReorder"].HeaderText = "Stock status";
                    grid.Columns["NeedsReorder"].Width = 120;
                }
            }
            catch (Exception ex) { MessageBox.Show(this, $"Failed to load inventory: {ex.Message}", "Inventory", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void FormatStockStatus(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (grid.Columns[e.ColumnIndex].Name != "NeedsReorder" || e.Value is not bool low) return;
            e.Value = low ? "Low stock" : "In stock";
            e.CellStyle.ForeColor = low ? UiTheme.Red : UiTheme.Green;
            e.CellStyle.Font = new Font("Segoe UI Semibold", 9F);
            e.FormattingApplied = true;
        }

        private void BtnStockIn_Click(object? sender, EventArgs e)
        {
            if (grid.CurrentRow?.DataBoundItem is not InventoryItem item) return;
            string input = Microsoft.VisualBasic.Interaction.InputBox($"Quantity to add for {item.ProductName}:", "Receive stock", "1");
            if (!int.TryParse(input, out int quantity) || quantity <= 0) return;
            try
            {
                InventoryRepository.StockIn(item.ProductId, quantity, "Manual stock-in");
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show(this, $"Stock-in failed: {ex.Message}", "Inventory error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
