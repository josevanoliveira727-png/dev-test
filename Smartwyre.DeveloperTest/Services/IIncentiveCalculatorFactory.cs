using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services;

public interface IIncentiveCalculatorFactory
{
    IIncentiveCalculator GetCalculator(IncentiveType incentiveType);
}
