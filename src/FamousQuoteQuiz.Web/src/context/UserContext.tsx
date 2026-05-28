import { createContext, useContext, useState, useEffect, ReactNode } from 'react';
import { User } from '../types';
import { userApi } from '../services/userApi';
import { setApiExtraHeaders } from '../services/api';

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
    // Set up header injection for all API calls
    setApiExtraHeaders(() => {
      if (currentUser?.role) {
        return { 'X-User-Role': currentUser.role };
      }
      return undefined;
    });
  }, [currentUser]);


  useEffect(() => {
    const storedId = localStorage.getItem(STORAGE_KEY);
    if (storedId) {
      userApi.getById(storedId)
        .then((user) => {
          // Normalize role: backend sends 0/1, frontend expects 'User'/'Admin'
          let normalizedRole: 'Admin' | 'User';
          if (user.role === 1 || user.role === 'Admin') normalizedRole = 'Admin';
          else normalizedRole = 'User';
          setCurrentUser({ ...user, role: normalizedRole });
        })
        .catch(() => {
          localStorage.removeItem(STORAGE_KEY);
        })
        .finally(() => setIsLoading(false));
    } else {
      setIsLoading(false);
    }
  }, []);


  const selectUser = (user: User) => {
    // Normalize role on manual selection too
    let normalizedRole: 'Admin' | 'User';
    if (user.role === 1 || user.role === 'Admin') normalizedRole = 'Admin';
    else normalizedRole = 'User';
    setCurrentUser({ ...user, role: normalizedRole });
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
