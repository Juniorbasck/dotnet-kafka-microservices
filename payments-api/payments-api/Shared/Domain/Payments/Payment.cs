namespace payments_api.Shared.Domain.Payments;

public record PaymentRequest(
    Guid UserId, 
    Guid OrderId, 
    decimal Amount, 
    string Currency
);