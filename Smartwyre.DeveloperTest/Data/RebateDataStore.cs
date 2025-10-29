using System;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Data;

public class RebateDataStore : IRebateDataStore
{
    public Rebate GetRebate(string rebateIdentifier)
    {
        // Parse identifier to extract type and amount/percentage
        var parts = rebateIdentifier.Split('-');
        var rebateType = parts[0].ToUpper();
        
        // Default values
        IncentiveType incentiveType;
        decimal amount = 0m;
        decimal percentage = 0m;

        switch (rebateType)
        {
            case "FIXED_CASH":
                incentiveType = IncentiveType.FixedCashAmount;
                // If format is FIXED_CASH-75, use 75 as amount
                if (parts.Length > 1 && decimal.TryParse(parts[1], out var cashAmount))
                    amount = cashAmount;
                else
                    amount = 50m; // default
                break;
                
            case "FIXED_RATE":
                incentiveType = IncentiveType.FixedRateRebate;
                // If format is FIXED_RATE-0.15, use 0.15 as percentage
                if (parts.Length > 1 && decimal.TryParse(parts[1], out var rate))
                    percentage = rate;
                else
                    percentage = 0.1m; // default 10%
                break;
                
            case "PER_UOM":
                incentiveType = IncentiveType.AmountPerUom;
                // If format is PER_UOM-3.5, use 3.5 as amount per unit
                if (parts.Length > 1 && decimal.TryParse(parts[1], out var uomAmount))
                    amount = uomAmount;
                else
                    amount = 5m; // default
                break;
                
            default:
                throw new ArgumentException($"Invalid rebate identifier: {rebateIdentifier}. Valid formats: FIXED_CASH-amount, FIXED_RATE-rate, PER_UOM-amount");
        }

        return new Rebate
        {
            Identifier = rebateIdentifier,
            Incentive = incentiveType,
            Amount = amount,
            Percentage = percentage
        };
    }

    public void StoreCalculationResult(Rebate rebate, decimal rebateAmount)
    {
        // Update account in database, code removed for brevity
        Console.WriteLine("\n ===================");
        Console.WriteLine($"Stored calculation: Rebate '{rebate.Identifier}' -> Amount: {rebateAmount:C}");
    }
}
