// ========= C# COLLECTION EXERCISE ============


// Supporting classes for Exercises 4, 12, 26, 27, 28, and 30
class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Qty { get; set; }
}

class TicketQueue
{
    private readonly Queue<string> _queue = new();
    private readonly int _capacity;

    public TicketQueue(int capacity) => _capacity = capacity;
    public int Count => _queue.Count;

    public bool EnqueueTicket(string ticket)
    {
        if (_queue.Count >= _capacity) return false;
        _queue.Enqueue(ticket);
        return true;
    }
}

class ConfigurationManager
{
    private readonly List<string> _settings = new() { "MaxUsers=100", "Theme=Dark" };
    public ReadOnlyCollection<string> Settings => _settings.AsReadOnly();

    public void AddSetting(string setting) => _settings.Add(setting);
}

class Employee
{
    public string Name { get; set; } = "";
    public decimal Salary { get; set; }
    public string Email { get; set; } = "";
}

class StoreProduct
{
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public string Category { get; set; } = "";
}

class Student
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public int Grade { get; set; }
}

// Exercise 1: Finding the Top 3 Scores

// static void Exercise1()
// {
    var scores = new List<int> { 88, 95, 70, 100, 65, 90, 78 };
    Console.WriteLine("Finding the top 3 scores:");
    var top3 = scores.OrderByDescending(s => s).Take(3);
    Console.WriteLine($"Top 3 Scores: {string.Join(", ", top3)}");
    Console.WriteLine("Top score search completed successfully.");
// }

// Exercise 2: Removing Duplicate Names
static void Exercise2()
{
    var names = new List<string> { "Alice", "Bob", "Alice", "Charlie", "Bob", "Dave" };
    Console.WriteLine("Removing duplicate names in place:");
    var seen = new HashSet<string>();
    for (int i = 0; i < names.Count; i++)
    {
        if (!seen.Add(names[i]))
        {
            names.RemoveAt(i);
            i--;
        }
    }
    Console.WriteLine($"Result: {string.Join(", ", names)}");
    Console.WriteLine("Duplicate removal completed successfully.");
}

// Exercise 3: Shuffling a Playlist
static void Exercise3()
{
    var playlist = new List<string> { "Song A", "Song B", "Song C", "Song D", "Song E" };
    Console.WriteLine($"Original Playlist: {string.Join(", ", playlist)}");

    var rng = new Random();
    for (int i = playlist.Count - 1; i > 0; i--)
    {
        int j = rng.Next(i + 1);
        (playlist[i], playlist[j]) = (playlist[j], playlist[i]);
    }

    Console.WriteLine($"Shuffled Playlist: {string.Join(", ", playlist)}");
    Console.WriteLine("Playlist shuffling completed successfully.");
}

// Exercise 4: Managing a Product Inventory
static void Exercise4()
{
    Console.WriteLine("Managing a product inventory:");
    var inventory = new List<Product>
    {
        new Product { Id = 1, Name = "Keyboard", Qty = 10 },
        new Product { Id = 2, Name = "Mouse", Qty = 5 },
        new Product { Id = 3, Name = "Monitor", Qty = 2 }
    };

    string FormatInventory() => string.Join(", ", inventory.Select(p => $"{p.Name} (Id={p.Id}, Qty={p.Qty})"));

    Console.WriteLine($"Initial Inventory: {FormatInventory()}");

    var mouse = inventory.Find(p => p.Id == 2);
    if (mouse != null) mouse.Qty = 0;
    Console.WriteLine($"After updating Mouse quantity to 0: {FormatInventory()}");

    inventory.RemoveAll(p => p.Qty == 0);
    Console.WriteLine($"After removing out-of-stock items: {FormatInventory()}");
    Console.WriteLine("Inventory management completed successfully.");
}

// Exercise 5: Merging Two Lists
static void Exercise5()
{
    var listA = new List<int> { 1, 3, 5, 7 };
    var listB = new List<int> { 2, 4, 6, 8 };
    Console.WriteLine("Merging two lists by alternating elements:");

    var merged = new List<int>();
    for (int i = 0; i < listA.Count; i++)
    {
        merged.Add(listA[i]);
        merged.Add(listB[i]);
    }

    Console.WriteLine($"Merged List: {string.Join(", ", merged)}");
    Console.WriteLine("Merging completed successfully.");
}

