using MediatR;
using Microsoft.Extensions.Logging;
using MediDocPortal.Application.Interfaces.Repositories;
using MediDocPortal.Domain.Entities;
using MediDocPortal.Application.Features.Documents.Commands;

namespace MediDocPortal.Application.Features.Documents.Handlers
{
    internal sealed class CreateDocumentCommandHandler : IRequestHandler<CreateDocumentCommand, int>
    {
        private readonly IDocumentRepository _repository;
        private readonly ILogger<CreateDocumentCommandHandler> _logger;

        public CreateDocumentCommandHandler(IDocumentRepository repository, ILogger<CreateDocumentCommandHandler> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<int> Handle(CreateDocumentCommand request, CancellationToken cancellationToken)
        {
            var doc = new Document { FileName = request.FileName, FilePath = request.FilePath, FileSize =request.FileSizeInBytes };
            var created = await _repository.CreateAsync(doc);
            if (!created)
            {
                _logger.LogWarning("Failed to create document {Name}", request.FileName);
                return 0;
            }
            _logger.LogInformation("Document {Name} created", request.FileName);
            return doc.Id;
        }
    }
}
