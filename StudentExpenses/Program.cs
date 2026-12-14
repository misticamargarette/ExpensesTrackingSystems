namespace StudentExpenses;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        using var instance = new Mutex(true, @"Local\StudentExpenses", out bool firstInstance);
        if (!firstInstance)
        {
            MessageBox.Show("Student Expenses is already open.", "Student Expenses");
            return;
        }

        string directory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Student Expenses");
        try
        {
            var store = new ExpenseStore(Path.Combine(directory, "data.json"));
            while (true)
            {
                using var login = new LoginForm(store);
                if (login.ShowDialog() != DialogResult.OK || login.AccountId is not Guid accountId)
                    return;

                using var dashboard = new DashboardForm(store, accountId);
                if (dashboard.ShowDialog() != DialogResult.Retry)
                    return;
            }
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or System.Text.Json.JsonException)
        {
            MessageBox.Show("Student Expenses could not read its saved data.\n\n" + error.Message,
                "Student Expenses", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
