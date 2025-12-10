# MediDoc Portal Application

## Project Overview

MediDoc Portal is a full-stack document management system designed for managing medical PDF documents. The application provides a user-friendly interface for uploading, viewing, downloading, and deleting PDF files with secure storage and metadata management.

### Key Features
- PDF document upload (max 5 MB)
- Document listing with metadata
- Document download functionality
- Document deletion with cleanup
- RESTful API architecture
- Clean Architecture with CQRS pattern
- Responsive Angular frontend

---

## Architecture

**Frontend:** Angular 17 (TypeScript)  
**Backend:** ASP.NET Core Web API (.NET 8.0)  
**Database:** Microsoft SQL Server  
**Storage:** Local File System (/Uploads)  
**Patterns:** Clean Architecture, CQRS (MediatR), Repository Pattern

### Project Structure
```
MediDocPortalApplication/
├── Backend/
│   ├── MediDocPortal.API/           # API Controllers & Middleware
│   ├── MediDocPortal.Application/   # Business Logic (CQRS)
│   ├── MediDocPortal.Domain/        # Domain Entities
│   ├── MediDocPortal.Persistence/   # EF Core & Repositories
│   └── MediDocPortal.Infrastructure/
├── Frontend/
│   └── MediDocPortal/               # Angular Application
└── README.md
```

---

## Getting Started

### Prerequisites

- **Node.js** (v18 or higher)
- **Angular CLI** (v17)
- **.NET SDK** (8.0 or higher)
- **SQL Server** (2019 or higher)
- **Git**

### Installation Steps

#### 1. Clone the Repository
```bash
git clone <repository-url>
cd MediDocPortalApplication
```

#### 2. Setup Backend

##### Configure Database Connection
Navigate to `Backend/MediDocPortal.API/appsettings.Development.json` and update the connection string:
```json
{
  "ConnectionStrings": {
    "MediDocDb": "Server=YOUR_SERVER;Database=MediDocDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

##### Install Backend Dependencies & Run
```bash
cd Backend/MediDocPortal.API
dotnet restore
dotnet build
dotnet run
```

The API will start at: `https://localhost:7215`

**Note:** Database migrations will run automatically on first startup in development mode.

#### 3. Setup Frontend

##### Install Dependencies
```bash
cd Frontend/MediDocPortal
npm install
```

##### Configure API URL (Optional)
Update `src/environments/environment.ts` if needed:
```typescript
export const environment = {
  apiBaseUrl: 'https://localhost:7215'
};
```

##### Run Frontend
```bash
npm start
# or
ng serve
```

The application will open at: `http://localhost:4200`

---

## API Documentation

### Base URL
```
https://localhost:7215
```

### Endpoints

#### 1. Upload Document
```http
POST /documents/upload
Content-Type: multipart/form-data
```

**cURL Example:**
```bash
curl -X POST https://localhost:7215/documents/upload \
  -H "Content-Type: multipart/form-data" \
  -F "file=@/path/to/document.pdf"
```

**Postman:**
- Method: `POST`
- URL: `https://localhost:7215/documents/upload`
- Body: `form-data`
  - Key: `file` (type: File)
  - Value: Select PDF file

**Response (201 Created):**
```json
{
  "success": true,
  "message": "Document uploaded successfully",
  "data": {
    "id": 1,
    "name": "document.pdf",
    "url": "/Uploads/abc123-guid_document.pdf"
  },
  "error": null
}
```

---

#### 2. Get All Documents
```http
GET /documents
```

**cURL Example:**
```bash
curl -X GET https://localhost:7215/documents
```

**Postman:**
- Method: `GET`
- URL: `https://localhost:7215/documents`

**Response (200 OK):**
```json
{
  "success": true,
  "message": "Documents retrieved successfully",
  "data": [
    {
      "id": 1,
      "fileName": "document1.pdf",
      "filePath": "/Uploads/abc123_document1.pdf",
      "fileSize": 2048576,
      "createdAt": "2025-12-10T10:30:00Z",
      "updatedAt": null
    }
  ],
  "error": null
}
```

---

#### 3. Download Document
```http
GET /documents/{id}
```

**cURL Example:**
```bash
curl -X GET https://localhost:7215/documents/1 \
  --output document.pdf
```

**Postman:**
- Method: `GET`
- URL: `https://localhost:7215/documents/1`
- Send and Save Response > Save to a file

**Response:** Binary PDF file stream

---

#### 4. Delete Document
```http
DELETE /documents/{id}
```

**cURL Example:**
```bash
curl -X DELETE https://localhost:7215/documents/1
```

**Postman:**
- Method: `DELETE`
- URL: `https://localhost:7215/documents/1`

**Response (200 OK):**
```json
{
  "success": true,
  "message": "Document deleted successfully",
  "data": {
    "id": 1,
    "fileName": "document.pdf",
    "deleted": true
  },
  "error": null
}
```

---

## Testing the Application

### Using Postman

1. Import the following endpoints into Postman
2. Ensure backend is running on `https://localhost:7215`
3. Test each endpoint in order:
   - Upload a PDF document
   - List all documents
   - Download a specific document
   - Delete a document

### Using Browser

1. Navigate to `http://localhost:4200`
2. Use the UI to:
   - Upload PDF files (max 5 MB)
   - View document list
   - Download documents
   - Delete documents

