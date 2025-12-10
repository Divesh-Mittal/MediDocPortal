using MediatR;
using Microsoft.Extensions.Logging;
using MediDocPortal.Application.Interfaces.Repositories;
using MediDocPortal.Domain.Entities;
using MediDocPortal.Application.Features.Documents.Queries;

namespace MediDocPortal.Application.Features.Documents.Handlers
{
    internal sealed class GetAllDocumentsQueryHandler : IRequestHandler<GetAllDocumentsQuery, IEnumerable<Document>>
    {
        private readonly IDocumentRepository _repository;
        private readonly ILogger<GetAllDocumentsQueryHandler> _logger;

        public GetAllDocumentsQueryHandler(IDocumentRepository repository, ILogger<GetAllDocumentsQueryHandler> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<IEnumerable<Document>> Handle(GetAllDocumentsQuery request, CancellationToken cancellationToken)
        {
            var result = await _repository.GetAllAsync();
            _logger.LogInformation("Retrieved {Count} documents", result?.Count() ?? 0);
            return result ?? Enumerable.Empty<Document>();
        }
    }
}
