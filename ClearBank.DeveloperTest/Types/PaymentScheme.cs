using System.ComponentModel;

namespace ClearBank.DeveloperTest.Types
{
    public enum PaymentScheme
    {
        [Description("Faster Payments")]
        FasterPayments = 1 << 0,
        [Description("Bacs")]
        Bacs = 1 << 1,
        [Description("Chaps")]
        Chaps = 1 << 2
    }
}
