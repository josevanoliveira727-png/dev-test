using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Data;

public class ProductDataStore : IProductDataStore
{
    public Product GetProduct(string productIdentifier)
    {
        // Parse identifier to extract price
        var parts = productIdentifier.Split('-');
        decimal price = 100m; // default
        
        if (parts.Length > 1 && decimal.TryParse(parts[1], out var parsedPrice))
        {
            price = parsedPrice;
        }

        // Return a realistic product for testing
        return new Product
        {
            Identifier = productIdentifier,
            Price = price,
            SupportedIncentives = SupportedIncentiveType.FixedCashAmount | 
                                SupportedIncentiveType.FixedRateRebate | 
                                SupportedIncentiveType.AmountPerUom // Support all types
        };
    }
}
