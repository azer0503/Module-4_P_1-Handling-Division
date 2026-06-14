using System;
class Execute
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter the First Number: ");
        string input1 = Console.ReadLine();

        Console.WriteLine("Enter the Second Number: ");
        string input2 = Console.ReadLine();

        try
        {
            int number1 = Convert.ToInt32(input1);
            int number2 = Convert.ToInt32(input2);

            int result = Divide(number1, number2);
            Console.WriteLine($"The result of {number1} divided by {number2} is: {result}");
        }
        catch (FormatException ex)
        {
            Console.WriteLine("Error: One or both of the inputs are not valid integers");
            Console.WriteLine($"Detailed error message: {ex.Message}");
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine("Error: Division by zero is not allowed.");
            Console.WriteLine($"Detailed error message: {ex.Message}");
        }
        catch (OverflowException ex)
        {
            Console.WriteLine("Error: The entered amount has been exceded");
            Console.WriteLine($"Detailed error message: {ex.Message}");
        }
        
        catch (ArgumentNullException ex)
        {
            Console.WriteLine("\n[Caught Expected Exception!]");
            Console.WriteLine($"Error: You passed a null argument to the method.");
            Console.WriteLine($"ParamName that caused the issue: {ex.Message}");
        }
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }

    static int Divide(int a, int b)
    {
        return a / b;
    }
    
    }