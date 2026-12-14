namespace StudentExpenses;

internal sealed class DashboardForm : Form
{
    private readonly ExpenseStore store;
    private readonly Guid accountId;
    private readonly Label money = Appearance.Label(string.Empty, 24, true);
    private readonly Label spent = Appearance.Label(string.Empty, 24, true);
    private readonly Label remaining = Appearance.Label(string.Empty, 29, true);
    private readonly Dictionary<Category, Label> categoryTotals = [];
    private readonly Label expenseCount = Appearance.Label(string.Empty, 9, color: Appearance.Muted);
    private readonly Label emptyMessage = Appearance.Label("No expenses yet. Use Add Expense to record your first one.",
        color: Appearance.Muted);
    private readonly Button edit = Appearance.Button("Edit");
    private readonly Button delete = Appearance.Button("Delete");
    private readonly DataGridView expenses = new()
    {
        Dock = DockStyle.Fill,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        AllowUserToResizeRows = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        MultiSelect = false,
        ReadOnly = true,
        RowHeadersVisible = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        BackgroundColor = Color.White,
        BorderStyle = BorderStyle.None,
        AccessibleName = "School expenses",
        Margin = Padding.Empty
    };

    public DashboardForm(ExpenseStore store, Guid accountId)
    {
        this.store = store;
        this.accountId = accountId;
        Appearance.SetForm(this, "Student Expenses", new Size(1060, 700));
        MinimumSize = new Size(840, 632);

        var shell = Appearance.Column(Padding.Empty);
        var brand = Appearance.Label("Student Expenses", 13, true, Appearance.Accent);
        brand.Anchor = AnchorStyles.Left;
        var logout = Appearance.Button("Log out");
        var account = Appearance.Label(store.GetAccount(accountId).Username, 10, color: Appearance.Muted);
        account.Anchor = AnchorStyles.Left;
        account.Margin = new Padding(0, 0, 8, 0);
        var accountActions = Appearance.Actions(logout);
        accountActions.Controls.Add(account);
        accountActions.Controls.SetChildIndex(account, 0);
        var header = Appearance.Toolbar(brand, accountActions);
        header.BackColor = Color.White;
        header.Padding = new Padding(30, 10, 30, 10);
        Appearance.AddRow(shell, header);
        Appearance.AddRow(shell, new Panel { BackColor = Appearance.Line, Height = 1, Dock = DockStyle.Top, Margin = Padding.Empty });
        logout.Click += (_, _) => DialogResult = DialogResult.Retry;

        var layout = Appearance.Column(new Padding(30, 19, 30, 18));
        var title = Appearance.Label("Dashboard", 24, true);
        title.Anchor = AnchorStyles.Left;
        var setMoney = Appearance.Button("Set Money");
        var weeklyBudget = Appearance.Button("Weekly Budget");
        var overviewHeading = Appearance.Toolbar(title, Appearance.Actions(weeklyBudget, setMoney));
        overviewHeading.Margin = new Padding(0, 0, 0, 13);
        Appearance.AddRow(layout, overviewHeading);

        var summary = MetricRow(new Padding(0, 0, 0, 19), 40, 30, 30);
        AddMetric(summary, 0, "Money left", remaining, new Padding(18, 12, 18, 12), Appearance.Accent, Appearance.Tint);
        AddMetric(summary, 1, "Money set", money, new Padding(18, 17, 18, 12), Color.White, Appearance.Muted);
        AddMetric(summary, 2, "Total spent", spent, new Padding(18, 17, 18, 12), Color.White, Appearance.Muted);
        Appearance.AddRow(layout, summary);

        var categories = Enum.GetValues<Category>();
        var categoryHeading = Appearance.Label("Spending by category", 12, true);
        categoryHeading.Margin = new Padding(0, 0, 0, 9);
        Appearance.AddRow(layout, categoryHeading);

        var totals = MetricRow(new Padding(0, 0, 0, 17), categories.Select(_ => 100f / categories.Length).ToArray());
        for (int index = 0; index < categories.Length; index++)
        {
            Category category = categories[index];
            var total = Appearance.Label(string.Empty, 13, true);
            categoryTotals.Add(category, total);
            AddMetric(totals, index, Appearance.CategoryText(category), total, new Padding(13, 8, 13, 8), Color.White, Appearance.Muted);
        }
        Appearance.AddRow(layout, totals);

        var heading = Appearance.Label("School expenses", 15, true);
        heading.Anchor = AnchorStyles.Left;
        var add = Appearance.Button("Add Expense", true);
        var ledgerHeading = Appearance.Toolbar(heading, Appearance.Actions(edit, delete, add));
        ledgerHeading.Margin = new Padding(0, 0, 0, 10);
        Appearance.AddRow(layout, ledgerHeading);

        var ledger = new Panel
        {
            BackColor = Appearance.Line,
            Dock = DockStyle.Fill,
            Margin = Padding.Empty,
            Padding = new Padding(1),
            Controls = { expenses }
        };
        emptyMessage.Location = new Point(16, 54);
        emptyMessage.BackColor = Color.White;
        expenses.Controls.Add(emptyMessage);
        Appearance.AddRow(layout, ledger, 100);

        expenseCount.Margin = new Padding(0, 9, 0, 0);
        Appearance.AddRow(layout, expenseCount);
        Appearance.AddRow(shell, layout, 100);
        Controls.Add(shell);

        ConfigureGrid();
        add.Click += (_, _) => EditExpense(null);
        edit.Click += (_, _) => OpenSelectedExpense();
        delete.Click += (_, _) => DeleteExpense();
        setMoney.Click += (_, _) => SetMoney();
        weeklyBudget.Click += (_, _) => ShowWeeklyBudget();
        expenses.SelectionChanged += (_, _) => UpdateActions();
        expenses.CellDoubleClick += (_, args) =>
        {
            if (args.RowIndex >= 0)
                OpenSelectedExpense();
        };
        RefreshDashboard();
    }

