
const API_BASE = '/api';

// Allow dynamic header injection (e.g., X-User-Role)
let getExtraHeaders: (() => Record<string, string> | undefined) | undefined;
export function setApiExtraHeaders(fn: (() => Record<string, string> | undefined) | undefined) {
  getExtraHeaders = fn;
}

async function request<T>(url: string, options?: RequestInit): Promise<T> {
  const { headers, ...rest } = options || {};
  const extraHeaders = getExtraHeaders ? getExtraHeaders() : undefined;
  const response = await fetch(`${API_BASE}${url}`, {
    ...rest,
    headers: {
      'Content-Type': 'application/json',
      ...(extraHeaders || {}),
      ...(headers as Record<string, string>),
    },
  });

  if (!response.ok) {
    const error = await response.json().catch(() => ({ detail: 'Unknown error' }));
    throw new Error(error.detail || `HTTP ${response.status}`);
  }

  return response.json();
}

export const api = {
  get: <T>(url: string) => request<T>(url),
  post: <T>(url: string, body: unknown, idempotencyKey?: string) =>
    request<T>(url, {
      method: 'POST',
      body: JSON.stringify(body),
      headers: idempotencyKey ? { 'Idempotency-Key': idempotencyKey } : undefined,
    }),
  put: <T>(url: string, body: unknown) =>
    request<T>(url, { method: 'PUT', body: JSON.stringify(body) }),
  delete: (url: string) => request(url, { method: 'DELETE' }),
};
