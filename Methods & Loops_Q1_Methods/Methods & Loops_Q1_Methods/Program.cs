using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("===== USER-DEFINED FUNCTIONS EXERCISES =====");

        // Part 1: Displaying a Welcome Message
        Console.WriteLine("\n--- Part 1: Displaying a Welcome Message ---");
        DisplayWelcomeMessage();

        // Part 2: Personalized Welcome Message
        Console.WriteLine("\n--- Part 2: Personalized Welcome Message ---");
        Console.Write("Enter your name: ");
        string? name = Console.ReadLine();
        if (!string.IsNullOrEmpty(name))
        {
            PersonalizedWelcomeMessage(name);
        }
        else
        {
            Console.WriteLine("No name entered. Using default greeting.");
            PersonalizedWelcomeMessage("Guest");
        }

        // Part 3: Calculating the Sum of Two Numbers
        Console.WriteLine("\n--- Part 3: Calculating the Sum of Two Numbers ---");
        Console.Write("Enter first number: ");
        string? input1 = Console.ReadLine();
        Console.Write("Enter second number: ");
        string? input2 = Console.ReadLine();

        if (int.TryParse(input1, out int num1) && int.TryParse(input2, out int num2))
        {
            int sum = CalculateSum(num1, num2);
            Console.WriteLine($"The sum of {num1} and {num2} is: {sum}");
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter valid integers.");
        }

        // Part 4: Counting Spaces in a String
        Console.WriteLine("\n--- Part 4: Counting Spaces in a String ---");
        Console.Write("Enter a sentence: ");
        string? sentence = Console.ReadLine();

        if (!string.IsNullOrEmpty(sentence))
        {
            int spaceCount = CountSpaces(sentence);
            Console.WriteLine($"Number of spaces in the string: {spaceCount}");
        }
        else
        {
            Console.WriteLine("No sentence entered. Space count is 0.");
        }

        // Part 5: Calculating the Sum of Elements in an Array
        Console.WriteLine("\n--- Part 5: Calculating the Sum of Elements in an Array ---");
        int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        int arraySum = CalculateArraySum(numbers);
        Console.WriteLine($"Sum of array elements: {arraySum}");

        // Part 6: Swapping Two Integer Numbers
        Console.WriteLine("\n--- Part 6: Swapping Two Integer Numbers ---");
        Console.Write("Enter first number: ");
        string? swapInput1 = Console.ReadLine();
        Console.Write("Enter second number: ");
        string? swapInput2 = Console.ReadLine();

        if (int.TryParse(swapInput1, out int a) && int.TryParse(swapInput2, out int b))
        {
            Console.WriteLine($"Before swap: a = {a}, b = {b}");
            SwapNumbers(ref a, ref b);
            Console.WriteLine($"After swap: a = {a}, b = {b}");
        }
        else
        {
            Console.WriteLine("Invalid input for swapping.");
        }

        // Part 7: Calculating Exponentiation
        Console.WriteLine("\n--- Part 7: Calculating Exponentiation ---");
        Console.Write("Enter base number: ");
        string? baseInput = Console.ReadLine();
        Console.Write("Enter exponent: ");
        string? expInput = Console.ReadLine();

        if (int.TryParse(baseInput, out int baseNum) && int.TryParse(expInput, out int exponent))
        {
            long powerResult = CalculateExponent(baseNum, exponent);
            Console.WriteLine($"{baseNum}^{exponent} = {powerResult}");
        }
        else
        {
            Console.WriteLine("Invalid input for exponent calculation.");
        }

        // Part 8: Displaying the Fibonacci Sequence
        Console.WriteLine("\n--- Part 8: Displaying the Fibonacci Sequence ---");
        Console.Write("Enter number of terms: ");
        string? termsInput = Console.ReadLine();

        if (int.TryParse(termsInput, out int terms) && terms > 0)
        {
            DisplayFibonacciSequence(terms);
        }
        else
        {
            Console.WriteLine("Please enter a positive integer.");
        }

        // Part 9: Checking Prime Numbers
        Console.WriteLine("\n--- Part 9: Checking Prime Numbers ---");
        Console.Write("Enter a number to check if it's prime: ");
        string? primeInput = Console.ReadLine();

        if (int.TryParse(primeInput, out int checkPrime))
        {
            CheckPrimeNumber(checkPrime);
        }
        else
        {
            Console.WriteLine("Invalid number entered.");
        }

        // Part 10: Calculating the Sum of Individual Digits
        Console.WriteLine("\n--- Part 10: Calculating the Sum of Individual Digits ---");
        Console.Write("Enter a number: ");
        string? digitInput = Console.ReadLine();

        if (int.TryParse(digitInput, out int digitNumber))
        {
            int digitSum = CalculateDigitSum(digitNumber);
            Console.WriteLine($"Sum of digits in {digitNumber} is: {digitSum}");
        }
        else
        {
            Console.WriteLine("Invalid number entered.");
        }

        // Part 11: Testing Named Parameters
        Console.WriteLine("\n--- Part 11: Testing Named Parameters ---");
        DisplayInfo(name: "John", age: 30);
        DisplayInfo(age: 25, name: "Alice");

        // Part 12: Testing Out Parameters
        Console.WriteLine("\n--- Part 12: Testing Out Parameters ---");
        Console.Write("Enter a number to find its square root: ");
        string? sqrtInput = Console.ReadLine();

        if (double.TryParse(sqrtInput, out double inputNumber))
        {
            double sqrtResult;
            bool success = GetSquareRoot(inputNumber, out sqrtResult);

            if (success)
            {
                Console.WriteLine($"Square root of {inputNumber} is: {sqrtResult:F4}");
            }
            else
            {
                Console.WriteLine($"Cannot calculate square root of {inputNumber}");
            }
        }
        else
        {
            Console.WriteLine("Invalid number entered.");
        }

        // Part 13: Testing Default or Optional Parameters
        Console.WriteLine("\n--- Part 13: Testing Default or Optional Parameters ---");
        GreetUser("Michael"); 
        GreetUser("Sarah", "Good morning"); 
        GreetUser("David", "Howdy"); 

        Console.WriteLine("\n===== PROGRAM COMPLETE =====");
    }

    // Part 1: Displaying a Welcome Message
    static void DisplayWelcomeMessage()
    {
        Console.WriteLine("==========================================");
        Console.WriteLine("Welcome to the Functions Practice Program!");
        Console.WriteLine("==========================================");
    }

    // Part 2: Personalized Welcome Message
    static void PersonalizedWelcomeMessage(string name)
    {
        Console.WriteLine($"\nHello {name}! Welcome to our program.");
        Console.WriteLine("We're glad to have you here!");
    }

    // Part 3: Calculating the Sum of Two Numbers
    static int CalculateSum(int a, int b)
    {
        return a + b;
    }

    // Part 4: Counting Spaces in a String
    static int CountSpaces(string text)
    {
        // Handle null or empty string
        if (string.IsNullOrEmpty(text))
        {
            return 0;
        }

        int count = 0;
        foreach (char c in text)
        {
            if (c == ' ')
            {
                count++;
            }
        }
        return count;
    }

    // Part 5: Calculating the Sum of Elements in an Array
    static int CalculateArraySum(int[] arr)
    {
        if (arr == null || arr.Length == 0)
        {
            Console.WriteLine("Array is null or empty.");
            return 0;
        }

        int sum = 0;
        foreach (int num in arr)
        {
            sum += num;
        }
        return sum;
    }

    // Part 6: Swapping Two Integer Numbers
    static void SwapNumbers(ref int a, ref int b)
    {
        int temp = a;
        a = b;
        b = temp;
    }

    // Part 7: Calculating Exponentiation
    static long CalculateExponent(int baseNum, int exponent)
    {
        // Handle edge cases
        if (exponent < 0)
        {
            Console.WriteLine("Exponent must be non-negative.");
            return 0;
        }

        long result = 1;
        for (int i = 0; i < exponent; i++)
        {
            result *= baseNum;
        }
        return result;
    }

    // Part 8: Displaying the Fibonacci Sequence
    static void DisplayFibonacciSequence(int terms)
    {
        if (terms <= 0)
        {
            Console.WriteLine("Number of terms must be positive.");
            return;
        }

        Console.Write("Fibonacci sequence: ");
        int first = 0, second = 1;

        if (terms >= 1)
            Console.Write(first + " ");
        if (terms >= 2)
            Console.Write(second + " ");

        for (int i = 3; i <= terms; i++)
        {
            int next = first + second;
            Console.Write(next + " ");
            first = second;
            second = next;
        }
        Console.WriteLine();
    }

    // Part 9: Checking Prime Numbers
    static void CheckPrimeNumber(int number)
    {
        if (number <= 1)
        {
            Console.WriteLine($"{number} is NOT a prime number.");
            return;
        }

        bool isPrime = true;
        for (int i = 2; i <= Math.Sqrt(number); i++)
        {
            if (number % i == 0)
            {
                isPrime = false;
                break;
            }
        }

        if (isPrime)
        {
            Console.WriteLine($"{number} IS a prime number.");
        }
        else
        {
            Console.WriteLine($"{number} is NOT a prime number.");
        }
    }

    // Part 10: Calculating the Sum of Individual Digits
    static int CalculateDigitSum(int number)
    {
        int sum = 0;
        int n = Math.Abs(number); 

        while (n > 0)
        {
            sum += n % 10;  
            n /= 10;  
        }

        return sum;
    }

    // Part 11: Testing Named Parameters
    static void DisplayInfo(string name, int age)
    {
        Console.WriteLine($"Name: {name}, Age: {age}");
    }

    // Part 12: Testing Out Parameters
    static bool GetSquareRoot(double number, out double result)
    {
        if (number < 0)
        {
            result = 0;
            return false;
        }

        result = Math.Sqrt(number);
        return true;
    }

    // Part 13: Testing Default or Optional Parameters
    static void GreetUser(string name, string greetingMessage = "Hello")
    {
        Console.WriteLine($"{greetingMessage}, {name}!");
    }
}