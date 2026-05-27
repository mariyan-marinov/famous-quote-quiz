import { BrowserRouter, Routes, Route } from 'react-router-dom';
import { Box } from '@mui/material';
import { GameModeProvider } from './context/GameModeContext';
import { UserProvider } from './context/UserContext';
import { ToastProvider } from './components/Toast';
import Header from './components/Header';
import MainPage from './pages/MainPage';
import SettingsPage from './pages/SettingsPage';
import UserSelectPage from './pages/UserSelectPage';
import AdminUsersPage from './pages/AdminUsersPage';
import AdminQuotesPage from './pages/AdminQuotesPage';
import AdminAchievementsPage from './pages/AdminAchievementsPage';

function App() {
  return (
    <BrowserRouter>
      <UserProvider>
        <GameModeProvider>
          <ToastProvider>
            <Box sx={{ minHeight: '100vh', display: 'flex', flexDirection: 'column', background: '#f5f5f5' }}>
              <Header />
              <Routes>
                <Route path="/" element={<MainPage />} />
                <Route path="/select-user" element={<UserSelectPage />} />
                <Route path="/settings" element={<SettingsPage />} />
                <Route path="/admin/users" element={<AdminUsersPage />} />
                <Route path="/admin/quotes" element={<AdminQuotesPage />} />
                <Route path="/admin/achievements" element={<AdminAchievementsPage />} />
              </Routes>
            </Box>
          </ToastProvider>
        </GameModeProvider>
      </UserProvider>
    </BrowserRouter>
  );
}

export default App;
