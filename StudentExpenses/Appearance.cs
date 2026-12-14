using System.Globalization;

namespace StudentExpenses;

internal static class Appearance
{
    public static readonly Color Background = Color.FromArgb(246, 247, 243);
    public static readonly Color Ink = Color.FromArgb(27, 36, 31);
    public static readonly Color Muted = Color.FromArgb(82, 94, 86);
    public static readonly Color Accent = Color.FromArgb(32, 79, 61);
    public static readonly Color AccentHover = Color.FromArgb(40, 96, 74);
    public static readonly Color Line = Color.FromArgb(218, 224, 216);
    public static readonly Color Tint = Color.FromArgb(231, 239, 231);
    public static readonly Color Negative = Color.FromArgb(150, 42, 48);

    public static string Currency(decimal amount) => amount.ToString("C2", CultureInfo.CurrentCulture);

    public static string CategoryText(Category category) =>
        category == Category.FoodAndDrinks ? "Food & Drinks" : category.ToString();

    public static void SetForm(Form form, string title, Size size)
    {
        form.Text = title;
        form.ClientSize = size;
        form.StartPosition = FormStartPosition.CenterScreen;
        form.BackColor = Background;
        form.ForeColor = Ink;
        form.Font = new Font("Segoe UI", 10);
        form.AutoScaleMode = AutoScaleMode.Dpi;
    }

    public static Label Label(string text, float size = 10, bool bold = false, Color? color = null) => new()
    {
        Text = text,
        AutoSize = true,
        UseMnemonic = false,
        ForeColor = color ?? Ink,
        Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular),
        Margin = Padding.Empty
    };

    public static Button Button(string text, bool primary = false) => new()
    {
        Text = text,
        AutoSize = true,
        MinimumSize = new Size(84, 38),
        Padding = new Padding(12, 0, 12, 0),
        BackColor = primary ? Accent : Color.White,
        ForeColor = primary ? Color.White : Ink,
        FlatStyle = FlatStyle.Flat,
        FlatAppearance =
        {
            BorderSize = primary ? 0 : 1,
            BorderColor = Line,
            MouseOverBackColor = primary ? AccentHover : Tint,
            MouseDownBackColor = primary ? Accent : Line
        },
        UseVisualStyleBackColor = false,
        Cursor = Cursors.Hand,
        Margin = Padding.Empty
    };

    public static bool TrySave(IWin32Window owner, Action save)
    {
        try
        {
            save();
            return true;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(owner, "Your changes could not be saved.\n\n" + error.Message,
                "Student Expenses", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }

    public static TableLayoutPanel Column(Padding padding) => new()
    {
        ColumnCount = 1,
        Dock = DockStyle.Fill,
        Padding = padding,
        Margin = Padding.Empty
    };

    public static TableLayoutPanel Toolbar(Control left, Control right) => new()
    {
        AutoSize = true,
        ColumnCount = 2,
        ColumnStyles = { new ColumnStyle(SizeType.Percent, 100), new ColumnStyle(SizeType.AutoSize) },
        Controls = { left, right },
        Dock = DockStyle.Fill,
        Margin = Padding.Empty
    };

    public static void StyleGrid(DataGridView grid, Font font)
    {
        grid.GridColor = Line;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Tint;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Ink;
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Tint;
        grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Ink;
        grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(11, 0, 11, 0);
        grid.ColumnHeadersDefaultCellStyle.Font = new Font(font, FontStyle.Bold);
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        grid.ColumnHeadersHeight = 36;
        grid.DefaultCellStyle.ForeColor = Ink;
        grid.DefaultCellStyle.SelectionBackColor = Tint;
        grid.DefaultCellStyle.SelectionForeColor = Ink;
        grid.DefaultCellStyle.Padding = new Padding(12, 7, 12, 7);
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
    }

    public static void AddRow(TableLayoutPanel layout, Control control, float remainingPercent = 0)
    {
        int row = layout.RowCount++;
        layout.RowStyles.Add(remainingPercent > 0
            ? new RowStyle(SizeType.Percent, remainingPercent)
            : new RowStyle(SizeType.AutoSize));
        layout.Controls.Add(control, 0, row);
    }

    public static FlowLayoutPanel Actions(params Button[] buttons)
    {
        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = false,
            Margin = Padding.Empty
        };
        for (int index = 0; index < buttons.Length; index++)
        {
            Button button = buttons[index];
            button.Margin = new Padding(index == 0 ? 0 : 8, 0, 0, 0);
            actions.Controls.Add(button);
        }
        return actions;
    }
}
