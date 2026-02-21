using System;
/*
 * ASSIGNMENT 5 - Part 01:
 * 
 * Q1: How class and struct behave differently
 * -------------------------------------------
 * - Classes are REFERENCE TYPES (stored on heap)
 * - Structs are VALUE TYPES (stored on stack)
 * 
 * Example:
 * class PersonClass { public string Name; }
 * struct PersonStruct { public string Name; }
 * 
 * PersonClass p1 = new PersonClass { Name = "Ali" };
 * PersonClass p2 = p1;  // p2 references the SAME object
 * p2.Name = "Ahmed";    // Changes p1.Name too (both point to same memory)
 * 
 * PersonStruct s1 = new PersonStruct { Name = "Ali" };
 * PersonStruct s2 = s1; // s2 is a COPY of s1
 * s2.Name = "Ahmed";    // Does NOT change s1.Name (separate copy)
 * 
 * 
 * Q2: Public vs Private access modifiers
 * ---------------------------------------
 * - PUBLIC: Can be accessed from anywhere (inside or outside the class)
 * - PRIVATE: Can only be accessed from within the same class
 * 
 * Example:
 * class BankAccount {
 *     public string AccountNumber;  // Anyone can read/write
 *     private double balance;       // Only methods inside BankAccount can access
 *     
 *     public void Deposit(double amount) {
 *         balance += amount;  // OK - we're inside the class
 *     }
 * }
 * 
 * BankAccount acc = new BankAccount();
 * acc.AccountNumber = "123";  // OK - public
 * acc.balance = 1000;         // ERROR - private (won't compile)
 * 
 * 
 * Q3: Steps to create and use a class library in Visual Studio
 * -------------------------------------------------------------
 * 1. File > New > Project > Choose "Class Library" template
 * 2. Name your library (e.g., "MyLibrary") and choose .NET version
 * 3. Create your classes and make them public
 * 4. Build the project (creates a .dll file in bin folder)
 * 5. In another project, right-click Dependencies > Add Project Reference
 * 6. Select your class library project
 * 7. Add "using MyLibrary;" at the top of your file
 * 8. Now you can use the classes from your library
 * 
 * 
 * Q4: What is a class library? Why use them?
 * ------------------------------------------
 * A class library is a collection of reusable code (classes, methods, etc.) 
 * compiled into a DLL (Dynamic Link Library) that can be shared across multiple projects.
 * 
 * Why use them?
 * - CODE REUSABILITY: Write once, use in multiple projects
 * - ORGANIZATION: Separate concerns (e.g., data access, business logic)
 * - MAINTAINABILITY: Update library once, all projects benefit
 * - TEAM COLLABORATION: Different teams can work on different libraries
 * - DISTRIBUTION: Share functionality without sharing source code
 * 
 * Example: You create a "PaymentLibrary" with credit card processing.
 * You can use it in a website, mobile app, and desktop app without rewriting code.
 */

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Ask user for Movie Name
            Console.Write("Enter Movie Name: ");
            string movieName = Console.ReadLine();

            // Ask user for Ticket Type
            Console.Write("Enter Ticket Type (Standard, VIP, IMAX): ");
            string typeInput = Console.ReadLine();
            Type type;
            while (!Enum.TryParse(typeInput, true, out type))
            {
                Console.Write("Invalid type! Enter Ticket Type (Standard, VIP, IMAX): ");
                typeInput = Console.ReadLine();
            }

            // Ask user for Seat Row
            Console.Write("Enter Seat Row (A-Z): ");
            char row;
            while (!char.TryParse(Console.ReadLine(), out row) || !char.IsLetter(row))
            {
                Console.Write("Invalid row! Enter Seat Row (A-Z): ");
            }
            row = char.ToUpper(row);

            // Ask user for Seat Number
            Console.Write("Enter Seat Number (1-100): ");
            int seatNumber;
            while (!int.TryParse(Console.ReadLine(), out seatNumber) || seatNumber <= 0)
            {
                Console.Write("Invalid number! Enter Seat Number (1-100): ");
            }

            Seat seat = new Seat(row, seatNumber);

            // Ask user for Ticket Price
            Console.Write("Enter Ticket Price: ");
            decimal price;
            while (!decimal.TryParse(Console.ReadLine(), out price) || price <= 0)
            {
                Console.Write("Invalid price! Enter Ticket Price: ");
            }

            // Create Ticket
            Ticket ticket = new Ticket(movieName, type, seat, price);

            // Ask user for Tax Percent
            Console.Write("Enter Tax Percent: ");
            double taxPercent;
            while (!double.TryParse(Console.ReadLine(), out taxPercent) || taxPercent < 0)
            {
                Console.Write("Invalid tax! Enter Tax Percent: ");
            }

            // Ask user for Discount
            Console.Write("Enter Discount Amount: ");
            double discountBefore;
            while (!double.TryParse(Console.ReadLine(), out discountBefore) || discountBefore < 0)
            {
                Console.Write("Invalid discount! Enter Discount Amount: ");
            }

            double discountAfter = discountBefore;

            

            // Print Ticket
            ticket.PrintTicket(taxPercent, discountBefore, discountAfter);

            Console.WriteLine("\nPress Enter to exit...");
            Console.ReadLine();
        }
    }
}