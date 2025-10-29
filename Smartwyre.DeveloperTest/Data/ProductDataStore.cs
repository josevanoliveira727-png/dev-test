using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Data;

public class ProductDataStore : IProductDataStore
{
    public Product GetProduct(string productIdentifier)
    {
        // Return a realistic product for testing
        return new Product
        {
            Identifier = productIdentifier,
            Price = 100m, // Set a default price
            SupportedIncentives = SupportedIncentiveType.FixedCashAmount | 
                                  SupportedIncentiveType.FixedRateRebate | 
                                  SupportedIncentiveType.AmountPerUom // Support all types
        };
    }
}