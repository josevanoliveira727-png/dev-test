using System;
using System.Collections.Generic;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services;

public class IncentiveCalculatorFactory : IIncentiveCalculatorFactory
{
    private readonly Dictionary<IncentiveType, IIncentiveCalculator> _calculators;

    public IncentiveCalculatorFactory()
    {
        _calculators = new Dictionary<IncentiveType, IIncentiveCalculator>
        {
            { IncentiveType.FixedCashAmount, new FixedCashAmountCalculator() },
            { IncentiveType.FixedRateRebate, new FixedRateRebateCalculator() },
            { IncentiveType.AmountPerUom, new AmountPerUomCalculator() }
        };
    }

    public IIncentiveCalculator GetCalculator(IncentiveType incentiveType)
    {
        return _calculators.TryGetValue(incentiveType, out var calculator)
            ? calculator
            : throw new InvalidOperationException($"No calculator found for incentive type: {incentiveType}");
    }
}