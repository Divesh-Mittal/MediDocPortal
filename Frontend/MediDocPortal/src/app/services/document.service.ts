import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { Document, ApiResponse, UploadResponse, DeleteResponse } from '../models/document.model';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class DocumentService {
  private apiUrl = environment.apiBaseUrl + '/documents';

  constructor(private http: HttpClient) {}

  uploadDocument(file: File): Observable<ApiResponse<UploadResponse>> {
    const formData = new FormData();
    formData.append('file', file);

    return this.http.post<ApiResponse<UploadResponse>>(`${this.apiUrl}/upload`, formData)
      .pipe(catchError(this.handleError));
  }

  getAllDocuments(): Observable<ApiResponse<Document[]>> {
    return this.http.get<ApiResponse<Document[]>>(this.apiUrl)
      .pipe(catchError(this.handleError));
  }

  downloadDocument(id: number): Observable<Blob> {
    return this.http.get(`${this.apiUrl}/${id}`, { responseType: 'blob' })
      .pipe(catchError(this.handleError));
  }

  deleteDocument(id: number): Observable<ApiResponse<DeleteResponse>> {
    return this.http.delete<ApiResponse<DeleteResponse>>(`${this.apiUrl}/${id}`)
      .pipe(catchError(this.handleError));
  }

  private handleError(error: HttpErrorResponse) {
    let errorMessage = 'An error occurred';
    if (error.error instanceof ErrorEvent) {
      errorMessage = error.error.message;
    } else {
      errorMessage = `Server returned code ${error.status}: ${error.message}`;
    }
    return throwError(() => new Error(errorMessage));
  }
}
