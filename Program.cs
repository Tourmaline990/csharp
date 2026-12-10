// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

Console.WriteLine("Hello, World!");

// 1
Console.WriteLine("Please Enter your name");
string userName = Console.ReadLine() ?? "";
if (string.IsNullOrEmpty(userName)) return;
Console.WriteLine($"Hello, {userName}! Welcome.");

// 2
Console.WriteLine("Enter first number");
int.TryParse(Console.ReadLine(), out int firstNumber);
Console.WriteLine("Enter second number");
int.TryParse(Console.ReadLine(), out int secondNumber);
Console.WriteLine($"Sum = {firstNumber + secondNumber}");

// 3
Console.WriteLine($"Sum = {firstNumber + secondNumber}");
Console.WriteLine($"Difference = {firstNumber - secondNumber}");
Console.WriteLine($"Product = {firstNumber * secondNumber}");
Console.WriteLine($"Quotient = {firstNumber / secondNumber}");

// 4
Console.WriteLine("Enter a value in celsius");
double.TryParse(Console.ReadLine(), out double celsius);
Console.WriteLine($"{celsius}°C = {(celsius * 1.8) + 32}°F");

// 5
Console.WriteLine("Enter Third number");
double.TryParse(Console.ReadLine(), out double thirdNumber);
double average = (firstNumber + secondNumber + thirdNumber) / 3;
Console.WriteLine($"Average = {average:F2}");

// 6
Console.WriteLine("Remainder finder using first and second supplied value");
Console.WriteLine($"Remainder = {firstNumber % secondNumber}");

// 7
Console.WriteLine("Enter total number of days");
int.TryParse(Console.ReadLine(), out int totalDaysNumber);
int yearCount = totalDaysNumber / 365;
int daysRemainder = totalDaysNumber % 365;
int weekCount = daysRemainder / 7;
int daysLeft = daysRemainder % 7;

Console.WriteLine($"Years = {yearCount}");
Console.WriteLine($"Weeks = {weekCount}");
Console.WriteLine($"Remaining Days = {daysLeft}");

// 8
if (firstNumber % 2 == 0)
{
    Console.WriteLine($"{firstNumber} is Even");
}
else
{
    Console.WriteLine($"{firstNumber} is Odd");
}

// 9
Console.WriteLine($"Before Swap: firstNumber = {firstNumber}, secondNumber = {secondNumber}");
int third = firstNumber;
firstNumber = secondNumber;
secondNumber = third;
Console.WriteLine($"After Swap: firstNumber = {firstNumber}, secondNumber = {secondNumber}");

// Restore original values for later exercises
third = firstNumber;
firstNumber = secondNumber;
secondNumber = third;

// 10
Console.WriteLine("Enter principal:");
decimal.TryParse(Console.ReadLine(), out decimal principal);
Console.WriteLine("Enter Rate:");
decimal.TryParse(Console.ReadLine(), out decimal rate);
Console.WriteLine("Enter Time:");
decimal.TryParse(Console.ReadLine(), out decimal time);
Console.WriteLine($"Simple Interest = {(principal * rate * time) / 100}");

// 11
int firstHighest = Math.Max(firstNumber, secondNumber);
int finalHighest = Math.Max(firstHighest, (int)thirdNumber);
Console.WriteLine($"Maximum = {finalHighest}");

// 12
Console.WriteLine("Enter a number to check if it is a leap year");
int.TryParse(Console.ReadLine(), out int leapYear);

if ((leapYear % 4 == 0 && leapYear % 100 != 0) || leapYear % 400 == 0)
{
    Console.WriteLine($"{leapYear} is a Leap Year");
}
else
{
    Console.WriteLine($"{leapYear} is not a Leap Year");
}

// 13
Console.WriteLine(userName.ToUpper());

// 14
Console.WriteLine($"Character Count = {userName.Length}");

// 15
List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
for (int i = 0; i < numbers.Count; i++)
{
    Console.WriteLine(numbers[i]);
}

// 16
int val = 10;
while (val >= 1)
{
    Console.WriteLine(val);
    val--;
}

// 17
int target = 1;
while (target <= 10)
{
    Console.WriteLine($"{firstNumber} x {target} = {firstNumber * target}");
    target++;
}

