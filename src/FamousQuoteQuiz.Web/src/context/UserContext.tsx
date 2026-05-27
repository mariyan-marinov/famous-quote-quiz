import { createContext, useContext, useState, useEffect, ReactNode } from 'react';
import { User } from '../types';
import { userApi } from '../services/userApi';

interface UserContextType {
  currentUser: User | null;
  selectUser: (user: User) => void;
  clearUser: () => void;
  isLoading: boolean;
}

const UserContext = createContext<UserContextType | undefined>(undefined);

const STORAGE_KEY = 'famousQuoteQuiz_userId';

export function UserProvider({ children }: { children: ReactNode }) {
  const [currentUser, setCurrentUser] = useState<User | null>(null);
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    const storedId = localStorage.getItem(STORAGE_KEY);
    if (storedId) {
      userApi.getById(storedId)
        .then((user) => setCurrentUser(user))
        .catch(() => {
          localStorage.removeItem(STORAGE_KEY);
        })
        .finally(() => setIsLoading(false));
    } else {
      setIsLoading(false);
    }
  }, []);

  const selectUser = (user: User) => {
    setCurrentUser(user);
    localStorage.setItem(STORAGE_KEY, user.id);
  };

  const clearUser = () => {
    setCurrentUser(null);
    localStorage.removeItem(STORAGE_KEY);
  };

  return (
    <UserContext.Provider value={{ currentUser, selectUser, clearUser, isLoading }}>
      {children}
    </UserContext.Provider>
  );
}

export function useUser() {
  const context = useContext(UserContext);
  if (!context) {
    throw new Error('useUser must be used within a UserProvider');
  }
  return context;
}
