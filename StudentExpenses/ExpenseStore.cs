using System.Security.Cryptography;
using System.Text.Json;

namespace StudentExpenses;

internal enum Category
{
    FoodAndDrinks = 0,
    Transport = 2,
    Supplies = 3,
    Other = 4
}

internal sealed record Expense(Guid Id, string Description, Category Category, decimal Amount, DateOnly Date);

internal sealed record StudentAccount(
    Guid Id, string Username, byte[] Salt, byte[] PasswordHash, decimal Money, Expense[] Expenses,
    DateOnly? BudgetStart = null, int BudgetWeeks = 0);

internal sealed class ExpenseStore
{
    public const decimal MaximumAmount = 999_999_999.99m;
    private const int LegacyDrinkCategory = 1;
    private readonly string path;
    private StudentAccount[] accounts;

    public ExpenseStore(string path)
    {
        this.path = path;
        accounts = File.Exists(path)
            ? LoadAccounts(path)
            : [];
    }

    private static StudentAccount[] LoadAccounts(string path)
    {
        var saved = JsonSerializer.Deserialize<StudentAccount[]>(File.ReadAllText(path))
            ?? throw new JsonException("The saved account data is empty.");
        foreach (StudentAccount account in saved)
        {
            for (int index = 0; index < account.Expenses.Length; index++)
            {
                Expense expense = account.Expenses[index];
                if ((int)expense.Category == LegacyDrinkCategory)
                    account.Expenses[index] = expense with { Category = Category.FoodAndDrinks };
            }
        }
        return saved;
    }

    public StudentAccount GetAccount(Guid id) => accounts.Single(account => account.Id == id);

    public Guid? Authenticate(string username, string password)
    {
        StudentAccount? account = FindUsername(username);
        if (account is null)
            return null;

        byte[] candidate = HashPassword(password, account.Salt);
        return CryptographicOperations.FixedTimeEquals(candidate, account.PasswordHash) ? account.Id : null;
    }

    public Guid? Register(string username, string password)
    {
        username = username.Trim();
        if (FindUsername(username) is not null)
            return null;

        byte[] salt = RandomNumberGenerator.GetBytes(16);
        var account = new StudentAccount(Guid.NewGuid(), username, salt, HashPassword(password, salt), 0m, []);
        Save([.. accounts, account]);
        return account.Id;
    }

    public void SetMoney(Guid accountId, decimal money, DateOnly budgetStart, int budgetWeeks)
    {
        ValidateAmount(money, 0m);
        ArgumentOutOfRangeException.ThrowIfLessThan(budgetWeeks, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(budgetWeeks, WeeklyBudget.MaximumWeeks);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(budgetStart, DateOnly.MaxValue.AddDays(1 - budgetWeeks * 7));
        SaveAccount(GetAccount(accountId) with { Money = money, BudgetStart = budgetStart, BudgetWeeks = budgetWeeks });
    }

    public void AddExpense(Guid accountId, string description, Category category, decimal amount, DateOnly date)
    {
        var account = GetAccount(accountId);
        var expense = CreateExpense(Guid.NewGuid(), description, category, amount, date);
        SaveAccount(account with { Expenses = [.. account.Expenses, expense] });
    }

    public void UpdateExpense(Guid accountId, Guid expenseId, string description, Category category, decimal amount, DateOnly date)
    {
        var account = GetAccount(accountId);
        var updated = CreateExpense(expenseId, description, category, amount, date);
        SaveAccount(account with
        {
            Expenses = account.Expenses.Select(expense => expense.Id == expenseId ? updated : expense).ToArray()
        });
    }

    public void DeleteExpense(Guid accountId, Guid expenseId)
    {
        var account = GetAccount(accountId);
        SaveAccount(account with { Expenses = account.Expenses.Where(expense => expense.Id != expenseId).ToArray() });
    }

    private StudentAccount? FindUsername(string username) => accounts.FirstOrDefault(account =>
        string.Equals(account.Username, username.Trim(), StringComparison.OrdinalIgnoreCase));

    private static byte[] HashPassword(string password, byte[] salt) =>
        Rfc2898DeriveBytes.Pbkdf2(password, salt, 600_000, HashAlgorithmName.SHA256, 32);

    private static Expense CreateExpense(Guid id, string description, Category category, decimal amount, DateOnly date)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(description);
        ValidateAmount(amount, 0.01m);
        return new Expense(id, description.Trim(), category, amount, date);
    }

    private static void ValidateAmount(decimal amount, decimal minimum)
    {
        if (amount < minimum || amount > MaximumAmount || decimal.Round(amount, 2) != amount)
            throw new ArgumentOutOfRangeException(nameof(amount));
    }

    private void SaveAccount(StudentAccount updated) =>
        Save(accounts.Select(account => account.Id == updated.Id ? updated : account).ToArray());

    private void Save(StudentAccount[] updated)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        string temporaryPath = path + ".tmp";
        File.WriteAllText(temporaryPath, JsonSerializer.Serialize(updated));
        File.Move(temporaryPath, path, overwrite: true);
        accounts = updated;
    }
}
