using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using payments_api.Shared.Domain.Payments;
using payments_api.Shared.Infrastructure.Messaging;

namespace payments_api.Features.SubmitPayment;

public class PostPaymentUseCase : IPostPaymentUseCase
{
    
    private readonly IKafkaProducer _producer;
    string topicName = "payments-topic";
    
    public PostPaymentUseCase(IKafkaProducer producer)
    {
        _producer = producer;
    }
    
    public async Task<Guid> HandleASync(PaymentRequest paymentRequest)
    {
        await _producer.SendAsync(topicName, paymentRequest);
        
        return paymentRequest.OrderId;
    }
}