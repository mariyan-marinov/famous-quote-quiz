import { SxProps, Theme } from '@mui/material';

export const containerSx: SxProps<Theme> = {
  py: 3,
  px: 2,
  maxWidth: '100%',
  width: '100%',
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
