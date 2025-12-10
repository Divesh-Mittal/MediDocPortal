using MediatR;
using Microsoft.Extensions.Logging;
using MediDocPortal.Application.Interfaces.Repositories;
using MediDocPortal.Domain.Entities;
using MediDocPortal.Application.Features.Documents.Queries;

namespace MediDocPortal.Application.Features.Documents.Handlers
{
    internal sealed class GetDocumentByIdQueryHandler : IRequestHandler<GetDocumentByIdQuery, Document?>
    {
        private readonly IDocumentRepository _repository;
        private readonly ILogger<GetDocumentByIdQueryHandler> _logger;

        public GetDocumentByIdQueryHandler(IDocumentRepository repository, ILogger<GetDocumentByIdQueryHandler> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<Document?> Handle(GetDocumentByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(request.Id);
            if (entity == null)
            {
                _logger.LogInformation("Document {Id} not found", request.Id);
            }
            else
            {
                _logger.LogInformation("Document {Id} retrieved", request.Id);
            }
            return entity;
        }
    }
}
