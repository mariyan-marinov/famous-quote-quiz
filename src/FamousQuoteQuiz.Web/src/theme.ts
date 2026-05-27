import { createTheme } from '@mui/material/styles';

const theme = createTheme({
  palette: {
    primary: { main: '#333333' },
    secondary: { main: '#E91E8C' },
    success: { main: '#4CAF50' },
    error: { main: '#E91E63' },
  },
  typography: {
    fontFamily: 'Inter, system-ui, Avenir, Helvetica, Arial, sans-serif',
  },
});

export default theme;
