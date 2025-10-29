namespace Smartwyre.DeveloperTest.Types;

public class CalculateRebateResult
{
    public bool Success { get; set; }
    public string Message { get; set; }        // Add a message field
    public decimal? RebateAmount { get; set; } // Add rebate amount if successful
    public string ErrorReason { get; set; }    // Add specific error reason if failed
}