// 18
int total = 0;
for (int i = 1; i <= firstNumber; i++)
{
    total += i;
}
Console.WriteLine($"Sum = {total}");


// Exercise 19: Factorial Calculator
int n19 = 5;
int factorial = 1;

for (int i = 1; i <= n19; i++)
{
    factorial *= i;
}

Console.WriteLine($"Factorial = {factorial}");

// Exercise 20: Even Numbers Only
for (int i = 1; i <= 50; i++)
{
    if (i % 2 == 0)
    {
        Console.WriteLine(i);
    }
}

// Exercise 21: Array Initialization
int[] numbers21 = { 10, 20, 30, 40, 50 };

foreach (int num in numbers21)
{
    Console.WriteLine(num);
}

// Exercise 22: Find Min and Max in an Array
int[] numbers22 = { 12, 45, 3, 67, 21 };
int min = numbers22[0];
int max = numbers22[0];

foreach (int num in numbers22)
{
    if (num < min) min = num;
    if (num > max) max = num;
}

Console.WriteLine($"Minimum = {min}");
Console.WriteLine($"Maximum = {max}");

// Exercise 23: Array Reverser
string[] fruits = { "Apple", "Banana", "Cherry", "Date", "Elderberry" };

for (int i = fruits.Length - 1; i >= 0; i--)
{
    Console.WriteLine(fruits[i]);
}

// Exercise 24: Sum of Array Elements
double[] numbers24 = { 10.5, 20.3, 5.2, 8.0 };
double sum = 0;

foreach (double num in numbers24)
{
    sum += num;
}

Console.WriteLine($"Sum = {sum}");

// Exercise 25: Search an Element
int[] numbers25 = { 4, 8, 15, 16, 23, 42 };
Console.Write("Enter a number to search: ");
int target = int.Parse(Console.ReadLine()!);

for (int i = 0; i < numbers25.Length; i++)
{
    if (numbers25[i] == target)
    {
        Console.WriteLine($"{target} found at index {i}");
        break;
    }
}

// Exercise 26: Dynamic Integer List
List<int> numbers26 = new List<int>();

for (int i = 10; i <= 50; i += 10)
{
    numbers26.Add(i);
}

Console.WriteLine($"Total Items = {numbers26.Count}");

// Exercise 27: Remove Duplicates
List<int> numbers27 = new List<int> { 1, 2, 2, 3, 4, 4, 5 };
List<int> uniqueNumbers = new List<int>();

foreach (int num in numbers27)
{
    if (!uniqueNumbers.Contains(num))
    {
        uniqueNumbers.Add(num);
    }
}

Console.WriteLine("Unique Numbers: " + string.Join(", ", uniqueNumbers));

// Exercise 28: String Reverser
Console.WriteLine(ReverseString("Hello"));

// Exercise 29: Is Prime Function
int number29 = 17;
Console.WriteLine($"{number29} is Prime: {IsPrime(number29)}");

// Exercise 30: Create a Car Class
Car myCar30 = new Car { Make = "Toyota", Model = "Corolla", Year = 2022 };
Console.WriteLine($"Make: {myCar30.Make}");
Console.WriteLine($"Model: {myCar30.Model}");
Console.WriteLine($"Year: {myCar30.Year}");

// Exercise 31: Class Methods
Car myCar31 = new Car { Make = "Toyota", Model = "Corolla" };
myCar31.Drive();

// Exercise 32: Constructors
Book myBook = new Book("1984", "George Orwell");
Console.WriteLine($"Title: {myBook.Title}");
Console.WriteLine($"Author: {myBook.Author}");

// Exercise 33: Bank Account Encapsulation
BankAccount account = new BankAccount();
account.Deposit(500);
account.Withdraw(200);
Console.WriteLine($"Balance = {account.GetBalance()}");

// Exercise 34: Basic Inheritance
Animal myDog = new Dog();
myDog.MakeSound();

// Exercise 35: The Point Struct
Point p = new Point { X = 3, Y = 4 };
Console.WriteLine($"Distance = {p.DistanceFromOrigin()}");

// Exercise 36: Immutable Color Struct
Color red = new Color(255, 0, 0);
Console.WriteLine($"R: {red.R}");
Console.WriteLine($"G: {red.G}");
Console.WriteLine($"B: {red.B}");

