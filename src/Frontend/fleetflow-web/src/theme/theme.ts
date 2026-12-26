import { createTheme } from '@mui/material/styles';

const theme = createTheme({
  palette: {
    mode: 'light',

    primary: {
      main: '#2563EB',
      dark: '#1D4ED8',
      light: '#60A5FA',
    },

    secondary: {
      main: '#64748B',
    },

    background: {
      default: '#F4F6FA',
      paper: '#FFFFFF',
    },

    text: {
      primary: '#172B4D',
      secondary: '#64748B',
    },

    success: {
      main: '#16835D',
    },

    warning: {
      main: '#D97706',
    },

    error: {
      main: '#DC2626',
    },
  },

  typography: {
    fontFamily: '"Roboto", "Arial", sans-serif',

    h4: {
      fontWeight: 700,
    },

    h5: {
      fontWeight: 600,
    },

    h6: {
      fontWeight: 600,
    },

    button: {
      textTransform: 'none',
      fontWeight: 500,
    },
  },

  shape: {
    borderRadius: 10,
  },

  components: {
    MuiCard: {
      styleOverrides: {
        root: {
          border: '1px solid #E2E8F0',
          boxShadow: 'none',
        },
      },
    },

    MuiButton: {
      defaultProps: {
        disableElevation: true,
      },
    },
  },
});

export default theme;