// Exercise 6: Counting Word Frequency
static void Exercise6()
{
    string text = "the quick brown fox jumps over the lazy dog the fox runs";
    Console.WriteLine("Counting word frequency in the text:");

    var counts = new Dictionary<string, int>();
    foreach (string word in text.Split(' '))
    {
        counts[word] = counts.TryGetValue(word, out int c) ? c + 1 : 1;
    }

    foreach (var kvp in counts)
    {
        Console.WriteLine($"{kvp.Key} = {kvp.Value}");
    }
    Console.WriteLine("Word frequency count completed successfully.");
}

// Exercise 7: Tracking User Sessions
static void Exercise7()
{
    Console.WriteLine("Managing active user sessions:");
    var sessions = new Dictionary<Guid, string>();
    Guid sessionId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    sessions[sessionId] = "jdoe";
    Console.WriteLine($"Session Count After Login: {sessions.Count}");

    if (sessions.TryGetValue(sessionId, out string? user))
    {
        Console.WriteLine($"Found User: {user}");
    }

    sessions.Remove(sessionId);
    Console.WriteLine($"Session Count After Logout: {sessions.Count}");
    Console.WriteLine("Session management completed successfully.");
}

// Exercise 8: Grouping Cities by Country
static void Exercise8()
{
    Console.WriteLine("Grouping cities by country:");
    var citiesByCountry = new Dictionary<string, List<string>>();
    var entries = new (string Country, string City)[]
    {
        ("USA", "New York"),
        ("USA", "Los Angeles"),
        ("USA", "Chicago"),
        ("Japan", "Tokyo")
    };

    foreach (var (country, city) in entries)
    {
        if (!citiesByCountry.ContainsKey(country))
        {
            citiesByCountry[country] = new List<string>();
        }
        citiesByCountry[country].Add(city);
    }

    foreach (var kvp in citiesByCountry)
    {
        Console.WriteLine($"{kvp.Key}: {string.Join(", ", kvp.Value)}");
    }
    Console.WriteLine("City grouping completed successfully.");
}

// Exercise 9: Flipping a Dictionary
static void Exercise9()
{
    var empToDept = new Dictionary<string, string>
    {
        { "E1", "Engineering" },
        { "E2", "Sales" },
        { "E3", "Engineering" },
        { "E4", "Marketing" },
        { "E5", "Sales" }
    };

    Console.WriteLine("Flipping employee-to-department mapping into department-to-employees:");
    var deptToEmps = new Dictionary<string, List<string>>();

    foreach (var kvp in empToDept)
    {
        if (!deptToEmps.ContainsKey(kvp.Value))
        {
            deptToEmps[kvp.Value] = new List<string>();
        }
        deptToEmps[kvp.Value].Add(kvp.Key);
    }

    foreach (var kvp in deptToEmps)
    {
        Console.WriteLine($"{kvp.Key}: {string.Join(", ", kvp.Value)}");
    }
    Console.WriteLine("Dictionary inversion completed successfully.");
}

// Exercise 10: Calculating a Shopping Cart Total
static void Exercise10()
{
    var prices = new Dictionary<string, decimal>
    {
        { "Apple", 0.50m },
        { "Bread", 2.50m },
        { "Milk", 1.75m }
    };
    var scanned = new[] { "Apple", "Bread", "Apple", "Milk", "Bread" };

    Console.WriteLine("Calculating total price for scanned items:");
    decimal total = 0m;

    foreach (string item in scanned)
    {
        decimal price = prices[item];
        total += price;
        Console.WriteLine($"Scanned {item}: ${price:F2}");
    }

    Console.WriteLine($"Total = ${total:F2}");
    Console.WriteLine("Checkout calculation completed successfully.");
}

// Exercise 11: Simulating a Printer Queue
static void Exercise11()
{
    var printQueue = new Queue<string>();
    Console.WriteLine("Adding documents to the print queue:");
    printQueue.Enqueue("Report.docx");
    printQueue.Enqueue("Invoice.pdf");
    printQueue.Enqueue("Photo.png");
    Console.WriteLine($"Queue Size: {printQueue.Count}");

    Console.WriteLine("Processing the print queue:");
    while (printQueue.Count > 0)
    {
        Console.WriteLine($"Printing: {printQueue.Dequeue()}");
    }
    Console.WriteLine("Print spooling completed successfully.");
}

