
class Program
{
    static void Main()
    {
        Console.WriteLine("===== ARRAY.FIND() EXAMPLES =====");

        // ---------------------------------------------------------------------
        // Question: Finding the First Element Greater Than 50
        Console.WriteLine("\n--- Question 1: First Element Greater Than 50 ---");

        int[] numbers1 = { 20, 35, 42, 55, 67, 48, 72, 30 };
        Console.WriteLine("Array: " + string.Join(", ", numbers1));

 
        int result1 = Array.Find(numbers1, IsGreaterThan50);
        Console.WriteLine($"First element greater than 50: {result1}");


        int result1a = Array.Find(numbers1, x => x > 50);
        Console.WriteLine($"Using lambda: {result1a}");


        int[] numbers1b = { 10, 20, 30, 40, 45 };
        Console.WriteLine("\nTesting array with no element > 50: " + string.Join(", ", numbers1b));
        int result1b = Array.Find(numbers1b, x => x > 50);
        if (result1b == 0)
        {
            Console.WriteLine("No element greater than 50 found.");
        }
        else
        {
            Console.WriteLine($"Found: {result1b}");
        }

        // ---------------------------------------------------------------------
        // Question: Find the First Element Greater Than 10
        Console.WriteLine("\n--- Question 2: First Element Greater Than 10 ---");

        int[] numbers2 = { 5, 8, 12, 3, 15, 7, 20 };
        Console.WriteLine("Array: " + string.Join(", ", numbers2));

        int result2 = Array.Find(numbers2, x => x > 10);
        Console.WriteLine($"First element greater than 10: {result2}");

        int index2 = Array.FindIndex(numbers2, x => x > 10);
        if (index2 != -1)
        {
            Console.WriteLine($"Found at index {index2}: {numbers2[index2]}");
        }

        // ---------------------------------------------------------------------
        // Question: Find the First Negative Number
        Console.WriteLine("\n--- Question 3: First Negative Number ---");

        int[] numbers3 = { 10, 5, -3, 8, -7, 12, 15 };
        Console.WriteLine("Array: " + string.Join(", ", numbers3));


        int result3 = Array.Find(numbers3, x => x < 0);
        Console.WriteLine($"First negative number: {result3}");


        int index3 = Array.FindIndex(numbers3, x => x < 0);
        if (index3 != -1)
        {
            Console.WriteLine($"Negative number found at index {index3}: {numbers3[index3]}");
        }


        int[] numbers3b = { 1, 2, 3, 4, 5 };
        Console.WriteLine("\nTesting array with no negatives: " + string.Join(", ", numbers3b));
        int result3b = Array.Find(numbers3b, x => x < 0);
        if (result3b == 0)
        {
            Console.WriteLine("No negative numbers found.");
        }

        // ---------------------------------------------------------------------
        // Additional Examples for Better Understanding
        Console.WriteLine("\n--- Additional Examples ---");

        // Example 1: Finding first even number
        int[] numbers4 = { 1, 3, 5, 7, 8, 9, 11 };
        Console.WriteLine($"\nArray: {string.Join(", ", numbers4)}");
        int firstEven = Array.Find(numbers4, x => x % 2 == 0);
        Console.WriteLine($"First even number: {firstEven}");

        // Example 2: Finding first number divisible by 3
        int[] numbers5 = { 7, 14, 9, 21, 25, 30 };
        Console.WriteLine($"\nArray: {string.Join(", ", numbers5)}");
        int divBy3 = Array.Find(numbers5, x => x % 3 == 0);
        Console.WriteLine($"First number divisible by 3: {divBy3}");

        // Example 3: Finding first string starting with 'A'
        string[] names = { "Bob", "Alice", "Charlie", "Anna", "David" };
        Console.WriteLine($"\nString array: {string.Join(", ", names)}");
        string? startsWithA = Array.Find(names, x =>
        {
            if (string.IsNullOrEmpty(x)) return false;
            return x.StartsWith("A", StringComparison.OrdinalIgnoreCase);
        });

        if (!string.IsNullOrEmpty(startsWithA))
        {
            Console.WriteLine($"First name starting with 'A': {startsWithA}");
        }
        else
        {
            Console.WriteLine("No name starting with 'A' found.");
        }

        // Example 4: Finding with custom object
        Person[] people = {
            new Person("John", 25),
            new Person("Jane", 30),
            new Person("Bob", 35),
            new Person("Alice", 28)
        };

        Console.WriteLine("\nFinding first person older than 28:");
        Person? olderThan28 = Array.Find(people, p => p != null && p.Age > 28);

        if (olderThan28 != null)
        {
            Console.WriteLine($"Found: {olderThan28.Name}, Age: {olderThan28.Age}");
        }
        else
        {
            Console.WriteLine("No person older than 28 found.");
        }

        // Example 5: Using FindLast to get last matching element
        int[] numbers6 = { 10, 25, 35, 40, 55, 60 };
        Console.WriteLine($"\nArray: {string.Join(", ", numbers6)}");
        int lastGreaterThan30 = Array.FindLast(numbers6, x => x > 30);
        Console.WriteLine($"Last element greater than 30: {lastGreaterThan30}");

        // Example 6: Finding all matching elements
        int[] numbers7 = { 15, 25, 10, 20, 30, 5 };
        Console.WriteLine($"\nArray: {string.Join(", ", numbers7)}");
        int[] allGreaterThan15 = Array.FindAll(numbers7, x => x > 15);
        Console.WriteLine($"All elements greater than 15: {string.Join(", ", allGreaterThan15)}");

        // Example 7: Safe array handling
        Console.WriteLine("\n--- Safe Array Handling Example ---");
        int[]? nullableArray = GetArray();

        if (nullableArray != null && nullableArray.Length > 0)
        {
            int firstElement = Array.Find(nullableArray, x => x > 0);
            Console.WriteLine($"First positive element: {firstElement}");
        }
        else
        {
            Console.WriteLine("Array is null or empty.");
        }

        Console.WriteLine("\n===== PROGRAM COMPLETE =====");
    }


    static int[]? GetArray()
    {
        Random random = new Random();
        return random.Next(2) == 0 ? new int[] { 1, 2, 3 } : null;
    }

    static bool IsGreaterThan50(int number)
    {
        return number > 50;
    }
}

class Person
{
    public string Name { get; set; }
    public int Age { get; set; }

    public Person(string name, int age)
    {
        Name = name ?? "Unknown";
        Age = age;
    }
}