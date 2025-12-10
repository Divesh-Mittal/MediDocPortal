using MediatR;

namespace MediDocPortal.Application.Features.Documents.Commands
{
    public class CreateDocumentCommand(string fileName, string filePath, long fileSizeInBytes) : IRequest<int>
    {
        public string FileName { get; set; } = fileName;
        public string FilePath { get; set; } = filePath;
        public long FileSizeInBytes { get; set; } = fileSizeInBytes;
    } 
}