    private Expense? SelectedExpense => expenses.SelectedRows.Count == 1
        ? expenses.SelectedRows[0].Tag as Expense
        : null;

    private static TableLayoutPanel MetricRow(Padding margin, params float[] widths)
    {
        var row = new TableLayoutPanel
        {
            AutoSize = true,
            ColumnCount = widths.Length,
            RowCount = 1,
            Dock = DockStyle.Fill,
            BackColor = Appearance.Line,
            Padding = new Padding(1),
            Margin = margin
        };
        foreach (float width in widths)
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width));
        return row;
    }

    private static void AddMetric(TableLayoutPanel row, int index, string caption, Label value, Padding padding,
        Color background, Color captionColor)
    {
        var metric = Appearance.Column(padding);
        metric.AutoSize = true;
        metric.BackColor = background;
        metric.Margin = new Padding(0, 0, index == row.ColumnCount - 1 ? 0 : 1, 0);
        var label = Appearance.Label(caption, color: captionColor);
        label.Margin = new Padding(0, 0, 0, 3);
        Appearance.AddRow(metric, label);
        Appearance.AddRow(metric, value);
        row.Controls.Add(metric, index, 0);
    }

    private void ConfigureGrid()
    {
        Appearance.StyleGrid(expenses, Font);

        expenses.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Date", FillWeight = 18 });
        expenses.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Description", FillWeight = 43, DefaultCellStyle = { WrapMode = DataGridViewTriState.True }
        });
        expenses.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Category", FillWeight = 18 });
        expenses.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Amount", FillWeight = 21,
            HeaderCell = { Style = { Alignment = DataGridViewContentAlignment.MiddleRight } },
            DefaultCellStyle = { Format = "C2", Alignment = DataGridViewContentAlignment.MiddleRight }
        });
        expenses.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
    }

    private void RefreshDashboard()
    {
        StudentAccount account = store.GetAccount(accountId);
        decimal totalSpent = account.Expenses.Sum(expense => expense.Amount);
        decimal balance = account.Money - totalSpent;
        money.Text = Appearance.Currency(account.Money);
        spent.Text = Appearance.Currency(totalSpent);
        remaining.Text = Appearance.Currency(balance);
        remaining.ForeColor = balance < 0 ? Color.FromArgb(255, 206, 201) : Color.White;
        foreach (var (category, label) in categoryTotals)
        {
            decimal categoryTotal = account.Expenses.Where(expense => expense.Category == category)
                .Sum(expense => expense.Amount);
            label.Text = Appearance.Currency(categoryTotal);
        }

        expenses.Rows.Clear();
        foreach (Expense expense in account.Expenses.Reverse().OrderByDescending(expense => expense.Date))
        {
            int row = expenses.Rows.Add(expense.Date, expense.Description, Appearance.CategoryText(expense.Category), expense.Amount);
            expenses.Rows[row].Tag = expense;
        }
        expenses.ClearSelection();
        int count = account.Expenses.Length;
        emptyMessage.Visible = count == 0;
        expenseCount.Text = count == 1 ? "1 expense" : $"{count} expenses";
        UpdateActions();
    }

    private void UpdateActions()
    {
        edit.Enabled = SelectedExpense is not null;
        delete.Enabled = edit.Enabled;
    }

    private void SetMoney()
    {
        using var dialog = new EntryDialog(store.GetAccount(accountId));
        if (dialog.ShowDialog(this) == DialogResult.OK &&
            Appearance.TrySave(this, () => store.SetMoney(accountId, dialog.Amount, dialog.Date, dialog.Weeks)))
            RefreshDashboard();
    }

    private void ShowWeeklyBudget()
    {
        StudentAccount account = store.GetAccount(accountId);
        if (account.BudgetStart is null)
        {
            SetMoney();
            account = store.GetAccount(accountId);
        }

        if (account.BudgetStart is not null)
        {
            using var breakdown = new WeeklyBudgetForm(account);
            breakdown.ShowDialog(this);
        }
    }

    private void OpenSelectedExpense()
    {
        if (SelectedExpense is Expense expense)
            EditExpense(expense);
    }

    private void EditExpense(Expense? expense)
    {
        using var dialog = new EntryDialog(expense);
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        bool saved = Appearance.TrySave(this, () =>
        {
            if (expense is null)
                store.AddExpense(accountId, dialog.Description, dialog.Category, dialog.Amount, dialog.Date);
            else
                store.UpdateExpense(accountId, expense.Id, dialog.Description, dialog.Category, dialog.Amount, dialog.Date);
        });
        if (saved)
            RefreshDashboard();
    }

    private void DeleteExpense()
    {
        if (SelectedExpense is not Expense expense)
            return;

        var result = MessageBox.Show(this, $"Delete the expense “{expense.Description}”?", "Delete Expense",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
        if (result == DialogResult.Yes && Appearance.TrySave(this, () => store.DeleteExpense(accountId, expense.Id)))
            RefreshDashboard();
    }
}
