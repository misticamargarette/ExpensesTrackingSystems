namespace StudentExpenses;

internal sealed record BudgetWeek(DateOnly Start, decimal Budget, decimal Spent)
{
    public DateOnly End => Start.AddDays(6);
    public decimal Remaining => Budget - Spent;
}

internal static class WeeklyBudget
{
    public const int DefaultWeeks = 4;
    public const int MaximumWeeks = 52;

    public static DateTime StartOfWeek(DateTime date) =>
        date.Date.AddDays(-((7 + (int)date.DayOfWeek - (int)DayOfWeek.Monday) % 7));

    public static (decimal Amount, long ExtraCents) Divide(decimal money, int weeks)
    {
        long cents = (long)(money * 100);
        long baseCents = Math.DivRem(cents, weeks, out long extraCents);
        return (baseCents / 100m, extraCents);
    }

    public static BudgetWeek[] Calculate(StudentAccount account)
    {
        if (account.BudgetStart is not DateOnly start || account.BudgetWeeks < 1)
            return [];

        int count = account.BudgetWeeks;
        var (amount, extraCents) = Divide(account.Money, count);
        var spending = new decimal[count];
        foreach (Expense expense in account.Expenses)
        {
            int daysFromStart = expense.Date.DayNumber - start.DayNumber;
            if (daysFromStart >= 0 && daysFromStart < count * 7)
                spending[daysFromStart / 7] += expense.Amount;
        }

        var weeks = new BudgetWeek[count];
        for (int index = 0; index < count; index++)
        {
            decimal budget = amount + (index < extraCents ? 0.01m : 0m);
            weeks[index] = new BudgetWeek(start.AddDays(index * 7), budget, spending[index]);
        }

        return weeks;
    }
}