// Exercise 37: Product Record
Product p1 = new Product("Book", 15.99m);
Product p2 = new Product("Book", 15.99m);

Console.WriteLine(p1 == p2);

// Exercise 38: Updating Records (with Expression)
Student s1 = new Student("Alice", "B");
Student s2 = s1 with { Grade = "A" };

Console.WriteLine($"Name: {s1.Name}, Grade: {s1.Grade}");
Console.WriteLine($"Name: {s2.Name}, Grade: {s2.Grade}");

// Exercise 39: Dynamic Grocery List (List<T>)
List<string> groceries = new List<string>();
bool running = true;

while (running)
{
    Console.WriteLine("\n1. Add | 2. Remove | 3. View | 4. Exit");
    string choice = Console.ReadLine()!;

    switch (choice)
    {
        case "1":
            Console.Write("Item to add: ");
            groceries.Add(Console.ReadLine()!);
            break;
        case "2":
            Console.Write("Item to remove: ");
            groceries.Remove(Console.ReadLine()!);
            break;
        case "3":
            Console.WriteLine("Grocery List:");
            foreach (string item in groceries)
            {
                Console.WriteLine($"- {item}");
            }
            break;
        case "4":
            running = false;
            break;
    }
}

// Exercise 40: Contact Directory (Dictionary<TKey, TValue>)
Dictionary<string, string> contacts = new Dictionary<string, string>
{
    { "Alice", "555-1234" },
    { "Bob", "555-5678" }
};

string searchName = "Alice";
if (contacts.TryGetValue(searchName, out string? phone))
{
    Console.WriteLine($"{searchName}'s number: {phone}");
}

// Exercise 41: Unique Registration (HashSet<T>)
HashSet<int> registeredIds = new HashSet<int>();
int[] attempts = { 101, 102, 101, 103 };

foreach (int id in attempts)
{
    if (registeredIds.Add(id))
    {
        Console.WriteLine($"{id} registered successfully.");
    }
    else
    {
        Console.WriteLine($"{id} is already registered.");
    }
}

// Exercise 42: Undo Mechanism (Stack<T>)
Stack<string> words = new Stack<string>();
string[] inputs = { "Hello", "World", "undo" };

foreach (string input in inputs)
{
    if (input == "undo")
    {
        string removed = words.Pop();
        Console.WriteLine($"Undo: removed \"{removed}\"");
    }
    else
    {
        words.Push(input);
        Console.WriteLine($"Typed: {input}");
    }
}

Console.WriteLine("Remaining words:");
foreach (string word in words)
{
    Console.WriteLine(word);
}

// Exercise 43: Customer Service Line (Queue<T>)
Queue<string> line = new Queue<string>();
line.Enqueue("Alice");
line.Enqueue("Bob");
line.Enqueue("Charlie");

while (line.Count > 0)
{
    Console.WriteLine($"Serving: {line.Dequeue()}");
}

// Exercise 44: Sorted Inventory (SortedList<TKey, TValue>)
SortedList<string, string> inventory = new SortedList<string, string>();
inventory.Add("B002", "Gadget");
inventory.Add("A001", "Widget");
inventory.Add("C003", "Gizmo");

foreach (var item in inventory)
{
    Console.WriteLine($"{item.Key}: {item.Value}");
}

// Exercise 45: Key-Value Iteration
Dictionary<string, decimal> products = new Dictionary<string, decimal>
{
    { "Laptop", 999.99m },
    { "Mouse", 25.5m },
    { "Keyboard", 45m }
};

foreach (var pair in products)
{
    Console.WriteLine($"Product: {pair.Key} costs ${pair.Value}");
}

// Exercise 46: Collection Clearing and Checking
List<string> items46 = new List<string> { "Pen", "Notebook", "Eraser" };

Console.WriteLine($"Contains Notebook: {items46.Contains("Notebook")}");
items46.Clear();
Console.WriteLine($"Item Count After Clear: {items46.Count}");

// Exercise 47: Filtering Even Numbers
var numbers47 = Enumerable.Range(1, 20);
var evens = numbers47.Where(n => n % 2 == 0);

foreach (int n in evens)
{
    Console.WriteLine(n);
}

// Exercise 48: Top Scorers
int[] scores = { 75, 88, 92, 60, 85 };
var topScores = scores.Where(s => s > 80).OrderByDescending(s => s);

