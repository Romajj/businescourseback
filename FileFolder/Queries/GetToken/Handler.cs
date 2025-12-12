using businessKyrsBack.Endpoints;
using MediatR;
using Microsoft.AspNetCore.Antiforgery;

namespace businessKyrsBack.FileFolder.Queries.GetToken
{
    public record GetTokenRequest() : IHttpRequest<string>;

    public class Handler : IRequestHandler<GetTokenRequest, Response<string>>
    {
        private readonly IAntiforgery _forgeryService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public Handler(IAntiforgery forgeryService, IHttpContextAccessor httpContextAccessor)
        {
            _forgeryService = forgeryService;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<Response<string>> Handle(
            GetTokenRequest request,
            CancellationToken cancellationToken
        )
        {
            var _context = _httpContextAccessor.HttpContext;
            var tokens = _forgeryService.GetAndStoreTokens(_context);
            var xsrfToken = tokens.RequestToken!; // Cross-site request forgery token

            return SuccessResponses.Ok(xsrfToken);
        }
    }
}
