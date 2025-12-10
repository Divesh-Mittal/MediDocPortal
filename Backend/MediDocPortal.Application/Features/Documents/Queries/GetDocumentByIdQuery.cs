using MediatR;
using MediDocPortal.Domain.Entities;

namespace MediDocPortal.Application.Features.Documents.Queries
{
    public record GetDocumentByIdQuery(int Id) : IRequest<Document?>;
}