foreach (int score in topScores)
{
    Console.WriteLine(score);
}

// Exercise 49: String Transformation (.Select())
List<string> cities = new List<string> { "london", "paris", "tokyo" };
var upperCities = cities.Select(c => c.ToUpper());

foreach (string city in upperCities)
{
    Console.WriteLine(city);
}

// Exercise 50: Aggregation (Sum, Average, Min, Max)
List<double> prices = new List<double> { 19.99, 5.49, 42.00, 12.75 };

Console.WriteLine($"Sum = {prices.Sum()}");
Console.WriteLine($"Average = {prices.Average()}");
Console.WriteLine($"Min = {prices.Min()}");
Console.WriteLine($"Max = {prices.Max()}");

// Exercise 51: Find the First Match
List<string> names = new List<string> { "Michael", "Sarah", "James", "Laura" };
string? match = names.FirstOrDefault(n => n.StartsWith("J"));

if (match != null)
{
    Console.WriteLine($"First match: {match}");
}
else
{
    Console.WriteLine("No match found.");
}

// Exercise 52: Digital Clock / Current Time
Console.WriteLine(DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss"));

// Exercise 53: Age Calculator
string birthDateText = "1995-06-15";
DateTime birthDate = DateTime.Parse(birthDateText);
TimeSpan age = DateTime.Today - birthDate;

Console.WriteLine($"You are {age.Days} days old.");

// Exercise 54: Adding and Subtracting Time
DateTime futureDate = DateTime.Today.AddDays(45);
Console.WriteLine($"45 days from today is {futureDate:MM/dd/yyyy}, which falls on a {futureDate.DayOfWeek}.");

// Exercise 55: Days in a Month
int year = 2024;
int month = 2;
int days = DateTime.DaysInMonth(year, month);
string monthName = new DateTime(year, month, 1).ToString("MMMM");

Console.WriteLine($"{monthName} {year} has {days} days.");

// Exercise 56: Diary Entry (Write Text)
Console.Write("Write your diary entry: ");
string entry = Console.ReadLine()!;

File.WriteAllText("diary.txt", entry);
Console.WriteLine("Your diary entry has been saved.");

// Exercise 57: Log Append
string timestamp = DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss");
string logMessage = $"Log entry added at {timestamp}";

File.AppendAllText("log.txt", logMessage + Environment.NewLine);
Console.WriteLine(logMessage);

// Exercise 58: Diary Reader (Read Text)
if (File.Exists("diary.txt"))
{
    string content = File.ReadAllText("diary.txt");
    Console.WriteLine($"Diary Entry: {content}");
}
else
{
    Console.WriteLine("No diary entry found yet.");
}



// helper fn's
static string ReverseString(string input)
{
    char[] chars = input.ToCharArray();
    Array.Reverse(chars);
    return new string(chars);
}

static bool IsPrime(int number)
{
    if (number <= 1) return false;

    for (int i = 2; i <= Math.Sqrt(number); i++)
    {if (number % i == 0) return false;
}
return true;
}
class Car
{
public string Make { get; set; } = "";
public string Model { get; set; } = "";
public int Year { get; set; }
public void Drive()
{
Console.WriteLine($"The {Make} {Model} is driving!");
}
}
class Book
{
public string Title { get; }
public string Author { get; }
public Book(string title, string author)
{
Title = title;
Author = author;
}
}
class BankAccount
{
private decimal balance;
public void Deposit(decimal amount)
{
if (amount > 0) balance += amount;
}
public void Withdraw(decimal amount)
{
if (amount > 0 && amount <= balance) balance -= amount;
}
public decimal GetBalance() => balance;
}
class Animal
{
public virtual void MakeSound()
{
Console.WriteLine("Some generic sound");
}
}
class Dog : Animal
{
public override void MakeSound()
{
Console.WriteLine("Bark!");
}
}
struct Point
{
public double X;
public double Y;
public double DistanceFromOrigin()
{
return Math.Sqrt(X * X + Y * Y);
}
}
readonly struct Color
{
public int R { get; }
public int G { get; }
public int B { get; }
public Color(int r, int g, int b)
{
R = r;
G = g;
B = b;
}
}
record Product(string Name, decimal Price);
record Student(string Name, string Grade);



