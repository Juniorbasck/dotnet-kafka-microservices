using Microsoft.AspNetCore.Mvc;
using payments_api.Shared.Domain.Payments;

namespace payments_api.Features.SubmitPayment;

public interface IPostPaymentUseCase
{
    Task<Guid> HandleASync(PaymentRequest paymentRequest);
}

