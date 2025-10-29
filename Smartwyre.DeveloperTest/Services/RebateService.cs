using System;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services;

public class RebateService : IRebateService
{
    private readonly IRebateDataStore _rebateDataStore;
    private readonly IProductDataStore _productDataStore;
    private readonly IIncentiveCalculatorFactory _calculatorFactory;

    public RebateService(
        IRebateDataStore rebateDataStore,
        IProductDataStore productDataStore,
        IIncentiveCalculatorFactory calculatorFactory)
    {
        _rebateDataStore = rebateDataStore;
        _productDataStore = productDataStore;
        _calculatorFactory = calculatorFactory;
    }

    public CalculateRebateResult Calculate(CalculateRebateRequest request)
    {
        var result = new CalculateRebateResult();

        // Fetch data
        var rebate = _rebateDataStore.GetRebate(request.RebateIdentifier);
        var product = _productDataStore.GetProduct(request.ProductIdentifier);

        // Validate existence
        if (rebate == null)
        {
            result.Success = false;
            result.ErrorReason = "Rebate not found.";
            return result;
        }

        if (product == null)
        {
            result.Success = false;
            result.ErrorReason = "Product not found.";
            return result;
        }

        // Get calculator for incentive type
        IIncentiveCalculator calculator;
        try
        {
            calculator = _calculatorFactory.GetCalculator(rebate.Incentive);
        }
        catch (InvalidOperationException ex)
        {
            result.Success = false;
            result.ErrorReason = ex.Message;
            return result;
        }

        // Check if applicable
        if (!calculator.IsApplicable(rebate, product, request))
        {
            result.Success = false;
            result.ErrorReason = "Request does not meet criteria for this rebate type.";
            return result;
        }

        // Calculate
        var rebateAmount = calculator.Calculate(rebate, product, request);

        // Store result
        _rebateDataStore.StoreCalculationResult(rebate, rebateAmount);

        result.Success = true;
        result.RebateAmount = rebateAmount;
        result.Message = $"Successfully calculated rebate of {rebateAmount:C} for product '{product.Identifier}' under rebate '{rebate.Identifier}'.";

        return result;
    }
}