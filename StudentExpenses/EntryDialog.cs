using System.Globalization;

namespace StudentExpenses;

internal sealed class EntryDialog : Form
{
    private readonly TextBox description = new() { Dock = DockStyle.Fill, MaxLength = 120 };
    private readonly ComboBox category = new()
    {
        Dock = DockStyle.Fill,
        DropDownStyle = ComboBoxStyle.DropDownList,
        FormattingEnabled = true
    };
    private readonly DateTimePicker date = new() { Dock = DockStyle.Fill, Format = DateTimePickerFormat.Short };
    private readonly NumericUpDown weeks = new()
    {
        Dock = DockStyle.Fill,
        Minimum = 1,
        Maximum = WeeklyBudget.MaximumWeeks,
        Value = WeeklyBudget.DefaultWeeks
    };
    private readonly NumericUpDown amount = new()
    {
        Dock = DockStyle.Fill,
        Maximum = ExpenseStore.MaximumAmount,
        DecimalPlaces = 2,
        ThousandsSeparator = true
    };

    public string Description => description.Text.Trim();
    public Category Category => (Category)category.SelectedItem!;
    public DateOnly Date => DateOnly.FromDateTime(date.Value);
    public decimal Amount => decimal.Round(amount.Value, 2);
    public int Weeks => (int)weeks.Value;

    public EntryDialog(StudentAccount account) : this("Set Money", 379, false)
    {
        amount.Value = account.Money;
        weeks.Value = account.BudgetWeeks > 0 ? account.BudgetWeeks : WeeklyBudget.DefaultWeeks;
        date.Value = account.BudgetStart?.ToDateTime(TimeOnly.MinValue) ?? WeeklyBudget.StartOfWeek(DateTime.Today);
        ActiveControl = amount;
    }

    public EntryDialog(Expense? expense) : this(expense is null ? "Add Expense" : "Edit Expense", 401, true)
    {
        category.Format += (_, args) =>
        {
            if (args.ListItem is Category value)
                args.Value = Appearance.CategoryText(value);
        };
        category.DataSource = Enum.GetValues<Category>();
        category.SelectedItem = expense?.Category ?? Category.FoodAndDrinks;
        description.Text = expense?.Description ?? string.Empty;
        date.Value = expense?.Date.ToDateTime(TimeOnly.MinValue) ?? DateTime.Today;
        amount.Value = expense?.Amount ?? 0m;
        ActiveControl = description;
    }

    private EntryDialog(string title, int height, bool isExpense)
    {
        Appearance.SetForm(this, title, new Size(408, height));
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MinimizeBox = false;
        MaximizeBox = false;
        ShowInTaskbar = false;
        BackColor = Color.White;

        var layout = Appearance.Column(new Padding(26, 21, 26, 19));
        var heading = Appearance.Label(title, 20, true);
        heading.Margin = new Padding(0, 0, 0, 16);
        Appearance.AddRow(layout, heading);
        if (isExpense)
        {
            AddField(layout, "Description", description);
            AddField(layout, "Category", category);
            AddField(layout, "Date", date);
        }

        string amountLabel = isExpense ? "Amount" : "Available school money";
        AddField(layout, $"{amountLabel} ({CultureInfo.CurrentCulture.NumberFormat.CurrencySymbol})", amount);
        if (!isExpense)
        {
            AddField(layout, "Number of weeks", weeks);
            AddField(layout, "First week starts", date);
            var preview = Appearance.Label(string.Empty, 11, true, Appearance.Accent);
            Appearance.AddRow(layout, preview);

            void UpdatePreview()
            {
                var (weeklyAmount, extraCents) = WeeklyBudget.Divide(Amount, Weeks);
                string money = Appearance.Currency(weeklyAmount);
                preview.Text = extraCents == 0
                    ? $"{money} per week"
                    : $"{money} to {Appearance.Currency(weeklyAmount + 0.01m)} per week";
            }

            amount.ValueChanged += (_, _) => UpdatePreview();
            weeks.ValueChanged += (_, _) => UpdatePreview();
            UpdatePreview();
        }

        var status = Appearance.Label(string.Empty, color: Appearance.Negative);
        status.MinimumSize = new Size(0, 24);
        Appearance.AddRow(layout, status);
        var save = Appearance.Button("Save", true);
        var cancel = Appearance.Button("Cancel");
        cancel.DialogResult = DialogResult.Cancel;
        var footer = Appearance.Actions(cancel, save);
        footer.Dock = DockStyle.Right;
        Appearance.AddRow(layout, footer);
        Controls.Add(layout);

        AcceptButton = save;
        CancelButton = cancel;
        save.Click += (_, _) =>
        {
            if (isExpense && Description.Length == 0)
            {
                status.Text = "Enter a description.";
                description.Focus();
                return;
            }

            if (isExpense && Amount <= 0)
            {
                status.Text = "Enter an amount greater than zero.";
                amount.Focus();
                return;
            }

            DialogResult = DialogResult.OK;
        };
    }

    private static void AddField(TableLayoutPanel layout, string text, Control field)
    {
        var label = Appearance.Label(text);
        label.Margin = new Padding(0, 0, 0, 5);
        field.Margin = new Padding(0, 0, 0, 10);
        field.Font = new Font("Segoe UI", 11);
        field.AccessibleName = text;
        Appearance.AddRow(layout, label);
        Appearance.AddRow(layout, field);
    }
}
