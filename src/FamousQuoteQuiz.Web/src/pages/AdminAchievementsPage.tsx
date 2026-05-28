import { useState, useEffect, useMemo } from 'react';
import {
  Box,
  Typography,
  CircularProgress,
  Chip,
  Select,
  MenuItem,
  FormControl,
  InputLabel,
  Stack,
} from '@mui/material';

import { useToast } from '../components/Toast';
import { userApi } from '../services/userApi';
import { User, UserGameAnswer, GameMode } from '../types';
import DataTable, { Column } from '../components/DataTable';
import { useUser } from '../context/UserContext';
import { containerSx, titleSx, actionsBarSx, filterBarSx, emptyStateSx } from './AdminAchievementsPage.styles';

export default function AdminAchievementsPage() {
  const { showToast } = useToast();
  const { currentUser } = useUser();
  if (!currentUser || currentUser.role !== 'Admin') {
    return (
      <Box sx={{ p: 4 }}>
        <Typography variant="h5" color="error">Admin access required.</Typography>
      </Box>
    );
  }
  const [users, setUsers] = useState<User[]>([]);
  const [selectedUserId, setSelectedUserId] = useState<string>('');
  const [answers, setAnswers] = useState<UserGameAnswer[]>([]);
  const [loading, setLoading] = useState(false);
  const [filterResult, setFilterResult] = useState<string>('all');
  const [filterMode, setFilterMode] = useState<string>('all');

  useEffect(() => {
    userApi.getAll().then((result) => setUsers(result.items)).catch(() => showToast('Failed to load users'));
  }, []);

  useEffect(() => {
    if (!selectedUserId) {
      setAnswers([]);
      return;
    }
    setLoading(true);
    userApi
      .getAnswers(selectedUserId)
      .then(setAnswers)
      .catch(() => showToast('Failed to load answers'))
      .finally(() => setLoading(false));
  }, [selectedUserId]);

  const filteredAnswers = useMemo(() => {
    return answers.filter((a) => {
      const matchResult =
        filterResult === 'all' ||
        (filterResult === 'correct' && a.isCorrect) ||
        (filterResult === 'incorrect' && !a.isCorrect);
      const matchMode =
        filterMode === 'all' ||
        (filterMode === 'binary' && a.mode === GameMode.Binary) ||
        (filterMode === 'multiple' && a.mode === GameMode.MultipleChoice);
      return matchResult && matchMode;
    });
  }, [answers, filterResult, filterMode]);

  const columns: Column<UserGameAnswer>[] = [
    {
      key: 'quoteText',
      label: 'Quote',
      render: (a: UserGameAnswer) => (
        <span title={a.quoteText}>
          {a.quoteText.length > 50 ? a.quoteText.substring(0, 50) + '...' : a.quoteText}
        </span>
      ),
    },
    { key: 'selectedAnswer', label: 'Their Answer' },
    { key: 'correctAnswer', label: 'Correct Answer' },
    {
      key: 'isCorrect',
      label: 'Result',
      render: (a: UserGameAnswer) => (
        <Chip
          label={a.isCorrect ? '✓' : '✗'}
          size="small"
          sx={{
            backgroundColor: a.isCorrect ? '#e8f5e9' : '#fce4ec',
            color: a.isCorrect ? '#2e7d32' : '#c62828',
            fontWeight: 600,
          }}
        />
      ),
    },
    {
      key: 'mode',
      label: 'Mode',
      render: (a: UserGameAnswer) => (
        <Chip
          label={a.mode === GameMode.Binary ? 'Binary' : 'Multiple Choice'}
          size="small"
          sx={{ backgroundColor: '#e3f2fd', color: '#1565c0', fontWeight: 600 }}
        />
      ),
    },
    {
      key: 'answeredAt',
      label: 'Date',
      render: (a: UserGameAnswer) => new Date(a.answeredAt).toLocaleString(),
    },
  ];

  return (
    <Box sx={containerSx}>
      <Typography sx={titleSx}>User Achievements</Typography>

      <Box sx={actionsBarSx}>
        <FormControl size="small" sx={{ minWidth: 200 }}>
          <InputLabel>Select a user</InputLabel>
          <Select
            value={selectedUserId}
            label="Select a user"
            onChange={(e) => setSelectedUserId(e.target.value)}
          >
            <MenuItem value="">
              <em>None</em>
            </MenuItem>
            {users.map((u) => (
              <MenuItem key={u.id} value={u.id}>
                {u.username}
              </MenuItem>
            ))}
          </Select>
        </FormControl>
      </Box>

      {selectedUserId && (
        <Stack direction="row" sx={filterBarSx}>
          <FormControl size="small" sx={{ minWidth: 140 }}>
            <Select
              value={filterResult}
              onChange={(e) => setFilterResult(e.target.value)}
            >
              <MenuItem value="all">All Results</MenuItem>
              <MenuItem value="correct">Correct Only</MenuItem>
              <MenuItem value="incorrect">Incorrect Only</MenuItem>
            </Select>
          </FormControl>
          <FormControl size="small" sx={{ minWidth: 160 }}>
            <Select
              value={filterMode}
              onChange={(e) => setFilterMode(e.target.value)}
            >
              <MenuItem value="all">All Modes</MenuItem>
              <MenuItem value="binary">Binary</MenuItem>
              <MenuItem value="multiple">Multiple Choice</MenuItem>
            </Select>
          </FormControl>
        </Stack>
      )}

      {loading ? (
        <Box sx={{ display: 'flex', justifyContent: 'center', py: 6 }}>
          <CircularProgress color="secondary" />
        </Box>
      ) : selectedUserId ? (
        <DataTable
          columns={columns}
          data={filteredAnswers}
          keyField="id"
        />
      ) : (
        <Typography sx={emptyStateSx}>
          Select a user to view their game history.
        </Typography>
      )}
    </Box>
  );
}
