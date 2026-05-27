import { api } from './api';
import { GameQuestion, SubmitAnswerRequest, GameAnswerResult, GameMode, PagedResult, UserGameAnswer } from '../types';

export const gameApi = {
  getNextQuestion: (userId: string, mode: GameMode) =>
    api.get<GameQuestion>(`/game/question?userId=${userId}&mode=${mode}`),

  submitAnswer: (request: SubmitAnswerRequest, idempotencyKey: string) =>
    api.post<GameAnswerResult>('/game/answer', request, idempotencyKey),

  getHistory: (userId: string, page = 1, pageSize = 10) =>
    api.get<PagedResult<UserGameAnswer>>(`/game/history/${userId}?page=${page}&pageSize=${pageSize}`),
};
