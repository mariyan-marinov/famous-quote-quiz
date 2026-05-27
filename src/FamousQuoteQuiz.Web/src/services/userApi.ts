import { api } from './api';
import { User, UserGameAnswer, PagedResult } from '../types';

export interface CreateUserRequest {
  username: string;
  email: string;
  createdBy: string;
}

export interface UpdateUserRequest {
  username?: string;
  email?: string;
  isActive?: boolean;
}

export const userApi = {
  getAll: (page = 1, pageSize = 10, search?: string, sortBy?: string, sortDir?: string) =>
    api.get<PagedResult<User>>(`/users?page=${page}&pageSize=${pageSize}${search ? `&search=${search}` : ''}${sortBy ? `&sortBy=${sortBy}&sortDir=${sortDir || 'desc'}` : ''}`),

  getById: (id: string) => api.get<User>(`/users/${id}`),

  create: (data: CreateUserRequest) => api.post<User>('/users', data, crypto.randomUUID()),

  update: (id: string, data: UpdateUserRequest) => api.put<User>(`/users/${id}`, data),

  delete: (id: string) => api.delete(`/users/${id}`),

  getAnswers: (userId: string) =>
    api.get<PagedResult<UserGameAnswer>>(`/game/history/${userId}?pageSize=100`).then(r => r.items),
};
