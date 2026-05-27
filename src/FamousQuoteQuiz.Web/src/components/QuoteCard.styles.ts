import { SxProps, Theme } from '@mui/material';

export const quoteCardSx: SxProps<Theme> = {
  background: 'linear-gradient(135deg, #ff1493, #e91e8c)',
  borderRadius: '20px',
  padding: '2rem 1.5rem',
  margin: '1.5rem 0',
  boxShadow: '0 8px 24px rgba(233, 30, 140, 0.3)',
  transition: 'transform 0.2s',
};

export const quoteTextSx: SxProps<Theme> = {
  color: '#fff',
  fontSize: '1.3rem',
  fontStyle: 'italic',
  textAlign: 'center',
  lineHeight: 1.6,
  fontWeight: 500,
};
