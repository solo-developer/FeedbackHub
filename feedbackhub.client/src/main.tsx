import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import 'bootstrap/dist/css/bootstrap.min.css'
import '@fontsource-variable/figtree'
import App from './App.tsx'
import 'bootstrap/dist/js/bootstrap.bundle.min.js'; 
// Last, so it wins over Bootstrap and the component libraries.
import './styles/theme.css';

createRoot(document.getElementById('root')!).render(
  // <StrictMode>
    <App />
  // </StrictMode>,
)
