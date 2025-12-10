using MediatR;
using MediDocPortal.API.Models;
using MediDocPortal.Application.Features.Documents.Commands;
using MediDocPortal.Application.Features.Documents.Queries;
using MediDocPortal.Domain.Entities;
using MediDocPortal.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace MediDocPortal.API.Controllers
{
    [ApiController]
    public class DocumentController : Controller
    {
        private readonly IMediator _mediator;
        private readonly ILogger<DocumentController> _logger;
        private const string UploadsFolderName = "Uploads";

        public DocumentController(IMediator mediator, ILogger<DocumentController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        // Upload a PDF document only and store it in the Uploads folder locally
        [HttpPost("documents/upload")]
        [RequestSizeLimit(5_000_000)] // 5 MB
        public async Task<IActionResult> UploadDocument()
        {
            if (Request.Form?.Files == null || Request.Form.Files.Count == 0)
            {
                _logger.LogWarning("No file provided in upload request");
                return BadRequest(ApiResponse<object>.Fail("No file provided", new ApiError { Code = "bad_request", Detail = "No file provided", TraceId = HttpContext.TraceIdentifier }));
            }

            var file = Request.Form.Files[0];
            if (file.Length == 0)
            {
                _logger.LogWarning("Empty file uploaded");
                return BadRequest(ApiResponse<object>.Fail("Empty file", new ApiError { Code = "bad_request", Detail = "Empty file", TraceId = HttpContext.TraceIdentifier }));
            }

            // Validate PDF by content type and extension
            var isPdf = (file.ContentType?.Equals("application/pdf", StringComparison.OrdinalIgnoreCase) ?? false)
                        || (Path.GetExtension(file.FileName).Equals(".pdf", StringComparison.OrdinalIgnoreCase));
            if (!isPdf)
            {
                _logger.LogWarning("Invalid file type: {ContentType}", file.ContentType);
                return BadRequest(ApiResponse<object>.Fail("Only PDF files are allowed", new ApiError { Code = "bad_request", Detail = "Only PDF files are allowed", TraceId = HttpContext.TraceIdentifier }));
            }

            var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), UploadsFolderName);
            Directory.CreateDirectory(uploadsPath);

            var safeFileName = Path.GetFileName(file.FileName);
            var uniqueName = $"{Guid.NewGuid()}_{safeFileName}";
            var fullPath = Path.Combine(uploadsPath, uniqueName);

            await using (var stream = System.IO.File.Create(fullPath))
            {
                await file.CopyToAsync(stream);
            }

            var url = $"/{UploadsFolderName}/{uniqueName}"; // relative path reference
            var name = safeFileName;
            var fileSizeInBytes = file.Length;
            var createdId = await _mediator.Send(new CreateDocumentCommand(name, url, fileSizeInBytes));
            if (createdId == 0)
            {
                // Rollback file if DB create failed
                try { System.IO.File.Delete(fullPath); } catch { /* ignore */ }
                return StatusCode(500, ApiResponse<object>.Fail("Failed to persist document", new ApiError { Code = "internal_error", Detail = null, TraceId = HttpContext.TraceIdentifier }));
            }

            _logger.LogInformation("Document {Id} uploaded: {Name}", createdId, name);
            var payload = new { id = createdId, name, url };
            return StatusCode(201, ApiResponse<object>.Ok(payload, "Document uploaded successfully"));
        }

        // Download the given file
        [HttpGet("documents/{id}")]
        public async Task<IActionResult> GetDocument([FromRoute] int id)
        {
            var doc = await _mediator.Send(new GetDocumentByIdQuery(id));
            if (doc == null)
            {
                _logger.LogInformation("Document {Id} not found", id);
                throw new NotFoundException(nameof(Document), id.ToString());
            }

            var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), UploadsFolderName);
            var fileName = Path.GetFileName(doc.FilePath);
            var fullPath = Path.Combine(uploadsPath, fileName);

            if (!System.IO.File.Exists(fullPath))
            {
                _logger.LogWarning("File for document {Id} missing at {Path}", id, fullPath);
                throw new NotFoundException(nameof(Document), id.ToString());
            }

            var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);
            return File(stream, "application/pdf", doc.FileName);
        }

        // List all documents
        [HttpGet("documents")]
        public async Task<IActionResult> GetAllDocuments()
        {
            var docs = await _mediator.Send(new GetAllDocumentsQuery());
            var list = docs.Select(d => new { d.Id, d.FileName, d.FilePath, FileSizeKB = d.FileSize / 1024.0 });
            return Ok(ApiResponse<object>.Ok(list));
        }

        // Delete a file and its DB record
        [HttpDelete("documents/{id}")]
        public async Task<IActionResult> DeleteDocument([FromRoute] int id)
        {
            var doc = await _mediator.Send(new GetDocumentByIdQuery(id));
            if (doc == null)
            {
                _logger.LogInformation("Document {Id} not found for delete", id);
                throw new NotFoundException(nameof(Document), id.ToString());
            }

            var deleted = await _mediator.Send(new DeleteDocumentCommand(id));
            if (!deleted)
            {
                return StatusCode(500, ApiResponse<object>.Fail("Failed to delete document", new ApiError { Code = "internal_error", Detail = null, TraceId = HttpContext.TraceIdentifier }));
            }

            // Attempt to delete local file
            try
            {
                var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), UploadsFolderName);
                var fileName = Path.GetFileName(doc.FilePath);
                var fullPath = Path.Combine(uploadsPath, fileName);
                if (System.IO.File.Exists(fullPath))
                {
                    System.IO.File.Delete(fullPath);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting file for document {Id}", id);
            }

            _logger.LogInformation("Document {Id} deleted", id);
            return Ok(ApiResponse<object>.Ok(new { id }, "Document deleted successfully"));
        }
    }
}
