void PrintCatalog(Dictionary<int, string> catalog){
    Console.WriteLine("Available books:");
    foreach (var book in catalog) {
        Console.WriteLine($"{book.Key}: {book.Value}");
    }
}

void PrintBb() {
    Console.WriteLine("Have a good day, sir.");
}

int CalculateTotalBooks(Dictionary<string, int> cart) {
    int total = 0;
    foreach (var book in cart.Values) {
        total += book;
    }
    return total;
}
int CalculateTotalPrice(Dictionary<string, int> cart, Dictionary<string, int> prices) {
    int totalPrice = 0;

    foreach (var item in cart)
    {
        if (prices.TryGetValue(item.Key, out int price))
        {
            totalPrice += price * item.Value;
        }
    }
    return totalPrice;
}
void PrintBuyings(Dictionary<string, int> Buy) {
    if (Buy.Count > 0)
    {
        Console.WriteLine("You bought:");
        foreach (var book in Buy)
        {
            Console.WriteLine($"{book.Key} x{book.Value}");
        }
    }
    else {
        Console.WriteLine("Your bag is empty.");
    }
}

Dictionary<int, string> catalog = new Dictionary<int, string>
{
    [1] = "Brave new world",
    [2] = "Where Eagle Dare",
    [3] = "Lord of the flies",
    [4] = "The Mysterious Affair at Styles",
    [5] = "The Secret History",
    [6] = "And Then There Were None",
    [7] ="Ligeya",
    [8] = "The Picture of Dorian Gray",
    [9] = "The Murder of Roger Ackroyd",
    [10] = "Flowers for Algernon",
    [11] = "Belladonna",
    [12] = "Murder on the Orient Express",
    [13] = "The ABC Murders",
    [14] = "Coraline",
    [15] = "The Name of the Rose",
    [16] = "The Time Machine",
    [17] = "The War of the Worlds",
    [18] = "To Kill a Mockingbird",
    [19] = "Of Mice and Men",
    [20] = "Jane Eyre"
};

Dictionary<string, int> Cost = new Dictionary<string, int>() 
{
    ["Brave new world"] = 250,
    ["Where Eagle Dare"] = 300,
    ["Lord of the flies"] = 250,
    ["The Mysterious Affair at Styles"] = 200,
    ["The Secret History"] = 350,
    ["And Then There Were None"] = 200,
    ["Ligeya"] = 150,
    ["The Picture of Dorian Gray"] = 250,
    ["The Murder of Roger Ackroyd"] = 200,
    ["Flowers for Algernon"] = 250,
    ["Belladonna"] = 350,
    ["Murder on the Orient Express"] = 200,
    ["The ABC Murders"] = 200,
    ["Coraline"] = 200,
    ["The Name of the Rose"] = 600,
    ["The Time Machine"] = 450,
    ["The War of the Worlds"] = 250,
    ["To Kill a Mockingbird"] = 250,
    ["Of Mice and Men"] = 250,
    ["Jane Eyre"] = 600
};


Dictionary<string, int> buyBook = new Dictionary<string, int>();

Console.WriteLine("We have a lot of books, which one you want to?");
Console.WriteLine();

PrintCatalog(catalog);


while (true) {
    
    string? input = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(input)) {
        continue;
    }

    input = input.Trim();

    if (input.Equals("stop", StringComparison.OrdinalIgnoreCase)) {
        break;
    }

    if (int.TryParse(input, out int n) && n > 0 && n < catalog.Count + 1)
    {
        if (catalog.TryGetValue(n, out string? title) && Cost.TryGetValue(title, out int bookCost)) {
            Console.WriteLine($"{title} costs: {bookCost}");

            Console.WriteLine("Do you want it?[1 - yes, anything else - skip]");

            string? choice = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(choice))
            {
                continue;
            }

            choice = choice.Trim();

            if (int.TryParse(choice, out int lastChoice) && (lastChoice == 1))
            {

                if (buyBook.ContainsKey(title))
                {
                    buyBook[title]++;
                }
                else
                {
                    buyBook[title] = 1;
                }

                Console.WriteLine($"Added to your shopping bag: {title}");
                Console.WriteLine("Next");
            }
            else {
                Console.WriteLine("Invalid input, Skipped");
            }
        }
    }
    else {
        Console.WriteLine("No book in order, try again");
    }
}
Console.WriteLine();

PrintBuyings(buyBook);

int total = CalculateTotalBooks(buyBook);
int totalPrice = CalculateTotalPrice(buyBook, Cost);

Console.WriteLine($"Your total number of the books: {total}");
Console.WriteLine($"Your total amount: {totalPrice}");

PrintBb();