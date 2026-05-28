import { useState, useEffect, useMemo } from 'react';
import {
  Box,
  Typography,
  TextField,
  Button,
  IconButton,
  CircularProgress,
  DialogActions,
  Stack,
} from '@mui/material';
import EditIcon from '@mui/icons-material/Edit';
import DeleteIcon from '@mui/icons-material/Delete';
import { useToast } from '../components/Toast';
import { quoteApi, CreateQuoteRequest, UpdateQuoteRequest } from '../services/quoteApi';
import { Quote } from '../types';
import DataTable, { Column } from '../components/DataTable';
import Modal from '../components/Modal';
import { useUser } from '../context/UserContext';
import { containerSx, titleSx, actionsBarSx, searchFieldSx } from './AdminQuotesPage.styles';

export default function AdminQuotesPage() {
  const { showToast } = useToast();
  const { currentUser } = useUser();
  if (!currentUser || currentUser.role !== 'Admin') {
    return (
      <Box sx={{ p: 4 }}>
        <Typography variant="h5" color="error">Admin access required.</Typography>
      </Box>
    );
  }
  const [quotes, setQuotes] = useState<Quote[]>([]);
  const [loading, setLoading] = useState(true);
  const [search, setSearch] = useState('');
  const [showModal, setShowModal] = useState(false);
  const [editingQuote, setEditingQuote] = useState<Quote | null>(null);
  const [formData, setFormData] = useState({ text: '', author: '' });

  const fetchQuotes = async () => {
    setLoading(true);
    try {
      const result = await quoteApi.getAll();
      setQuotes(result.items);
    } catch (err) {
      showToast(err instanceof Error ? err.message : 'Failed to load quotes');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchQuotes();
  }, []);

  const filteredQuotes = useMemo(() => {
    return quotes.filter(
      (q) =>
        q.text.toLowerCase().includes(search.toLowerCase()) ||
        q.author.toLowerCase().includes(search.toLowerCase())
    );
  }, [quotes, search]);

  const openCreate = () => {
    setEditingQuote(null);
    setFormData({ text: '', author: '' });
    setShowModal(true);
  };

  const openEdit = (quote: Quote) => {
    setEditingQuote(quote);
    setFormData({ text: quote.text, author: quote.author });
    setShowModal(true);
  };

  const handleSubmit = async () => {
    try {
      if (editingQuote) {
        const update: UpdateQuoteRequest = {
          text: formData.text,
          author: formData.author,
        };
        await quoteApi.update(editingQuote.id, update);
        showToast('Quote updated', 'success');
      } else {
        const create: CreateQuoteRequest = {
          text: formData.text,
          author: formData.author,
          createdBy: currentUser?.username || 'system',
        };
        await quoteApi.create(create);
        showToast('Quote created', 'success');
      }
      setShowModal(false);
      fetchQuotes();
    } catch (err) {
      showToast(err instanceof Error ? err.message : 'Operation failed');
    }
  };

  const handleDelete = async (quote: Quote) => {
    if (!window.confirm(`Delete quote by "${quote.author}"? This cannot be undone.`)) return;
    try {
      await quoteApi.delete(quote.id);
      showToast('Quote deleted', 'success');
      fetchQuotes();
    } catch (err) {
      showToast(err instanceof Error ? err.message : 'Failed to delete quote');
    }
  };

  const columns: Column<Quote>[] = [
    {
      key: 'text',
      label: 'Quote',
      render: (q: Quote) => (
        <span title={q.text}>
          {q.text.length > 60 ? q.text.substring(0, 60) + '...' : q.text}
        </span>
      ),
    },
    { key: 'author', label: 'Author' },
    { key: 'createdBy', label: 'Created By' },
    {
      key: 'createdAt',
      label: 'Created',
      render: (q: Quote) => new Date(q.createdAt).toLocaleString(),
    },
    {
      key: 'actions',
      label: 'Actions',
      sortable: false,
      render: (q: Quote) => (
        <Stack direction="row" spacing={0.5}>
          <IconButton size="small" onClick={() => openEdit(q)} title="Edit">
            <EditIcon fontSize="small" />
          </IconButton>
          <IconButton size="small" color="error" onClick={() => handleDelete(q)} title="Delete">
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
      <Typography sx={titleSx}>Quote Management</Typography>
      <Box sx={actionsBarSx}>
        <TextField
          size="small"
          placeholder="Search by text or author..."
          value={search}
          onChange={(e) => setSearch(e.target.value)}
          sx={searchFieldSx}
        />
        <Button variant="contained" color="secondary" onClick={openCreate}>
          + New Quote
        </Button>
      </Box>
      <DataTable columns={columns} data={filteredQuotes} keyField="id" />

      {showModal && (
        <Modal
          title={editingQuote ? 'Edit Quote' : 'Create Quote'}
          onClose={() => setShowModal(false)}
        >
          <Stack spacing={2.5} sx={{ mt: 1 }}>
            <TextField
              label="Quote Text"
              fullWidth
              size="small"
              multiline
              minRows={3}
              value={formData.text}
              onChange={(e) => setFormData({ ...formData, text: e.target.value })}
            />
            <TextField
              label="Author"
              fullWidth
              size="small"
              value={formData.author}
              onChange={(e) => setFormData({ ...formData, author: e.target.value })}
            />
          </Stack>
          <DialogActions sx={{ mt: 3, px: 0 }}>
            <Button onClick={() => setShowModal(false)}>Cancel</Button>
            <Button variant="contained" color="secondary" onClick={handleSubmit}>
              {editingQuote ? 'Update' : 'Create'}
            </Button>
          </DialogActions>
        </Modal>
      )}
    </Box>
  );
}
