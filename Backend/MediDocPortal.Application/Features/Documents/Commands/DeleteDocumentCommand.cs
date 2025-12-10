using MediatR;

namespace MediDocPortal.Application.Features.Documents.Commands
{
    public class DeleteDocumentCommand : IRequest<bool>
    {
        public int Id { get; }
        public DeleteDocumentCommand(int id) => Id = id;
    }
}
