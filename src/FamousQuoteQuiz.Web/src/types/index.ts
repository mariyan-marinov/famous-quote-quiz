export interface User {
  id: string;
  username: string;
  email: string;
  isActive: boolean;
  createdAt: string;
  updatedAt: string;
  createdBy: string;
  role: 'Admin' | 'User';
}

export interface Quote {
  id: string;
  text: string;
  author: string;
  createdAt: string;
  updatedAt: string;
  createdBy: string;
}

export enum GameMode {
  Binary = 0,
  MultipleChoice = 1,
}

export interface GameQuestion {
  quoteId: string;
  quoteText: string;
  options: string[];
  mode: GameMode;
}

export interface SubmitAnswerRequest {
  userId: string;
  quoteId: string;
  selectedAnswer: string;
  mode: GameMode;
  suggestedAuthor?: string;
}

export interface GameAnswerResult {
  isCorrect: boolean;
  correctAnswer: string;
  message: string;
}

export interface UserGameAnswer {
  id: string;
  quoteId: string;
  quoteText: string;
  selectedAnswer: string;
  correctAnswer: string;
  isCorrect: boolean;
  answeredAt: string;
  mode: GameMode;
}

export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
}
