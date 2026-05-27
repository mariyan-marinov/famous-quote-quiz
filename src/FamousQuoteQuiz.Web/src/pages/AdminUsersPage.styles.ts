import { SxProps, Theme } from '@mui/material';

export const containerSx: SxProps<Theme> = {
  py: 3,
  px: 2,
  width: '100%',
  maxWidth: '100%',
};

export const titleSx: SxProps<Theme> = {
  fontSize: '1.6rem',
  fontWeight: 700,
  color: '#333',
  mb: 3,
};

export const actionsBarSx: SxProps<Theme> = {
  display: 'flex',
  gap: 2,
  mb: 3,
  flexWrap: 'wrap',
  alignItems: 'center',
};

export const searchFieldSx: SxProps<Theme> = {
  flex: 1,
  minWidth: 200,
};

export const badgeSuccessSx: SxProps<Theme> = {
  backgroundColor: '#e8f5e9',
  color: '#2e7d32',
  fontWeight: 600,
  fontSize: '0.75rem',
};

export const badgeDangerSx: SxProps<Theme> = {
  backgroundColor: '#fce4ec',
  color: '#c62828',
  fontWeight: 600,
  fontSize: '0.75rem',
};
