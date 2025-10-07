using System;
using System.ComponentModel.DataAnnotations;

namespace ClearBank.DeveloperTest.Types
{
    public class MakePaymentRequest
    {
        [Required(ErrorMessage = "Please provide a Creditor Account Number")]
        public string CreditorAccountNumber { get; set; }

        [Required(ErrorMessage = "Please provide a Debtor Account Number")]
        public string DebtorAccountNumber { get; set; }

        [Required(ErrorMessage = "Please provide a payment amount")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Please provide a Payment Date")]
        public DateTime PaymentDate { get; set; }

        [EnumDataType(typeof(PaymentScheme), ErrorMessage = "Please provide a valid Payment Scheme")]
        public PaymentScheme PaymentScheme { get; set; }
    }
}
