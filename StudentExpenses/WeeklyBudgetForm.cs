using System.Globalization;

namespace StudentExpenses;

internal sealed class WeeklyBudgetForm : Form
{
    public WeeklyBudgetForm(StudentAccount account)
    {
        Appearance.SetForm(this, "Weekly Budget", new Size(720, 440));
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(680, 360);
        ShowInTaskbar = false;
        MinimizeBox = false;
        MaximizeBox = false;

        var layout = Appearance.Column(new Padding(24, 20, 24, 20));
        var heading = Appearance.Label("Weekly Budget", 20, true);
        heading.Margin = new Padding(0, 0, 0, 14);
        Appearance.AddRow(layout, heading);

        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders,
            MultiSelect = false,
            ReadOnly = true,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            Margin = Padding.Empty,
            AccessibleName = "Weekly budget and expenses"
        };
        Appearance.StyleGrid(grid, Font);
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Week", FillWeight = 12, SortMode = DataGridViewColumnSortMode.NotSortable
        });
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Dates", FillWeight = 31, SortMode = DataGridViewColumnSortMode.NotSortable
        });
        foreach (string title in new[] { "Budget", "Spent", "Left" })
        {
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = title,
                FillWeight = 19,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                HeaderCell = { Style = { Alignment = DataGridViewContentAlignment.MiddleRight } },
                DefaultCellStyle = { Format = "C2", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
        }

        BudgetWeek[] weeks = WeeklyBudget.Calculate(account);
        DateOnly today = DateOnly.FromDateTime(DateTime.Today);
        for (int index = 0; index < weeks.Length; index++)
        {
            BudgetWeek week = weeks[index];
            string dates = $"{week.Start.ToString("d", CultureInfo.CurrentCulture)} – {week.End.ToString("d", CultureInfo.CurrentCulture)}";
            int row = grid.Rows.Add(index + 1, dates, week.Budget, week.Spent, week.Remaining);
            if (today >= week.Start && today <= week.End)
                grid.Rows[row].DefaultCellStyle.BackColor = Appearance.Tint;
            if (week.Remaining < 0)
            {
                grid.Rows[row].Cells[4].Style.ForeColor = Appearance.Negative;
                grid.Rows[row].Cells[4].Style.SelectionForeColor = Appearance.Negative;
            }
        }

        var frame = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Appearance.Line,
            Margin = Padding.Empty,
            Padding = new Padding(1),
            Controls = { grid }
        };
        Appearance.AddRow(layout, frame, 100);

        decimal outsideBudget = account.Expenses.Sum(expense => expense.Amount) - weeks.Sum(week => week.Spent);
        if (outsideBudget > 0)
        {
            var outside = Appearance.Label($"Spent outside these weeks: {Appearance.Currency(outsideBudget)}",
                color: Appearance.Muted);
            outside.Margin = new Padding(0, 10, 0, 0);
            Appearance.AddRow(layout, outside);
        }

        Controls.Add(layout);
        Shown += (_, _) => grid.ClearSelection();
    }

    protected override bool ProcessDialogKey(Keys keyData)
    {
        if (keyData != Keys.Escape)
            return base.ProcessDialogKey(keyData);

        DialogResult = DialogResult.Cancel;
        return true;
    }
}
