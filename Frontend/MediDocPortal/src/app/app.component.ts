import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DocumentService } from './services/document.service';
import { Document } from './models/document.model';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})

export class AppComponent implements OnInit {
  documents: Document[] = [];
  selectedFile: File | null = null;
  isUploading = false;
  errorMessage = '';
  successMessage = '';
  notificationTimeout: any;

  // Modal state
  showDeleteModal = false;
  documentIdToDelete: number | null = null;
  documentNameToDelete: string = '';

  constructor(private documentService: DocumentService) {}

  ngOnInit(): void {
    this.loadDocuments();
  }

  private showSuccess(message: string) {
    this.successMessage = message;
    clearTimeout(this.notificationTimeout);
    this.notificationTimeout = setTimeout(() => {
      this.successMessage = '';
    }, 3000);
  }

  private showError(message: string) {
    this.errorMessage = message;
    clearTimeout(this.notificationTimeout);
    this.notificationTimeout = setTimeout(() => {
      this.errorMessage = '';
    }, 3000);
  }

  // file input change handler
  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      const file = input.files[0];
      if (file.type === 'application/pdf') {
        this.selectedFile = file;
        this.errorMessage = '';
      } else {
        this.selectedFile = null;
        this.errorMessage = 'Please select a PDF file';
        input.value = '';
      }
    }
  }

  uploadDocument(): void {
    if (!this.selectedFile) {
      this.showError('Please select a file');
      return;
    }

    this.isUploading = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.documentService.uploadDocument(this.selectedFile).subscribe({
      next: (response) => {
        if (response.success) {
          this.showSuccess(response.message || 'Document uploaded successfully');
          this.selectedFile = null;
          this.loadDocuments();
          const fileInput = document.getElementById('fileInput') as HTMLInputElement;
          if (fileInput) fileInput.value = '';
        }
        this.isUploading = false;
      },
      error: (error) => {
        this.showError(error.message || 'Failed to upload document');
        this.isUploading = false;
      }
    });
  }

  loadDocuments(): void {
    this.documentService.getAllDocuments().subscribe({
      next: (response) => {
        if (response.success) {
          this.documents = response.data;
        }
      },
      error: (error) => {
        this.errorMessage = error.message || 'Failed to load documents';
      }
    });
  }

  downloadDocument(id: number, fileName: string): void {
    this.documentService.downloadDocument(id).subscribe({
      next: (blob) => {
        const url = window.URL.createObjectURL(blob);
        const link = document.createElement('a');
        link.href = url;
        link.download = fileName;
        link.click();
        window.URL.revokeObjectURL(url);
        this.showSuccess('Document downloaded successfully');
      },
      error: (error) => {
        this.showError(error.message || 'Failed to download document');
      }
    });
  }

  openDeleteModal(id: number, name: string): void {
    this.documentIdToDelete = id;
    this.documentNameToDelete = name;
    this.showDeleteModal = true;
  }

  closeDeleteModal(): void {
    this.showDeleteModal = false;
    this.documentIdToDelete = null;
    this.documentNameToDelete = '';
  }

  confirmDelete(): void {
    if (this.documentIdToDelete == null) return;
    this.documentService.deleteDocument(this.documentIdToDelete).subscribe({
      next: (response) => {
        if (response.success) {
          this.showSuccess(response.message || 'Document deleted successfully');
          this.loadDocuments();
        }
        this.closeDeleteModal();
      },
      error: (error) => {
        this.showError(error.message || 'Failed to delete document');
        this.closeDeleteModal();
      }
    });
  }

  // Update deleteDocument to use modal
  deleteDocument(id: number, name: string): void {
    this.openDeleteModal(id, name);
  }

  formatFileSize(sizeKB: number): string {
    if (sizeKB < 1024) {
      return `${sizeKB.toFixed(2)} KB`;
    }
    return `${(sizeKB / 1024).toFixed(2)} MB`;
  }
}