// Exercise 12: Limiting a Support Ticket Queue
static void Exercise12()
{
    Console.WriteLine("Adding support tickets to a capacity-limited queue:");
    var ticketQueue = new TicketQueue(3);
    string[] tickets = { "Ticket1", "Ticket2", "Ticket3", "Ticket4" };

    foreach (string ticket in tickets)
    {
        bool accepted = ticketQueue.EnqueueTicket(ticket);
        Console.WriteLine(accepted ? $"{ticket}: Accepted" : $"{ticket}: Rejected (queue is full)");
    }

    Console.WriteLine($"Final Queue Size: {ticketQueue.Count}");
    Console.WriteLine("Ticket queueing completed successfully.");
}

// Exercise 13: Breadth-First Search with a Queue
static void Exercise13()
{
    var tree = new Dictionary<int, List<int>>
    {
        { 1, new List<int> { 2, 3 } },
        { 2, new List<int> { 4, 5 } },
        { 3, new List<int> { 6 } },
        { 4, new List<int>() },
        { 5, new List<int>() },
        { 6, new List<int>() }
    };

    Console.WriteLine("Performing a BFS traversal starting at node 1:");
    var visited = new List<int>();
    var queue = new Queue<int>();
    queue.Enqueue(1);

    while (queue.Count > 0)
    {
        int node = queue.Dequeue();
        visited.Add(node);
        foreach (int child in tree[node])
        {
            queue.Enqueue(child);
        }
    }

    Console.WriteLine($"Visit Order: {string.Join(", ", visited)}");
    Console.WriteLine("BFS traversal completed successfully.");
}

// Exercise 14: Checking Balanced Parentheses
static void Exercise14()
{
    string input = "([]{})";
    Console.WriteLine($"Checking if \"{input}\" is balanced:");

    bool IsBalanced(string s)
    {
        var stack = new Stack<char>();
        foreach (char ch in s)
        {
            if (ch is '(' or '[' or '{')
            {
                stack.Push(ch);
            }
            else if (ch is ')' or ']' or '}')
            {
                if (stack.Count == 0) return false;
                char open = stack.Pop();
                if ((ch == ')' && open != '(') ||
                    (ch == ']' && open != '[') ||
                    (ch == '}' && open != '{'))
                {
                    return false;
                }
            }
        }
        return stack.Count == 0;
    }

    Console.WriteLine(IsBalanced(input) ? "Result: The string is balanced." : "Result: The string is not balanced.");
    Console.WriteLine("Balance check completed successfully.");
}

// Exercise 15: Building an Undo Stack
static void Exercise15()
{
    var undoStack = new Stack<string>();
    Console.WriteLine("Typing words into the editor:");
    undoStack.Push("Hello");
    undoStack.Push("World");
    undoStack.Push("Foo");

    Console.WriteLine($"Buffer: {string.Join(" ", undoStack.Reverse())}");
    Console.WriteLine("Performing Undo:");
    string removed = undoStack.Pop();
    Console.WriteLine($"Removed: {removed}");
    Console.WriteLine($"Buffer: {string.Join(" ", undoStack.Reverse())}");
    Console.WriteLine("Undo operation completed successfully.");
}

// Exercise 16: Converting Decimal to Binary with a Stack
static void Exercise16()
{
    int number = 26;
    Console.WriteLine($"Converting {number} to binary using a stack:");

    var remainders = new Stack<int>();
    int n = number;
    if (n == 0) remainders.Push(0);
    while (n > 0)
    {
        remainders.Push(n % 2);
        n /= 2;
    }

    string binary = string.Concat(remainders);
    Console.WriteLine($"Binary Value = {binary}");
    Console.WriteLine("Decimal to binary conversion completed successfully.");
}

// Exercise 17: Logging Unique IP Addresses
static void Exercise17()
{
    string[] visits = { "192.168.1.1", "192.168.1.2", "192.168.1.1", "10.0.0.5", "192.168.1.2", "10.0.0.5" };
    Console.WriteLine("Logging visitor IP addresses:");

    var uniqueIps = new HashSet<string>(visits);
    Console.WriteLine($"Total Visits: {visits.Length}");
    Console.WriteLine($"Unique Visitors: {uniqueIps.Count}");
    Console.WriteLine($"Unique IPs: {string.Join(", ", uniqueIps)}");
    Console.WriteLine("IP logging completed successfully.");
}

