using System;
using Workshop4;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Workshop 4 Assignment ===");
        Console.WriteLine();
        
        // Task 1
        Console.WriteLine("--- Task 1: Student Class ---");
        Task1();
        Console.WriteLine();
        
        // Task 2
        Console.WriteLine("--- Task 2: Calculator Class ---");
        Task2();
        Console.WriteLine();
        
        // Task 3
        Console.WriteLine("--- Task 3: Parameter Demo ---");
        Task3();
        Console.WriteLine();
        
        // Task 4
        Console.WriteLine("--- Task 4: Player Class ---");
        Task4();
        Console.WriteLine();
        
        // Task 5
        Console.WriteLine("--- Task 5: Enum and Record ---");
        Task5();
        Console.WriteLine();
        
        // Task 6
        Console.WriteLine("--- Task 6: Debugging Exercise ---");
        Task6();
    }
    
    static void Task1()
    {
        // Create two Student objects
        Student student1 = new Student();
        Student student2 = new Student();
        
        // Assign values to instance fields
        student1.Name = "Alice Johnson";
        student1.Age = 20;
        student1.StudentId = "S001";
        
        student2.Name = "Bob Smith";
        student2.Age = 22;
        student2.StudentId = "S002";
        
        // Display field values
        Console.WriteLine($"Student 1: Name={student1.Name}, Age={student1.Age}, ID={student1.StudentId}");
        Console.WriteLine($"Student 2: Name={student2.Name}, Age={student2.Age}, ID={student2.StudentId}");
        Console.WriteLine($"University (Static field): {Student.University}");
    }
    
    static void Task2()
    {
        // Create Calculator object
        Calculator calc = new Calculator();
        
        // Call methods
        calc.PrintWelcome();
        
        int sum = calc.Add(15, 25);
        Console.WriteLine($"Addition of 15 and 25: {sum}");
        
        int product1 = calc.Multiply(5, 4);
        Console.WriteLine($"Multiplication of 5 and 4: {product1}");
        
        int product2 = calc.Multiply(7); // Using default parameter
        Console.WriteLine($"Multiplication of 7 (with default parameter 1): {product2}");
    }
    
    static void Task3()
    {
        ParameterDemo demo = new ParameterDemo();
        
        // Test ref parameter
        int number = 5;
        Console.WriteLine($"Number before Increase: {number}");
        demo.Increase(ref number);
        Console.WriteLine($"Number after Increase: {number}");
        
        // Test out parameter
        string fullname;
        demo.GetFullName(out fullname);
        Console.WriteLine($"Full name: {fullname}");
        
        // Test params parameter
        int sum = demo.SumAll(1, 2, 3, 4, 5);
        Console.WriteLine($"Sum of 1, 2, 3, 4, 5: {sum}");
    }
    
    static void Task4()
    {
        // Create object using default constructor
        Player player1 = new Player();
        
        // Create object using parameterized constructor
        Player player2 = new Player("Hero", 5, 100);
        
        // Print values
        Console.WriteLine($"Player 1: Name={player1.PlayerName}, Level={player1.Level}, Health={player1.Health}");
        Console.WriteLine($"Player 2: Name={player2.PlayerName}, Level={player2.Level}, Health={player2.Health}");
    }
    
    static void Task5()
    {
        // Day type check
        Console.Write("Enter a day (e.g., Sunday): ");
        string day = Console.ReadLine();
        
        if (day.ToLower() == "friday" || day.ToLower() == "saturday")
        {
            Console.WriteLine("It is: Weekend");
        }
        else
        {
            Console.WriteLine("It is: Weekday");
        }
        
        // Book record demonstration
        Book book1 = new Book("The Great Gatsby", "F. Scott Fitzgerald", 12.99);
        Console.WriteLine($"Original book: {book1}");
        
        // Using with expression to create modified copy
        Book book2 = book1 with { Title = "To Kill a Mockingbird", Price = 14.99 };
        
        // Print first object
        Console.WriteLine($"First book object: {book1}");
        
        // Deconstruct second object
        var (title, author, price) = book2;
        Console.WriteLine($"Deconstructed - Title: {title}, Author: {author}, Price: {price}");
    }
    
    static void Task6()
    {
        Console.WriteLine("This task demonstrates a debugging scenario.");
        Console.WriteLine("The issue is with integer division vs. floating-point division.");
        
        Console.Write("Enter marks: ");
        string marksInput = Console.ReadLine();
        
        Console.Write("Enter total: ");
        string totalInput = Console.ReadLine();
        
        // Using TryParse for safe input handling
        if (int.TryParse(marksInput, out int marks) && int.TryParse(totalInput, out int total))
        {
            // *** BREAKPOINT 1: Set breakpoint here (before calculation) ***
            Console.WriteLine("About to calculate percentage...");
            
            // INCORRECT: Integer division
            double incorrectPercentage = marks / total * 100;
            
            // CORRECT: Cast to double for floating-point division
            double correctPercentage = (double)marks / total * 100;
            
            // *** BREAKPOINT 2: Set breakpoint here (after calculation) ***
            Console.WriteLine("Calculation completed.");
            
            Console.WriteLine($"Incorrect percentage (integer division): {incorrectPercentage}%");
            Console.WriteLine($"Correct percentage (floating-point division): {correctPercentage}%");
            
            Console.WriteLine();
            Console.WriteLine("Analysis:");
            Console.WriteLine("- The incorrect version uses integer division (marks / total)");
            Console.WriteLine("- This truncates the decimal part, leading to wrong results");
            Console.WriteLine("- The correct version casts to double: (double)marks / total");
            Console.WriteLine("- This preserves the decimal precision for accurate percentage calculation");
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter valid integers.");
        }
    }
}