import { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import {
  Container,
  Typography,
  List,
  ListItemButton,
  ListItemText,
  ListItemAvatar,
  Avatar,
  Button,
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  TextField,
  CircularProgress,
  Box,
} from '@mui/material';
import PersonIcon from '@mui/icons-material/Person';
import { useUser } from '../context/UserContext';
import { userApi } from '../services/userApi';
import { User } from '../types';
import { containerSx, headerSx, listSx, createBtnSx } from './UserSelectPage.styles';

export default function UserSelectPage() {
  const navigate = useNavigate();
  const { selectUser } = useUser();
  const [users, setUsers] = useState<User[]>([]);
  const [loading, setLoading] = useState(true);
  const [dialogOpen, setDialogOpen] = useState(false);
  const [username, setUsername] = useState('');
  const [email, setEmail] = useState('');
  const [creating, setCreating] = useState(false);

  useEffect(() => {
    userApi.getAll(1, 50)
      .then((result) => setUsers(result.items.filter((u) => u.isActive)))
      .catch(() => setUsers([]))
      .finally(() => setLoading(false));
  }, []);

  const handleSelect = (user: User) => {
    selectUser(user);
    navigate('/');
  };

  const handleCreate = async () => {
    if (!username.trim() || !email.trim()) return;
    setCreating(true);
    try {
      const newUser = await userApi.create({ username: username.trim(), email: email.trim(), createdBy: 'self-registration' });
      selectUser(newUser);
      navigate('/');
    } catch {
      setCreating(false);
    }
  };

  if (loading) {
    return (
      <Container sx={containerSx}>
        <Box sx={{ display: 'flex', justifyContent: 'center', py: 6 }}>
          <CircularProgress color="secondary" />
        </Box>
      </Container>
    );
  }

  return (
    <Container sx={containerSx}>
      <Typography variant="h5" sx={headerSx}>
        Select Your Profile
      </Typography>

      <List sx={listSx}>
        {users.map((user) => (
          <ListItemButton key={user.id} onClick={() => handleSelect(user)}>
            <ListItemAvatar>
              <Avatar>
                <PersonIcon />
              </Avatar>
            </ListItemAvatar>
            <ListItemText primary={user.username} secondary={user.email} />
          </ListItemButton>
        ))}
        {users.length === 0 && (
          <Typography sx={{ textAlign: 'center', py: 2, color: '#999' }}>
            No users found. Create one below.
          </Typography>
        )}
      </List>

      <Button variant="outlined" color="secondary" sx={createBtnSx} onClick={() => setDialogOpen(true)}>
        Create New Profile
      </Button>

      <Dialog open={dialogOpen} onClose={() => setDialogOpen(false)}>
        <DialogTitle>Create New Profile</DialogTitle>
        <DialogContent>
          <TextField
            autoFocus
            margin="dense"
            label="Username"
            fullWidth
            value={username}
            onChange={(e) => setUsername(e.target.value)}
          />
          <TextField
            margin="dense"
            label="Email"
            type="email"
            fullWidth
            value={email}
            onChange={(e) => setEmail(e.target.value)}
          />
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setDialogOpen(false)}>Cancel</Button>
          <Button onClick={handleCreate} disabled={creating || !username.trim() || !email.trim()}>
            {creating ? 'Creating...' : 'Create & Select'}
          </Button>
        </DialogActions>
      </Dialog>
    </Container>
  );
}
