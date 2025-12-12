using MediatR;

namespace businessKyrsBack.Endpoints;

public record IHttpRequest<T> : IHttpRequestInterface<T>;

public class IHttpRequestClass<T> : IHttpRequestInterface<T>;

public interface IHttpRequestInterface<T> : IRequest<Response<T>>;
