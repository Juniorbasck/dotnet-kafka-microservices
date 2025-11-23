namespace payments_api.Features.SubmitPayment;

public interface IPostPayment
{
    Task<T> HandleASync();
}