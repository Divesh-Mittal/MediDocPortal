using MediatR;
using MediDocPortal.Domain.Entities;

namespace MediDocPortal.Application.Features.Documents.Queries
{
    public record GetAllDocumentsQuery : IRequest<IEnumerable<Document>>;
}
