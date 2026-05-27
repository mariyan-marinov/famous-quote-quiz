import { SxProps, Theme } from '@mui/material';

export const containerSx: SxProps<Theme> = {
  py: 4,
  maxWidth: '600px',
};

export const headerSx: SxProps<Theme> = {
  textAlign: 'center',
  mb: 3,
  fontWeight: 600,
};

export const listSx: SxProps<Theme> = {
  bgcolor: '#fff',
  borderRadius: 2,
  boxShadow: '0 2px 8px rgba(0,0,0,0.1)',
  mb: 3,
};

export const createBtnSx: SxProps<Theme> = {
  display: 'block',
  mx: 'auto',
};
