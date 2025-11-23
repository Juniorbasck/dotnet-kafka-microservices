using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using payments_api.Shared.Domain.Payments;
using payments_api.Shared.Infrastructure.Messaging;

namespace payments_api.Features.SubmitPayment;

[ApiController]
[Route("payments")]
public class PaymentController : ControllerBase
{
    private readonly IPostPaymentUseCase _postPaymentUseCase;

    public PaymentController(IPostPaymentUseCase postPaymentUseCase)
    {
        _postPaymentUseCase = postPaymentUseCase;
    }
    
    [HttpPost]
    public async Task<IActionResult> SubmitPayment([FromBody] PaymentRequest request)
    {
        var result = _postPaymentUseCase.HandleASync(request);
        
        return Accepted(new 
        { 
            status = "Processing", 
            message = "Pagamento recebido e enviado para análise.",
            transactionId = result
        });
    }
    
}