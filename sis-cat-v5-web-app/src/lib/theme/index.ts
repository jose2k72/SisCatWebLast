import { createTheme } from '@mui/material/styles';

const theme = createTheme({
  palette: {
    primary: {
      main: 'rgb(6, 32, 96)', // Azul oscuro
      light: 'rgb(46, 60, 71)', // Azul más claro
      dark: 'rgb(4, 22, 66)', // Azul más oscuro
      contrastText: 'rgb(245, 245, 245)', // Blanco humo
    },
    secondary: {
      main: 'rgb(107, 224, 215)', // Turquesa
      light: 'rgb(137, 234, 227)', // Turquesa más claro
      dark: 'rgb(86, 179, 172)', // Turquesa más oscuro
      contrastText: 'rgb(6, 32, 96)', // Azul oscuro
    },
    background: {
      default: 'rgb(250, 250, 250)', // Gris muy claro
      paper: 'rgb(255, 255, 255)', // Blanco
    },
    text: {
      primary: 'rgb(6, 32, 96)', // Azul oscuro
      secondary: 'rgb(86, 179, 172)', // Turquesa oscuro
    },
  },
  components: {
    MuiButton: {
      styleOverrides: {
        root: {
          borderRadius: 8,
          textTransform: 'none',
          fontWeight: 'bold',
          boxShadow: 'none',
          transition: 'all 0.3s ease',
          '&:hover': {
            boxShadow: '0 4px 12px rgba(0, 0, 0, 0.2)',
            transform: 'translateY(-1px)',
          },
        },
        containedPrimary: {
          background: 'linear-gradient(135deg, rgb(6, 32, 96) 0%, rgb(4, 22, 66) 100%)',
          color: 'white',
          fontWeight: 'bold',
          textShadow: '1px 1px 2px rgba(0, 0, 0, 0.3)',
          boxShadow: '0 4px 15px rgba(6, 32, 96, 0.3)',
          '&:hover': {
            background: 'linear-gradient(135deg, rgb(46, 60, 71) 0%, rgba(255, 255, 255, 0.2) 100%)',
            color: 'white',
            boxShadow: '0 6px 20px rgba(6, 32, 96, 0.4)',
            transform: 'translateY(-2px)',
          },
        },
        containedSecondary: {
          background: 'linear-gradient(135deg, rgb(86, 179, 172) 0%, rgb(107, 224, 215) 100%)',
          color: 'rgb(6, 32, 96)',
          fontWeight: 'bold',
          textShadow: '1px 1px 2px rgba(6, 32, 96, 0.3)',
          boxShadow: '0 4px 15px rgba(86, 179, 172, 0.3)',
          '&:hover': {
            background: 'linear-gradient(135deg, rgb(137, 234, 227) 0%, rgba(255, 255, 255, 0.3) 100%)',
            color: 'rgb(6, 32, 96)',
            boxShadow: '0 6px 20px rgba(107, 224, 215, 0.4)',
            transform: 'translateY(-2px)',
          },
        },
      },
    },
    MuiAppBar: {
      styleOverrides: {
        root: {
          backgroundColor: 'rgb(107, 224, 215)', // Fondo turquesa para AppBar
          color: 'rgb(6, 32, 96)', // Texto azul oscuro para AppBar
          boxShadow: 'none',
          borderBottom: '1px solid rgba(6, 32, 96, 0.12)',
        },
      },
    },
    MuiToolbar: {
      styleOverrides: {
        root: {
          justifyContent: 'space-between',
        },
      },
    },
    MuiCard: {
      styleOverrides: {
        root: {
          backgroundColor: 'rgb(255, 255, 255)',
          borderRadius: 12,
          boxShadow: '0 4px 12px rgba(0, 0, 0, 0.05)',
          transition: 'all 0.3s ease',
          '&:hover': {
            transform: 'translateY(-2px)',
            boxShadow: '0 8px 25px rgba(0, 0, 0, 0.1)',
          },
        },
      },
    },
    MuiTextField: {
      styleOverrides: {
        root: {
          '& .MuiOutlinedInput-root': {
            '& fieldset': {
              borderColor: 'rgba(6, 32, 96, 0.2)',
            },
            '&:hover fieldset': {
              borderColor: 'rgba(6, 32, 96, 0.4)',
            },
            '&.Mui-focused fieldset': {
              borderColor: 'rgb(107, 224, 215)',
            },
          },
        },
      },
    },
    MuiPaper: {
      styleOverrides: {
        root: {
          backgroundColor: 'rgb(255, 255, 255)',
          transition: 'all 0.3s ease',
          '&.MuiPaper-elevation1': {
            boxShadow: '0 2px 4px rgba(0, 0, 0, 0.1)',
          },
          '&.MuiPaper-elevation2': {
            boxShadow: '0 4px 8px rgba(0, 0, 0, 0.12)',
          },
          '&.MuiPaper-elevation3': {
            boxShadow: '0 6px 12px rgba(0, 0, 0, 0.15)',
          },
          '&.MuiPaper-elevation4': {
            boxShadow: '0 8px 16px rgba(0, 0, 0, 0.18)',
          },
        },
      },
    },
  },
  typography: {
    fontFamily: '-apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, Helvetica, Arial, sans-serif, "Apple Color Emoji", "Segoe UI Emoji", "Segoe UI Symbol"',
    h1: {
      fontWeight: 700,
    },
    h5: {
      fontWeight: 600,
    },
  },
});

export default theme;