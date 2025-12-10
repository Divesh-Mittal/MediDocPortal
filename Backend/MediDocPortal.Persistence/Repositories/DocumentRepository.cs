using MediDocPortal.Application.Interfaces.Repositories;
using MediDocPortal.Domain.Entities;

namespace MediDocPortal.Persistence.Repositories
{
    internal class DocumentRepository : GenericRepository<Document>, IDocumentRepository
    {
        public DocumentRepository(MediDocPortalDbContext context) : base(context)
        {
        }
    }
}
