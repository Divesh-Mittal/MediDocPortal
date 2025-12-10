using MediatR;
using Microsoft.Extensions.Logging;
using MediDocPortal.Application.Interfaces.Repositories;
using MediDocPortal.Domain.Entities;
using MediDocPortal.Domain.Exceptions;
using MediDocPortal.Application.Features.Documents.Commands;

namespace MediDocPortal.Application.Features.Documents.Handlers
{
    internal sealed class DeleteDocumentCommandHandler : IRequestHandler<DeleteDocumentCommand, bool>
    {
        private readonly IDocumentRepository _repository;
        private readonly ILogger<DeleteDocumentCommandHandler> _logger;

        public DeleteDocumentCommandHandler(IDocumentRepository repository, ILogger<DeleteDocumentCommandHandler> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<bool> Handle(DeleteDocumentCommand request, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(request.Id);
            if (entity == null)
            {
                _logger.LogWarning("Document {Id} not found for deletion", request.Id);
                throw new NotFoundException(nameof(Document), request.Id.ToString());
            }
            var deleted = await _repository.DeleteAsync(entity);
            if (!deleted)
            {
                _logger.LogWarning("Failed to delete document {Id}", request.Id);
            }
            else
            {
                _logger.LogInformation("Document {Id} deleted", request.Id);
            }
            return deleted;
        }
    }
}
