namespace StudentExpenses;

internal sealed class LoginForm : Form
{
    private readonly ExpenseStore store;
    private readonly TextBox username = new() { Dock = DockStyle.Fill, MaxLength = 32 };
    private readonly TextBox password = new() { Dock = DockStyle.Fill, MaxLength = 128, UseSystemPasswordChar = true };
    private readonly TextBox confirmation = new() { Dock = DockStyle.Fill, MaxLength = 128, UseSystemPasswordChar = true };
    private readonly Label heading = Appearance.Label("Log in", 20, true);
    private readonly Label confirmationLabel = Appearance.Label("Confirm password");
    private readonly Label status = Appearance.Label(string.Empty, color: Appearance.Negative);
    private readonly Button submit = Appearance.Button("Log in", true);
    private readonly Button switchMode = Appearance.Button("Create an account");
    private bool registering;

    public Guid? AccountId { get; private set; }

    public LoginForm(ExpenseStore store)
    {
        this.store = store;
        Appearance.SetForm(this, "Student Expenses", new Size(424, 384));
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var layout = Appearance.Column(new Padding(32, 27, 32, 25));
        layout.BackColor = Color.White;
        var brand = Appearance.Label("Student Expenses", 12, true, Appearance.Accent);
        brand.Margin = new Padding(0, 0, 0, 15);
        heading.Margin = new Padding(0, 0, 0, 19);
        status.MinimumSize = new Size(0, 23);
        status.MaximumSize = new Size(360, 0);
        status.Margin = new Padding(0, 0, 0, 6);

        Appearance.AddRow(layout, brand);
        Appearance.AddRow(layout, heading);
        AddField(layout, Appearance.Label("Username"), username);
        AddField(layout, Appearance.Label("Password"), password);
        AddField(layout, confirmationLabel, confirmation);
        Appearance.AddRow(layout, status);
        submit.Dock = DockStyle.Fill;
        switchMode.Dock = DockStyle.Fill;
        switchMode.Margin = new Padding(0, 8, 0, 0);
        Appearance.AddRow(layout, submit);
        Appearance.AddRow(layout, switchMode);
        Controls.Add(layout);

        confirmationLabel.Visible = false;
        confirmation.Visible = false;
        AcceptButton = submit;
        ActiveControl = username;
        submit.Click += (_, _) => Submit();
        switchMode.Click += (_, _) => SwitchMode();
    }

    private static void AddField(TableLayoutPanel layout, Label label, TextBox input)
    {
        label.Margin = new Padding(0, 0, 0, 5);
        input.Margin = new Padding(0, 0, 0, 10);
        input.Font = new Font("Segoe UI", 12);
        input.AccessibleName = label.Text;
        Appearance.AddRow(layout, label);
        Appearance.AddRow(layout, input);
    }

    private void SwitchMode()
    {
        registering = !registering;
        heading.Text = registering ? "Create an account" : "Log in";
        submit.Text = registering ? "Register" : "Log in";
        switchMode.Text = registering ? "Back to log in" : "Create an account";
        confirmationLabel.Visible = registering;
        confirmation.Visible = registering;
        int height = LogicalToDeviceUnits(registering ? 446 : 384);
        ClientSize = new Size(ClientSize.Width, height);
        password.Clear();
        confirmation.Clear();
        status.Text = string.Empty;
        username.Focus();
    }

    private void Submit()
    {
        string name = username.Text.Trim();
        if (name.Length == 0 || password.Text.Length == 0)
        {
            status.Text = "Enter your username and password.";
            return;
        }

        if (registering)
        {
            if (password.Text.Length < 8)
            {
                status.Text = "Use at least 8 characters for your password.";
                return;
            }

            if (password.Text != confirmation.Text)
            {
                status.Text = "The passwords must match.";
                return;
            }

            if (!Appearance.TrySave(this, () => AccountId = store.Register(name, password.Text)))
                return;

            status.Text = "That username is already taken.";
        }
        else
        {
            AccountId = store.Authenticate(name, password.Text);
            status.Text = "The username or password is incorrect.";
        }

        if (AccountId.HasValue)
            DialogResult = DialogResult.OK;
    }
}
