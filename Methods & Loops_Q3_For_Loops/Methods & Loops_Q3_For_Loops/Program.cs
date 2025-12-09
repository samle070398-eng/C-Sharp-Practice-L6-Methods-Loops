/////////// For Loop ///////////

// Part 1
Console.WriteLine("\nPart 1: First 10 natural numbers");
for (int i = 1; i <= 10; i++)
{
    Console.Write(i + " ");
}
Console.WriteLine();

// Part 2
Console.WriteLine("\nPart 2: Cube of numbers");
Console.Write("Input number of terms: ");
int terms = Convert.ToInt32(Console.ReadLine());

for (int i = 1; i <= terms; i++)
{
    int cube = i * i * i;
    Console.WriteLine($"Number is: {i} and cube of {i} is: {cube}");
}

// Part 3
Console.WriteLine("\nPart 3: Multiplication Table");
Console.Write("Input the number (Table to be calculated): ");
int number = Convert.ToInt32(Console.ReadLine());

for (int i = 1; i <= 10; i++)
{
    Console.WriteLine($"{number} X {i} = {number * i}");
}

// Part 4
Console.WriteLine("\nPart 4: Pattern Y with asterisk");
int height = 7; // Total height of the pattern
int width = 7;  // Total width of the pattern

for (int row = 0; row < height; row++)
{
    for (int col = 0; col < width; col++)
    {
        if ((row < height / 2 && (col == row || col == width - row - 1)) ||
            (row >= height / 2 && col == width / 2))
        {
            Console.Write("*");
        }
        else
        {
            Console.Write(" ");
        }
    }
    Console.WriteLine();
}

Console.WriteLine("\nAlternative Y pattern:");
int n = 7; // Height
for (int i = 0; i < n; i++)
{
    for (int j = 0; j < n; j++)
    {
        if ((i < 3 && (j == i || j == n - i - 1)) || (i >= 3 && j == 3))
        {
            Console.Write("*");
        }
        else
        {
            Console.Write(" ");
        }
    }
    Console.WriteLine();
}

// Part 5: Character Health Regeneration
Console.WriteLine("\nPart 5: Character Health Regeneration");
int baseHealth = 0;

for (int round = 1; round <= 5; round++)
{
    baseHealth += 10;
    Console.WriteLine($"Round {round}: Health {baseHealth}");
}

/////////// For Each Loop ///////////

// Part 6
Console.WriteLine("\nPart 6: List of names using foreach");
List<string> names = new List<string> { "John", "James", "Luke", "Lila" };

foreach (string name in names)
{
    Console.WriteLine($"Name: {name}");
}

// Part 7
Console.WriteLine("\nPart 7: Squares of numbers using foreach");
List<int> numbers = new List<int> { 2, 3, 4, 5 };

foreach (int num in numbers)
{
    int square = num * num;
    Console.WriteLine($"Square of {num}: {square}");
}

Console.WriteLine("\nAdditional foreach examples:");

int[] scores = { 85, 92, 78, 95, 88 };
Console.WriteLine("Scores:");
foreach (int score in scores)
{
    Console.WriteLine($"Score: {score}");
}

Console.WriteLine("\nStudent Grades:");
Dictionary<string, char> grades = new Dictionary<string, char>
{
    { "John", 'A' },
    { "Sarah", 'B' },
    { "Mike", 'C' },
    { "Emma", 'A' }
};

foreach (KeyValuePair<string, char> student in grades)
{
    Console.WriteLine($"{student.Key}: {student.Value}");
}

Console.WriteLine("\nCharacters in 'Hello':");
string word = "Hello";
foreach (char c in word)
{
    Console.WriteLine(c);
}