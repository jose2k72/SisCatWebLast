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
          '&:hover': {
            boxShadow: '0 4px 8px rgba(0, 0, 0, 0.1)',
          },
        },
        containedPrimary: {
          backgroundColor: 'rgb(107, 224, 215)', // Botones turquesa
          color: 'rgb(6, 32, 96)', // Texto azul oscuro en botones turquesa
          '&:hover': {
            backgroundColor: 'rgb(86, 179, 172)', // Turquesa más oscuro en hover
          },
        },
        containedSecondary: {
          backgroundColor: 'rgb(6, 32, 96)', // Botones azul oscuro
          color: 'rgb(245, 245, 245)', // Texto blanco humo en botones azul oscuro
          '&:hover': {
            backgroundColor: 'rgb(4, 22, 66)', // Azul más oscuro en hover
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
          backgroundColor: 'rgb(255, 255, 255)', // Fondo blanco para tarjetas
          borderRadius: 12,
          boxShadow: '0 4px 12px rgba(0, 0, 0, 0.05)',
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
          backgroundColor: 'rgb(255, 255, 255)', // Fondo blanco para componentes Paper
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