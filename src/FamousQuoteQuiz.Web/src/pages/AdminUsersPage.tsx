import { useState, useEffect, useMemo } from 'react';
import {
  Box,
  Typography,
  TextField,
  Button,
  IconButton,
  Chip,
  CircularProgress,
  DialogActions,
  Select,
  MenuItem,
  FormControl,
  Stack,
} from '@mui/material';
import EditIcon from '@mui/icons-material/Edit';
import DeleteIcon from '@mui/icons-material/Delete';
import ToggleOnIcon from '@mui/icons-material/ToggleOn';
import ToggleOffIcon from '@mui/icons-material/ToggleOff';
import { useToast } from '../components/Toast';
import { userApi, CreateUserRequest, UpdateUserRequest } from '../services/userApi';
import { User } from '../types';
import DataTable, { Column } from '../components/DataTable';
import Modal from '../components/Modal';
import { useUser } from '../context/UserContext';
import { containerSx, titleSx, actionsBarSx, searchFieldSx } from './AdminUsersPage.styles';

export default function AdminUsersPage() {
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
  const [loading, setLoading] = useState(true);
  const [search, setSearch] = useState('');
  const [filterActive, setFilterActive] = useState<string>('all');
  const [showModal, setShowModal] = useState(false);
  const [editingUser, setEditingUser] = useState<User | null>(null);
  const [formData, setFormData] = useState({ username: '', email: '' });

  const fetchUsers = async () => {
    setLoading(true);
    try {
      const result = await userApi.getAll();
      setUsers(result.items);
    } catch (err) {
      showToast(err instanceof Error ? err.message : 'Failed to load users');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchUsers();
  }, []);

  const filteredUsers = useMemo(() => {
    return users.filter((user) => {
      const matchesSearch =
        user.username.toLowerCase().includes(search.toLowerCase()) ||
        user.email.toLowerCase().includes(search.toLowerCase());
      const matchesFilter =
        filterActive === 'all' ||
        (filterActive === 'active' && user.isActive) ||
        (filterActive === 'inactive' && !user.isActive);
      return matchesSearch && matchesFilter;
    });
  }, [users, search, filterActive]);

  const openCreate = () => {
    setEditingUser(null);
    setFormData({ username: '', email: '' });
    setShowModal(true);
  };

  const openEdit = (user: User) => {
    setEditingUser(user);
    setFormData({ username: user.username, email: user.email });
    setShowModal(true);
  };

  const handleSubmit = async () => {
    try {
      if (editingUser) {
        const update: UpdateUserRequest = {
          username: formData.username,
          email: formData.email,
        };
        await userApi.update(editingUser.id, update);
        showToast('User updated', 'success');
      } else {
        const create: CreateUserRequest = {
          username: formData.username,
          email: formData.email,
          createdBy: currentUser?.username || 'system',
        };
        await userApi.create(create);
        showToast('User created', 'success');
      }
      setShowModal(false);
      fetchUsers();
    } catch (err) {
      showToast(err instanceof Error ? err.message : 'Operation failed');
    }
  };

  const handleToggleActive = async (user: User) => {
    try {
      await userApi.update(user.id, { isActive: !user.isActive });
      showToast(`User ${user.isActive ? 'disabled' : 'enabled'}`, 'success');
      fetchUsers();
    } catch (err) {
      showToast(err instanceof Error ? err.message : 'Failed to update user');
    }
  };

  const handleDelete = async (user: User) => {
    if (!window.confirm(`Delete user "${user.username}"? This cannot be undone.`)) return;
    try {
      await userApi.delete(user.id);
      showToast('User deleted', 'success');
      fetchUsers();
    } catch (err) {
      showToast(err instanceof Error ? err.message : 'Failed to delete user');
    }
  };

  const columns: Column<User>[] = [
    { key: 'username', label: 'Username' },
    { key: 'email', label: 'Email' },
    {
      key: 'isActive',
      label: 'Status',
      render: (user: User) => (
        <Chip
          label={user.isActive ? 'Active' : 'Inactive'}
          size="small"
          sx={{
            backgroundColor: user.isActive ? '#e8f5e9' : '#fce4ec',
            color: user.isActive ? '#2e7d32' : '#c62828',
            fontWeight: 600,
          }}
        />
      ),
    },
    { key: 'createdBy', label: 'Created By' },
    {
      key: 'createdAt',
      label: 'Created',
      render: (user: User) => new Date(user.createdAt).toLocaleString(),
    },
    {
      key: 'actions',
      label: 'Actions',
      sortable: false,
      render: (user: User) => (
        <Stack direction="row" spacing={0.5}>
          <IconButton size="small" onClick={() => openEdit(user)} title="Edit">
            <EditIcon fontSize="small" />
          </IconButton>
          <IconButton
            size="small"
            onClick={() => handleToggleActive(user)}
            title={user.isActive ? 'Disable' : 'Enable'}
            sx={{
              color: user.isActive ? '#2e7d32' : '#c62828',
            }}
          >
            {user.isActive ? <ToggleOffIcon fontSize="small" /> : <ToggleOnIcon fontSize="small" />}
          </IconButton>
          <IconButton size="small" color="error" onClick={() => handleDelete(user)} title="Delete">
            <DeleteIcon fontSize="small" />
          </IconButton>
        </Stack>
      ),
    },
  ];

  if (loading) {
    return (
      <Box sx={containerSx}>
        <Box sx={{ display: 'flex', justifyContent: 'center', py: 6 }}>
          <CircularProgress color="secondary" />
        </Box>
      </Box>
    );
  }

  return (
    <Box sx={containerSx}>
      <Typography sx={titleSx}>User Management</Typography>
      <Box sx={actionsBarSx}>
        <TextField
          size="small"
          placeholder="Search by username or email..."
          value={search}
          onChange={(e) => setSearch(e.target.value)}
          sx={searchFieldSx}
        />
        <FormControl size="small">
          <Select
            value={filterActive}
            onChange={(e) => setFilterActive(e.target.value)}
            sx={{ minWidth: 120 }}
          >
            <MenuItem value="all">All</MenuItem>
            <MenuItem value="active">Active</MenuItem>
            <MenuItem value="inactive">Inactive</MenuItem>
          </Select>
        </FormControl>
        <Button variant="contained" color="secondary" onClick={openCreate}>
          + New User
        </Button>
      </Box>
      <DataTable columns={columns} data={filteredUsers} keyField="id" />

      {showModal && (
        <Modal
          title={editingUser ? 'Edit User' : 'Create User'}
          onClose={() => setShowModal(false)}
        >
          <Stack spacing={2.5} sx={{ mt: 1 }}>
            <TextField
              label="Username"
              fullWidth
              size="small"
              value={formData.username}
              onChange={(e) => setFormData({ ...formData, username: e.target.value })}
            />
            <TextField
              label="Email"
              fullWidth
              size="small"
              type="email"
              value={formData.email}
              onChange={(e) => setFormData({ ...formData, email: e.target.value })}
            />
          </Stack>
          <DialogActions sx={{ mt: 3, px: 0 }}>
            <Button onClick={() => setShowModal(false)}>Cancel</Button>
            <Button variant="contained" color="secondary" onClick={handleSubmit}>
              {editingUser ? 'Update' : 'Create'}
            </Button>
          </DialogActions>
        </Modal>
      )}
    </Box>
  );
}
