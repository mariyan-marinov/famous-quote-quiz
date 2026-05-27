import { createContext, useContext, useState, useEffect, ReactNode } from 'react';
import { GameMode } from '../types';

interface GameModeContextType {
  mode: GameMode;
  setMode: (mode: GameMode) => void;
}

const GameModeContext = createContext<GameModeContextType | undefined>(undefined);

const STORAGE_KEY = 'famousQuoteQuiz_gameMode';

export function GameModeProvider({ children }: { children: ReactNode }) {
  const [mode, setModeState] = useState<GameMode>(() => {
    const stored = localStorage.getItem(STORAGE_KEY);
    return stored !== null ? Number(stored) : GameMode.Binary;
  });

  const setMode = (newMode: GameMode) => {
    setModeState(newMode);
    localStorage.setItem(STORAGE_KEY, String(newMode));
  };

  useEffect(() => {
    localStorage.setItem(STORAGE_KEY, String(mode));
  }, [mode]);

  return (
    <GameModeContext.Provider value={{ mode, setMode }}>
      {children}
    </GameModeContext.Provider>
  );
}

export function useGameMode() {
  const context = useContext(GameModeContext);
  if (!context) {
    throw new Error('useGameMode must be used within a GameModeProvider');
  }
  return context;
}
