using System.Drawing;
using System.Windows.Forms;

namespace InventorySystem.UI
{
    //Colors, fonts, and small helpers so every screen looks the same
    public static class Theme
    {
        public static Color Primary = ColorTranslator.FromHtml("#EAB4AB");
        public static Color Secondary = ColorTranslator.FromHtml("#3F1114");
        public static Color Accent = ColorTranslator.FromHtml("#415512");

        //A lighter shade of the primary color (cards, input panel, alternate rows)
        public static Color PrimaryLight = ColorTranslator.FromHtml("#F6DDD8");

        public static Font NormalFont = new Font("Segoe UI", 10F);
        public static Font BoldFont = new Font("Segoe UI", 10F, FontStyle.Bold);
        public static Font HeadingFont = new Font("Segoe UI", 14F, FontStyle.Bold);
        public static Font TitleFont = new Font("Segoe UI", 18F, FontStyle.Bold);

        public static Label MakeLabel(string text, int x, int y)
        {
            Label label = new Label();
            label.Text = text;
            label.AutoSize = true;
            label.Location = new Point(x, y);
            label.ForeColor = Secondary;
            label.BackColor = Color.Transparent;
            label.Font = NormalFont;
            return label;
        }

        public static TextBox MakeTextBox(int x, int y, int width)
        {
            TextBox box = new TextBox();
            box.Location = new Point(x, y);
            box.Width = width;
            box.Font = NormalFont;
            box.BorderStyle = BorderStyle.FixedSingle;
            box.BackColor = Color.White;
            box.ForeColor = Secondary;
            return box;
        }

        public static ComboBox MakeComboBox(int x, int y, int width)
        {
            ComboBox box = new ComboBox();
            box.Location = new Point(x, y);
            box.Width = width;
            box.Font = NormalFont;
            box.DropDownStyle = ComboBoxStyle.DropDownList;
            box.FlatStyle = FlatStyle.Flat;
            box.BackColor = Color.White;
            box.ForeColor = Secondary;
            return box;
        }

        public static Button MakeButton(string text, int x, int y, int width, int height, Color backColor, Color foreColor)
        {
            Button button = new Button();
            button.Text = text;
            button.Location = new Point(x, y);
            button.Size = new Size(width, height);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = backColor;
            button.ForeColor = foreColor;
            button.Font = BoldFont;
            button.Cursor = Cursors.Hand;
            return button;
        }

        //Creates a table (DataGridView) with our colors
        public static DataGridView MakeGrid()
        {
            DataGridView grid = new DataGridView();
            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.RowHeadersVisible = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Primary;
            grid.BackgroundColor = PrimaryLight;
            grid.Font = NormalFont;
            grid.RowTemplate.Height = 30;

            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 38;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Secondary;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Primary;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Secondary;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Primary;
            grid.ColumnHeadersDefaultCellStyle.Font = BoldFont;

            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor = Secondary;
            grid.DefaultCellStyle.SelectionBackColor = Accent;
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
            grid.AlternatingRowsDefaultCellStyle.BackColor = PrimaryLight;
            grid.AlternatingRowsDefaultCellStyle.ForeColor = Secondary;

            return grid;
        }
    }
}
