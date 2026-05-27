import { SxProps, Theme } from '@mui/material';

export const containerSx: SxProps<Theme> = {
  py: 4,
  px: 2,
  maxWidth: '800px',
  mx: 'auto',
};

export const titleSx: SxProps<Theme> = {
  fontSize: '1.8rem',
  fontWeight: 700,
  color: '#333',
  mb: 4,
  textAlign: 'center',
};

export const groupCardSx: SxProps<Theme> = {
  borderRadius: 4,
  p: 4,
  boxShadow: '0 2px 12px rgba(0, 0, 0, 0.08)',
};

export const optionButtonSx = (isActive: boolean): SxProps<Theme> => ({
  flex: 1,
  minWidth: 200,
  p: 2.5,
  border: `3px solid ${isActive ? '#e91e8c' : '#e0e0e0'}`,
  borderRadius: 3,
  backgroundColor: isActive ? '#fef0f7' : '#fff',
  boxShadow: isActive ? '0 4px 12px rgba(233, 30, 140, 0.2)' : 'none',
  textTransform: 'none',
  textAlign: 'center',
  display: 'flex',
  flexDirection: 'column',
  '&:hover': {
    borderColor: '#e91e8c',
    backgroundColor: '#fef0f7',
  },
});
