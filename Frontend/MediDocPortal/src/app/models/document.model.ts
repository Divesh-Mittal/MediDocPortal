export interface Document {
  id: number;
  fileName: string;
  filePath: string;
  fileSizeKB: number;
}

export interface ApiResponse<T> {
  success: boolean;
  data: T;
  message: string | null;
  error: string | null;
}

export interface UploadResponse {
  id: number;
  name: string;
  url: string;
}

export interface DeleteResponse {
  id: number;
}