// Exercise 18: Finding Mutual Friends
static void Exercise18()
{
    var friendsA = new HashSet<string> { "Alice", "Bob", "Charlie", "Dave" };
    var friendsB = new HashSet<string> { "Bob", "Dave", "Eve", "Frank" };

    Console.WriteLine("Finding mutual friends between two users:");
    friendsA.IntersectWith(friendsB);
    Console.WriteLine($"Mutual Friends: {string.Join(", ", friendsA)}");
    Console.WriteLine("Mutual friend search completed successfully.");
}

// Exercise 19: Keeping Tags Unique
static void Exercise19()
{
    string[] incomingTags = { "CSharp", "dotnet", "csharp", "DotNet", "Programming" };
    Console.WriteLine("Adding tags to the tag cloud:");

    var tags = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    foreach (string tag in incomingTags)
    {
        if (tags.Add(tag))
            Console.WriteLine($"Added: {tag}");
        else
            Console.WriteLine($"Skipped duplicate: {tag}");
    }

    Console.WriteLine($"Final Tag Count: {tags.Count}");
    Console.WriteLine($"Tags: {string.Join(", ", tags)}");
    Console.WriteLine("Tag cloud generation completed successfully.");
}
// Exercise 20: Finding a Missing Number
static void Exercise20()
{
    int n = 6;
    int[] numbers = { 1, 2, 4, 5, 6 };
    Console.WriteLine($"Finding the missing number between 1 and {n}:");

    var present = new HashSet<int>(numbers);
    int missing = Enumerable.Range(1, n).First(x => !present.Contains(x));

    Console.WriteLine($"Missing Number = {missing}");
    Console.WriteLine("Missing element detection completed successfully.");
}

// Exercise 21: Finding Exclusive Interests
static void Exercise21()
{
    var interestsA = new HashSet<string> { "Reading", "Gaming", "Hiking", "Cooking" };
    var interestsB = new HashSet<string> { "Gaming", "Painting", "Hiking", "Music" };

    Console.WriteLine("Finding interests exclusive to each student:");
    interestsA.SymmetricExceptWith(interestsB);
    var sorted = interestsA.OrderBy(x => x);

    Console.WriteLine($"Exclusive Interests: {string.Join(", ", sorted)}");
    Console.WriteLine("Exclusive interest search completed successfully.");
}

// Exercise 22: Building a Sorted Leaderboard
static void Exercise22()
{
    int[] incomingScores = { 85, 92, 77, 100, 68 };
    Console.WriteLine("Adding scores to the leaderboard:");

    var descendingComparer = Comparer<int>.Create((a, b) => b.CompareTo(a));
    var leaderboard = new SortedSet<int>(descendingComparer);

    foreach (int score in incomingScores)
    {
        leaderboard.Add(score);
    }

    Console.WriteLine($"Leaderboard: {string.Join(", ", leaderboard)}");
    Console.WriteLine("Leaderboard tracking completed successfully.");
}

// Exercise 23: Processing Tasks by Priority
static void Exercise23()
{
    Console.WriteLine("Adding tasks in arrival order (not priority order):");
    var taskQueue = new PriorityQueue<string, int>();
    taskQueue.Enqueue("Update docs", 3);
    taskQueue.Enqueue("Server outage", 0);
    taskQueue.Enqueue("Review PR", 2);
    taskQueue.Enqueue("Refactor code", 1);

    Console.WriteLine("Processing tasks by priority (0 = Critical, 3 = Low):");
    while (taskQueue.Count > 0)
    {
        Console.WriteLine($"Processing: {taskQueue.Dequeue()}");
    }
    Console.WriteLine("Priority task processing completed successfully.");
}

// Exercise 24: Keeping Contacts Alphabetized
static void Exercise24()
{
    Console.WriteLine("Adding contacts to the directory:");
    var contacts = new SortedList<string, string>
    {
        { "Charlie", "555-0003" },
        { "Alice", "555-0001" },
        { "Bob", "555-0002" }
    };

    foreach (var contact in contacts)
    {
        Console.WriteLine($"{contact.Key}: {contact.Value}");
    }
    Console.WriteLine("Contact directory completed successfully.");
}

