import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import { RouterProvider, createRouter } from '@tanstack/react-router'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { ThemeProvider } from '@mui/material/styles';
import { NuqsAdapter } from 'nuqs/adapters/react'
import { routeTree } from './routeTree.gen.ts'
import theme from './lib/theme';
import CssBaseline from '@mui/material/CssBaseline';
import { getBasePath } from './lib/utils/path-utils.ts';
import { ToastContainer } from "react-toastify"
import { AuthProvider } from '@/lib/contexts/auth-context'
import 'react-toastify/dist/ReactToastify.css'

const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      retry: 1,
      refetchOnWindowFocus: false,
    }
  }
});

const basePath = getBasePath();
console.log('main basepath', basePath);

const router = createRouter({
   routeTree,
   basepath: basePath,
   context: {
       queryClient,
   },
   defaultPreload: 'intent',
   // Since we're using React Query, we don't want loader calls to ever be stale
   // This will ensure that the loader is always called when the route is preloaded or visited
   defaultPreloadStaleTime: 0,
});

declare module '@tanstack/react-router' {
   interface Register {
       router: typeof router;
   }
}

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <ThemeProvider theme={theme}>
      <QueryClientProvider client={queryClient}>
        <AuthProvider>
          <CssBaseline />
          <NuqsAdapter>
            <RouterProvider router={router} />
          </NuqsAdapter>
          <ToastContainer
            position="top-right"
            autoClose={5000}
            hideProgressBar={false}
            newestOnTop={false}
            closeOnClick
            rtl={false}
            pauseOnFocusLoss
            draggable
            pauseOnHover
            theme="colored"
          />
        </AuthProvider>
      </QueryClientProvider>
    </ThemeProvider>
  </StrictMode>,
)
