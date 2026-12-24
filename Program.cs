Dictionary<string, int> totals = new Dictionary<string, int>();

while (true) {
    Console.WriteLine("Enter category and amount");

    string? category = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(category)) {
        continue;
    }

    category = category.Trim();

    if (category.Equals("stop", StringComparison.OrdinalIgnoreCase))
    {
        break;
    }

    Console.WriteLine($"Enter amount for category: {category}");

    string? amount = Console.ReadLine();

    if (int.TryParse(amount, out int newAmount) && newAmount > 0)
    {
        Console.WriteLine($"Added amount {amount} to category {category}");
    }
    else {
        Console.WriteLine("Bad diapasone, try again");
    }
    totals[category] = newAmount;
}
int total = 0;
foreach (var n in totals) {
    Console.WriteLine($"{n.Key}: {n.Value}");
    total += n.Value;
}
Console.WriteLine($"Total amoint = {total}");