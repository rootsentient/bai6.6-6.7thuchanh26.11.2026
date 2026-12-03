namespace PowerGrid.GUI;
internal static class Ui
{
    public static readonly Color Navy = Color.FromArgb(22, 53, 87);
    public static readonly Color Blue = Color.FromArgb(25, 105, 170);
    public static readonly Color Surface = Color.FromArgb(240, 245, 250);
    public static Button Button(string text, int width = 150) => new() { Text = text, Width = width, Height = 36, FlatStyle = FlatStyle.Flat, BackColor = Blue, ForeColor = Color.White, Margin = new Padding(4), Cursor = Cursors.Hand };
    public static Label Label(string text) => new() { Text = text, AutoSize = true, Margin = new Padding(5, 9, 5, 5) };
    public static Label Heading(string text) => new() { Text = text, Dock = DockStyle.Top, Height = 54, BackColor = Navy, ForeColor = Color.White, Font = new Font("Segoe UI", 15, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(16,0,0,0) };
    public static void Grid(DataGridView grid)
    {
        grid.Dock = DockStyle.Fill; grid.ReadOnly = true; grid.AllowUserToAddRows = false; grid.AllowUserToDeleteRows = false;
        grid.AutoGenerateColumns = false; grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect; grid.MultiSelect = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; grid.RowHeadersVisible = false; grid.BackgroundColor = Color.White;
        grid.EnableHeadersVisualStyles = false; grid.ColumnHeadersDefaultCellStyle.BackColor = Navy; grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.ColumnHeadersHeight = 36; grid.RowTemplate.Height = 30; grid.AlternatingRowsDefaultCellStyle.BackColor = Surface;
    }
    public static void Col(DataGridView grid, string property, string caption, float weight = 100, string? format = null)
    {
        var c = new DataGridViewTextBoxColumn { DataPropertyName = property, HeaderText = caption, FillWeight = weight, SortMode = DataGridViewColumnSortMode.NotSortable };
        if (format != null) c.DefaultCellStyle.Format = format;
        grid.Columns.Add(c);
    }
}
