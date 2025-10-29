using System;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Data;

public class RebateDataStore : IRebateDataStore
{
    public Rebate GetRebate(string rebateIdentifier)
    {
        // Return different incentive types based on identifier
        var incentiveType = rebateIdentifier switch
        {
            "FIXED_CASH" => IncentiveType.FixedCashAmount,
            "FIXED_RATE" => IncentiveType.FixedRateRebate,
            "PER_UOM" => IncentiveType.AmountPerUom,
            _ => throw new ArgumentException($"Invalid rebate identifier: {rebateIdentifier}. Valid options: FIXED_CASH, FIXED_RATE, PER_UOM")
        };

        return new Rebate
        {
            Identifier = rebateIdentifier,
            Incentive = incentiveType,
            Amount = incentiveType == IncentiveType.FixedRateRebate ? 0m : 50m, // Amount for non-rate types
            Percentage = incentiveType == IncentiveType.FixedRateRebate ? 0.1m : 0m // Percentage for rate type
        };
    }

    public void StoreCalculationResult(Rebate rebate, decimal rebateAmount)
    {
        // Update account in database, code removed for brevity
        
        Console.WriteLine($"\n Stored calculation: Rebate '{rebate.Identifier}' -> Amount: {rebateAmount:C}");
    }
}
