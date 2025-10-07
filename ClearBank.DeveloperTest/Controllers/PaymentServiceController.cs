using ClearBank.DeveloperTest.Services;
using ClearBank.DeveloperTest.Types;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ClearBank.DeveloperTest.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PaymentServiceController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        public PaymentServiceController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpPost]
        public MakePaymentResult Post(MakePaymentRequest request)
        {
            return _paymentService.MakePayment(request);
        }
    }
}
