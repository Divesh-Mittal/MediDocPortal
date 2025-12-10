using MediDocPortal.Domain.Common;

namespace MediDocPortal.Domain.Entities
{
    public class Document : Base
    {
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public long FileSize { get; set; }
    }
}
