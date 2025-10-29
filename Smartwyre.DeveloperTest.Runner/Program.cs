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

        Console.Write("Enter Rebate Identifier: ");
        string rebateId = Console.ReadLine();

        Console.Write("Enter Product Identifier: ");
        string productId = Console.ReadLine();

        Console.Write("Enter Volume: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal volume))
        {
            Console.WriteLine("Invalid volume.");
            return;
        }

        var request = new CalculateRebateRequest
        {
            RebateIdentifier = rebateId,
            ProductIdentifier = productId,
            Volume = volume
        };

        var result = rebateService.Calculate(request);

        if (result.Success)
        {
            Console.WriteLine("Rebate calculated successfully!");
            Console.WriteLine($"Details: {result.Message}");
            Console.WriteLine($"Rebate Amount: {result.RebateAmount:C}");
        }
        else
        {
            Console.WriteLine("Failed to calculate rebate.");
            Console.WriteLine($"Reason: {result.ErrorReason}");
        }
    }
}