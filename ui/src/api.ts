import type { CreateTaskRequest, Task, TaskStatus, UpdateTaskRequest } from './types';

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000';
const API_BASE = `${API_BASE_URL}/api`;

async function fetchApi<T>(
  endpoint: string,
  options?: RequestInit
): Promise<T> {
  const response = await fetch(`${API_BASE}${endpoint}`, {
    ...options,
    headers: {
      'Content-Type': 'application/json',
      ...options?.headers,
    },
  });

  if (!response.ok) {
    const error = await response.text();
    throw new Error(error || `HTTP ${response.status}`);
  }

  if (response.status === 204) {
    return undefined as T;
  }

  return response.json();
}

export const taskApi = {
  getAll: () => fetchApi<Task[]>('/tasks'),

  create: (request: CreateTaskRequest) =>
    fetchApi<Task>('/tasks', {
      method: 'POST',
      body: JSON.stringify(request),
    }),

  update: (id: string, request: UpdateTaskRequest) =>
    fetchApi<Task>(`/tasks/${id}`, {
      method: 'PUT',
      body: JSON.stringify(request),
    }),

  delete: (id: string) =>
    fetchApi<void>(`/tasks/${id}`, {
      method: 'DELETE',
    }),

  updateStatus: (id: string, status: TaskStatus) =>
    fetchApi<Task>(`/tasks/${id}/status`, {
      method: 'POST',
      body: JSON.stringify({ status }),
    }),
};

export const profileApi = {
  getImage: async (): Promise<string | null> => {
    const result = await fetchApi<{ imageUrl: string | null }>('/profile/image');
    return result.imageUrl;
  },

  uploadImage: async (file: File): Promise<string> => {
    const formData = new FormData();
    formData.append('file', file);

    const response = await fetch(`${API_BASE}/profile/image`, {
      method: 'POST',
      body: formData,
    });

    if (!response.ok) {
      const error = await response.text();
      throw new Error(error || 'Upload failed');
    }

    const result = await response.json();
    return `${API_BASE_URL}${result.imageUrl}`;
  },
};
