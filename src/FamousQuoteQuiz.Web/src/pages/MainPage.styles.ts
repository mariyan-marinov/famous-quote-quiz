import { SxProps, Theme } from '@mui/material';

export const pageContainerSx: SxProps<Theme> = {
  flex: 1,
  py: 4,
  px: 2,
  maxWidth: '800px',
  mx: 'auto',
  width: '100%',
};

export const loadingContainerSx: SxProps<Theme> = {
  display: 'flex',
  justifyContent: 'center',
  alignItems: 'center',
  py: 6,
};

export const errorContainerSx: SxProps<Theme> = {
  textAlign: 'center',
  py: 4,
  color: '#c62828',
};

export const binarySuggestedSx: SxProps<Theme> = {
  textAlign: 'center',
  fontSize: '1.4rem',
  fontWeight: 600,
  color: '#333',
  mb: 2,
};

export const binaryContainerSx: SxProps<Theme> = {
  display: 'flex',
  gap: 2,
  justifyContent: 'center',
  mt: 3,
};

export const mcContainerSx: SxProps<Theme> = {
  display: 'flex',
  flexDirection: 'column',
  gap: 1.5,
  mt: 3,
};

export const mcOptionSx: SxProps<Theme> = {
  background: '#555',
  color: '#fff',
  padding: '1rem 1.5rem',
  borderRadius: '10px',
  fontSize: '1.05rem',
  fontWeight: 500,
  textAlign: 'left',
  textTransform: 'none',
  justifyContent: 'flex-start',
  boxShadow: '0 2px 8px rgba(0, 0, 0, 0.15)',
  '&:hover': {
    background: '#444',
    transform: 'translateX(4px)',
    boxShadow: '0 4px 12px rgba(0, 0, 0, 0.25)',
  },
};

export const nextButtonSx: SxProps<Theme> = {
  display: 'block',
  mx: 'auto',
  mt: 3,
  px: 6,
  py: 1.5,
  background: 'linear-gradient(135deg, #667eea, #764ba2)',
  borderRadius: '12px',
  fontSize: '1.05rem',
  fontWeight: 600,
  textTransform: 'none',
  boxShadow: '0 4px 12px rgba(102, 126, 234, 0.4)',
  '&:hover': {
    background: 'linear-gradient(135deg, #5a6fd6, #6a4392)',
    transform: 'translateY(-2px)',
    boxShadow: '0 6px 16px rgba(102, 126, 234, 0.5)',
  },
};

export const yesButtonSx: SxProps<Theme> = {
  flex: 1,
  maxWidth: 160,
  py: 1.5,
  px: 4,
  borderRadius: '12px',
  fontSize: '1.1rem',
  fontWeight: 700,
  textTransform: 'uppercase',
  letterSpacing: '1px',
  boxShadow: '0 4px 12px rgba(76, 175, 80, 0.4)',
  '&:hover': {
    transform: 'translateY(-2px)',
    boxShadow: '0 6px 16px rgba(76, 175, 80, 0.5)',
  },
};

export const noButtonSx: SxProps<Theme> = {
  flex: 1,
  maxWidth: 160,
  py: 1.5,
  px: 4,
  borderRadius: '12px',
  fontSize: '1.1rem',
  fontWeight: 700,
  textTransform: 'uppercase',
  letterSpacing: '1px',
  boxShadow: '0 4px 12px rgba(233, 30, 99, 0.4)',
  '&:hover': {
    transform: 'translateY(-2px)',
    boxShadow: '0 6px 16px rgba(233, 30, 99, 0.5)',
  },
};
