namespace ClearBank.DeveloperTest.Types
{
    public class MakePaymentResult
    {
        public bool Success { get; set; }
        
        public static MakePaymentResult FailedResult => new();
        public static MakePaymentResult SuccessResult => new()
        {
            Success = true
        };
    }
}
