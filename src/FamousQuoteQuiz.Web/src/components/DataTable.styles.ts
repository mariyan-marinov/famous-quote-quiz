import { SxProps, Theme } from '@mui/material';

export const tableContainerSx: SxProps<Theme> = {
  borderRadius: 3,
  boxShadow: '0 2px 12px rgba(0, 0, 0, 0.08)',
};

export const tableHeadCellSx: SxProps<Theme> = {
  fontWeight: 700,
  fontSize: '0.85rem',
  color: '#555',
  textTransform: 'uppercase',
  letterSpacing: '0.5px',
  background: '#f8f8f8',
};

export const tableCellSx: SxProps<Theme> = {
  fontSize: '0.9rem',
  color: '#444',
};

export const emptyRowSx: SxProps<Theme> = {
  textAlign: 'center',
  padding: '2rem',
  color: '#888',
};