// Exercise 25: Logging Safely from Multiple Threads
static void Exercise25()
{
    int threadCount = 3;
    int messagesPerThread = 5;
    Console.WriteLine($"Writing logs from {threadCount} threads concurrently:");

    var logQueue = new ConcurrentQueue<string>();
    var tasks = new Task[threadCount];

    for (int t = 0; t < threadCount; t++)
    {
        int threadId = t;
        tasks[t] = Task.Run(() =>
        {
            for (int m = 0; m < messagesPerThread; m++)
            {
                logQueue.Enqueue($"Thread {threadId} - Message {m}");
            }
        });
    }

    Task.WaitAll(tasks);

    Console.WriteLine($"Expected Log Count: {threadCount * messagesPerThread}");
    Console.WriteLine($"Actual Log Count: {logQueue.Count}");
    Console.WriteLine("Thread-safe logging completed successfully.");
}

// Exercise 26: Exposing a Read-Only List
static void Exercise26()
{
    var config = new ConfigurationManager();
    Console.WriteLine("Reading configuration through the read-only wrapper:");
    Console.WriteLine($"Settings: {string.Join(", ", config.Settings)}");

    config.AddSetting("Timeout=30");
    Console.WriteLine("After the admin class adds a new setting internally:");
    Console.WriteLine($"Settings: {string.Join(", ", config.Settings)}");
    Console.WriteLine("Read-only catalog demonstration completed successfully.");
}

// Exercise 27: Filtering and Selecting with LINQ
static void Exercise27()
{
    var employees = new List<Employee>
    {
        new Employee { Name = "Alice", Salary = 85000, Email = "alice@company.com" },
        new Employee { Name = "Bob", Salary = 42000, Email = "bob@company.com" },
        new Employee { Name = "Charlie", Salary = 55000, Email = "charlie@company.com" },
        new Employee { Name = "Dave", Salary = 38000, Email = "dave@company.com" }
    };

    Console.WriteLine("Filtering employees earning under $50,000 and selecting their emails:");
    var emails = employees
        .Where(e => e.Salary < 50000)
        .Select(e => e.Email);

    Console.WriteLine($"Emails: {string.Join(", ", emails)}");
    Console.WriteLine("Filtering and transformation completed successfully.");
}

// Exercise 28: Grouping and Averaging with LINQ
static void Exercise28()
{
    var products = new List<StoreProduct>
    {
        new StoreProduct { Name = "Laptop", Price = 999m, Category = "Electronics" },
        new StoreProduct { Name = "Mouse", Price = 25m, Category = "Electronics" },
        new StoreProduct { Name = "Desk", Price = 150m, Category = "Furniture" },
        new StoreProduct { Name = "Chair", Price = 90m, Category = "Furniture" },
        new StoreProduct { Name = "Monitor", Price = 200m, Category = "Electronics" }
    };

    Console.WriteLine("Grouping products by category and averaging price:");
    var averages = products
        .GroupBy(p => p.Category)
        .Select(g => new { Category = g.Key, AvgPrice = g.Average(p => p.Price) });

    foreach (var item in averages)
    {
        Console.WriteLine($"{item.Category}: ${item.AvgPrice:F2}");
    }
    Console.WriteLine("Grouping completed successfully.");
}

// Exercise 29: Paginating a List with LINQ
static void Exercise29()
{
    var items = Enumerable.Range(1, 50).ToList();
    int pageSize = 10;
    int pageNumber = 2;

    Console.WriteLine($"Simulating page {pageNumber} with a page size of {pageSize}:");
    var pageItems = items
        .Skip((pageNumber - 1) * pageSize)
        .Take(pageSize);

    Console.WriteLine($"Items on Page {pageNumber}: {string.Join(", ", pageItems)}");
    Console.WriteLine("Pagination completed successfully.");
}

// Exercise 30: Sorting by Multiple Fields
static void Exercise30()
{
    var students = new List<Student>
    {
        new Student { FirstName = "Alice", LastName = "Smith", Grade = 90 },
        new Student { FirstName = "Bob", LastName = "Jones", Grade = 95 },
        new Student { FirstName = "Charlie", LastName = "Adams", Grade = 90 },
        new Student { FirstName = "Dave", LastName = "Brown", Grade = 95 },
        new Student { FirstName = "Eve", LastName = "Clark", Grade = 85 }
    };

    Console.WriteLine("Sorting students by Grade (descending), then Last Name (ascending):");
    var sorted = students
        .OrderByDescending(s => s.Grade)
        .ThenBy(s => s.LastName);

    foreach (var s in sorted)
    {
        Console.WriteLine($"{s.FirstName} {s.LastName} (Grade: {s.Grade})");
    }
    Console.WriteLine("Complex sorting completed successfully.");
}


