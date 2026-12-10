using System.Drawing;
using System.Windows.Forms;

namespace CoffeeShopManagement.Forms
{
    internal static class UiTheme
    {
        public static readonly Color Coffee = Color.FromArgb(75, 48, 40);
        public static readonly Color Brown = Color.FromArgb(139, 94, 60);
        public static readonly Color Cream = Color.FromArgb(248, 245, 240);
        public static readonly Color Caramel = Color.FromArgb(197, 139, 85);
        public static readonly Color Ink = Color.FromArgb(41, 37, 36);
        public static readonly Color Muted = Color.FromArgb(125, 116, 108);
        public static readonly Color Border = Color.FromArgb(234, 228, 220);
        public static readonly Color Green = Color.FromArgb(76, 175, 120);
        public static readonly Color Red = Color.FromArgb(229, 115, 115);
        public static readonly Font BodyFont = new("Segoe UI", 9F);
        public static readonly Font HeadingFont = new("Segoe UI Semibold", 18F);

        public static void StyleForm(Form form)
        {
            form.BackColor = Cream;
            form.ForeColor = Ink;
            form.Font = BodyFont;
            form.StartPosition = FormStartPosition.CenterScreen;
            form.MinimumSize = new Size(920, 620);
        }

        public static Button Button(string text, bool primary = false)
        {
            var button = new Button
            {
                Text = text,
                AutoSize = true,
                MinimumSize = new Size(104, 38),
                Padding = new Padding(12, 0, 12, 0),
                FlatStyle = FlatStyle.Flat,
                BackColor = primary ? Coffee : Color.White,
                ForeColor = primary ? Color.White : Coffee,
                Font = new Font("Segoe UI Semibold", 9F),
                Cursor = Cursors.Hand,
                Margin = new Padding(5)
            };
            button.FlatAppearance.BorderColor = primary ? Coffee : Border;
            button.FlatAppearance.MouseOverBackColor = primary ? Brown : Cream;
            button.FlatAppearance.BorderSize = 1;
            return button;
        }

        public static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Border;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Cream;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Muted;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9F);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 8, 8, 8);
            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor = Ink;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(242, 232, 220);
            grid.DefaultCellStyle.SelectionForeColor = Ink;
            grid.DefaultCellStyle.Padding = new Padding(8, 6, 8, 6);
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToResizeRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowTemplate.Height = 40;
        }

        public static Label Heading(string text) => new()
        {
            Text = text,
            AutoSize = true,
            ForeColor = Coffee,
            Font = HeadingFont,
            Margin = new Padding(0, 0, 0, 8)
        };

        public static Panel Card(Control content, int padding = 18)
        {
            var card = new Panel
            {
                BackColor = Color.White,
                Padding = new Padding(padding),
                Margin = new Padding(0, 0, 14, 14),
                Dock = DockStyle.Fill
            };
            card.Controls.Add(content);
            content.Dock = DockStyle.Fill;
            return card;
        }

        public static void StyleInput(Control control)
        {
            control.Font = BodyFont;
            control.ForeColor = Ink;
            if (control is TextBox textBox)
            {
                textBox.BorderStyle = BorderStyle.FixedSingle;
            }
            else if (control is ComboBox comboBox)
            {
                comboBox.FlatStyle = FlatStyle.Flat;
                comboBox.BackColor = Color.White;
            }
            else if (control is NumericUpDown numeric)
            {
                numeric.BorderStyle = BorderStyle.FixedSingle;
                numeric.BackColor = Color.White;
            }
        }
    }
}
