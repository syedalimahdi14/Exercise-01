// See https://aka.ms/new-console-template for more information
// This C# console application demonstrates robust input parsing with retries.
// It prompts the user for an integer and gives them three attempts.

using System;

class RetryParsing
{
    static void Main(string[] args)
    {
        // Step 1: Set attempts to 0 and maxAttempts to 3.
        int attempts = 0;
        int maxAttempts = 3;
        bool isSuccess = false;
        int parsedNumber = 0;

        Console.WriteLine("Please enter a single integer. You have 3 attempts.");

        // Step 2: Loop while attempts < maxAttempts: prompt and TryParse.
        while (attempts < maxAttempts)
        {
            Console.Write($"Attempt {attempts + 1}: ");
            string? userInput = Console.ReadLine();

            // Use int.TryParse to safely attempt conversion
            if (int.TryParse(userInput, out parsedNumber))
            {
                // Step 3: If success: print the number and exit; otherwise increment attempts and notify.
                Console.WriteLine($"\nSuccess! You entered the number: {parsedNumber}");
                isSuccess = true;
                break; // Exit the loop on success
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a valid integer.");
                attempts++;
            }
        }

        // Step 4: If all attempts fail: print a final friendly message.
        if (!isSuccess)
        {
            Console.WriteLine("\nAll attempts failed. Please try again later.");
        }
    }
}
