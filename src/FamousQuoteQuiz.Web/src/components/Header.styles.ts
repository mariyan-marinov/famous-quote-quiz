import { SxProps, Theme } from '@mui/material';

export const appBarSx: SxProps<Theme> = {
  background: '#2d2d2d',
  boxShadow: '0 2px 8px rgba(0, 0, 0, 0.3)',
};

export const toolbarSx: SxProps<Theme> = {
  gap: 0.5,
  minHeight: '56px !important',
  px: 2,
};

export const navLinkSx = (isActive: boolean): SxProps<Theme> => ({
  width: 40,
  height: 40,
  borderRadius: 2,
  color: isActive ? '#fff' : '#aaa',
  backgroundColor: isActive ? '#555' : 'transparent',
  '&:hover': {
    backgroundColor: '#444',
    color: '#fff',
  },
});

export const titleSx: SxProps<Theme> = {
  color: '#fff',
  fontSize: '1.1rem',
  fontWeight: 600,
  marginLeft: 'auto',
};
