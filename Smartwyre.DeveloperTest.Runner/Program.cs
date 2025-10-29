using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Services;
using Smartwyre.DeveloperTest.Types;
using System;

namespace Smartwyre.DeveloperTest.Runner;

class Program
{
    static void Main(string[] args)
    {

        // Simulate DI manually for console app
        var rebateDataStore = new RebateDataStore();
        var productDataStore = new ProductDataStore();
        var calculatorFactory = new IncentiveCalculatorFactory();
        var rebateService = new RebateService(rebateDataStore, productDataStore, calculatorFactory);

        Console.WriteLine("=== Rebate Calculator ===");
        Console.WriteLine("Valid rebate formats:");
        Console.WriteLine("  FIXED_CASH-amount (e.g., FIXED_CASH-75)");
        Console.WriteLine("  FIXED_RATE-rate (e.g., FIXED_RATE-0.15)");
        Console.WriteLine("  PER_UOM-amount (e.g., PER_UOM-3.5)");
        Console.WriteLine("Valid product formats:");
        Console.WriteLine("  PRODUCT-price (e.g., PRODUCT-150)");
        Console.WriteLine();

        Console.Write("Enter Rebate Identifier: ");
        string rebateId = Console.ReadLine();

        Console.Write("Enter Product Identifier: ");
        string productId = Console.ReadLine();

        Console.Write("Enter Volume: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal volume))
        {
            Console.WriteLine("Invalid volume. Please enter a valid number.");
            return;
        }


        var request = new CalculateRebateRequest
        {
            RebateIdentifier = rebateId,
            ProductIdentifier = productId,
            Volume = volume
        };

        try
        {
            var result = rebateService.Calculate(request);

            if (result.Success)
            {
                Console.WriteLine("Rebate calculated successfully!");
                Console.WriteLine($" Details: {result.Message}");
                Console.WriteLine($" Rebate Amount: {result.RebateAmount:C}");
            }
            else
            {
                Console.WriteLine("Failed to calculate rebate.");
                Console.WriteLine($" Reason: {result.ErrorReason}");
            }
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine("Invalid input provided.");
            Console.WriteLine($" Error: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An unexpected error occurred.");
            Console.WriteLine($" Error: {ex.Message}");
        }
    }
}
