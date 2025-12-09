////////////////While Loop////////////////

//Part 1
//Create a program that uses a while loop to print out the numbers 1 to 10 to the console.
Console.WriteLine("\nPart 1: Numbers 1 to 10");
int num1 = 1;
while (num1 <= 10)
{
    Console.WriteLine(num1);
    num1++;
}

//Part 2
//Create a program that uses a while loop to print out the numbers 10 to 1 to the console.
Console.WriteLine("\nPart 2: Numbers 10 to 1");
int num2 = 10;
while (num2 >= 1)
{
    Console.WriteLine(num2);
    num2--;
}

//Part 3
//Create a program that uses a while loop to print out the even numbers from 1 to 10 to the console.
Console.WriteLine("\nPart 3: Even numbers 1 to 10");
int num3 = 1;
while (num3 <= 10)
{
    if (num3 % 2 == 0)
    {
        Console.WriteLine(num3);
    }
    num3++;
}

//Part 4
//Create a program that uses a while loop to print out the odd numbers from 1 to 10 to the console.
Console.WriteLine("\nPart 4: Odd numbers 1 to 10");
int num4 = 1;
while (num4 <= 10)
{
    if (num4 % 2 == 1)
    {
        Console.WriteLine(num4);
    }
    num4++;
}

//Part 5
//Write a C# Sharp program that takes a number as input and print its multiplication table.
Console.WriteLine("\nPart 5: Multiplication Table");
Console.Write("Enter the number: ");
int number5 = Convert.ToInt32(Console.ReadLine());
int multiplier = 0;
while (multiplier <= 10)
{
    Console.WriteLine($"{number5} * {multiplier} = {number5 * multiplier}");
    multiplier++;
}

//Part 6
//Write a C# Sharp program that takes a number as input and print its factorial.
Console.WriteLine("\nPart 6: Factorial");
Console.Write("Enter the number: ");
int number6 = Convert.ToInt32(Console.ReadLine());
int factorial = 1;
int counter6 = 1;
while (counter6 <= number6)
{
    factorial *= counter6;
    counter6++;
}
Console.WriteLine($"The factorial of {number6} is: {factorial}");

//Part 7
//Write a C# Sharp program that takes a number as input and print the series 1+2+3+ ... +n = sum
Console.WriteLine("\nPart 7: Sum of Series");
Console.Write("Enter the number: ");
int number7 = Convert.ToInt32(Console.ReadLine());
int sum = 0;
int counter7 = 1;
string series = "";

while (counter7 <= number7)
{
    sum += counter7;
    series += counter7;
    if (counter7 < number7)
    {
        series += " + ";
    }
    counter7++;
}
Console.WriteLine($"{series} = {sum}");

//Part 8
//Write a program in C# Sharp to display the multiplication table horizontally from 1 to n.
Console.WriteLine("\nPart 8: Horizontal Multiplication Table");
Console.Write("Input upto the table number starting from 1: ");
int number8 = Convert.ToInt32(Console.ReadLine());
Console.WriteLine($"Multiplication table from 1 to {number8}");

int row = 1;
while (row <= 10)
{
    int col = 1;
    while (col <= number8)
    {
        Console.Write($"{col}x{row} = {col * row}");
        if (col < number8)
        {
            Console.Write(", ");
        }
        col++;
    }
    Console.WriteLine();
    row++;
}

//Part 9
//Write a program in C# Sharp to display a pattern like a right angle triangle with a number.
Console.WriteLine("\nPart 9: Right Angle Triangle with Numbers");
Console.Write("Input number of rows: ");
int rows9 = Convert.ToInt32(Console.ReadLine());
int i9 = 1;
while (i9 <= rows9)
{
    int j9 = 1;
    while (j9 <= i9)
    {
        Console.Write(j9);
        j9++;
    }
    Console.WriteLine();
    i9++;
}

//Part 10
//Write a program in C# Sharp to display the pattern like right angle triangle using an asterisk.
Console.WriteLine("\nPart 10: Right Angle Triangle with Asterisks");
Console.Write("Input number of rows: ");
int rows10 = Convert.ToInt32(Console.ReadLine());
int i10 = 1;
while (i10 <= rows10)
{
    int j10 = 1;
    while (j10 <= i10)
    {
        Console.Write("*");
        j10++;
    }
    Console.WriteLine();
    i10++;
}

//Part 11
//Write a program in C# Sharp to make such a pattern like a pyramid with numbers increasing by 1.
Console.WriteLine("\nPart 11: Number Pyramid");
Console.Write("Input number of rows: ");
int rows11 = Convert.ToInt32(Console.ReadLine());
int currentNumber = 1;
int i11 = 1;
while (i11 <= rows11)
{
    // Print spaces
    int spaces = rows11 - i11;
    int spaceCount = 0;
    while (spaceCount < spaces)
    {
        Console.Write(" ");
        spaceCount++;
    }

    // Print numbers
    int j11 = 1;
    while (j11 <= i11)
    {
        Console.Write(currentNumber + " ");
        currentNumber++;
        j11++;
    }
    Console.WriteLine();
    i11++;
}

////////////////Do While Loop////////////////
Console.WriteLine("\n\nDo-While Loop Examples:");

//While Loop Example
Console.WriteLine("\nWhile Loop (won't execute):");
int x = 1;
while (x < 1)
{
    Console.WriteLine(x);
    x++;
}

//Do While Loop Example
Console.WriteLine("\nDo-While Loop (executes once):");
int y = 1;
do
{
    Console.WriteLine(y);
    y++;
} while (y < 1);

//Additional Do-While Example
Console.WriteLine("\nDo-While Loop: Numbers 1 to 5");
int z = 1;
do
{
    Console.WriteLine(z);
    z++;
} while (z <= 5);

//Menu Example using Do-While
Console.WriteLine("\nMenu Example using Do-While:");
int choice;
do
{
    Console.WriteLine("\nMenu:");
    Console.WriteLine("1. Option 1");
    Console.WriteLine("2. Option 2");
    Console.WriteLine("3. Exit");
    Console.Write("Enter your choice: ");
    choice = Convert.ToInt32(Console.ReadLine());

    switch (choice)
    {
        case 1:
            Console.WriteLine("You selected Option 1");
            break;
        case 2:
            Console.WriteLine("You selected Option 2");
            break;
        case 3:
            Console.WriteLine("Exiting...");
            break;
        default:
            Console.WriteLine("Invalid choice. Try again.");
            break;
    }
} while (choice != 3);