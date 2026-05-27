import { api } from './api';
import { Quote, PagedResult } from '../types';

export interface CreateQuoteRequest {
  text: string;
  author: string;
  createdBy: string;
}

export interface UpdateQuoteRequest {
  text?: string;
  author?: string;
}

export const quoteApi = {
  getAll: (page = 1, pageSize = 10, search?: string, sortBy?: string, sortDir?: string) =>
    api.get<PagedResult<Quote>>(`/quotes?page=${page}&pageSize=${pageSize}${search ? `&search=${search}` : ''}${sortBy ? `&sortBy=${sortBy}&sortDir=${sortDir || 'desc'}` : ''}`),

  getById: (id: string) => api.get<Quote>(`/quotes/${id}`),

  create: (data: CreateQuoteRequest) => api.post<Quote>('/quotes', data, crypto.randomUUID()),

  update: (id: string, data: UpdateQuoteRequest) => api.put<Quote>(`/quotes/${id}`, data),

  delete: (id: string) => api.delete(`/quotes/${id}`),
};
