// ============================================================================
// ARQUIVO: main.tsx - Ponto de Entrada da Aplicação
// ============================================================================
// Renderiza a aplicação React no DOM

import React from 'react';
import ReactDOM from 'react-dom/client';
import App from './App.tsx';
import './styles/common.css';

ReactDOM.createRoot(document.getElementById('root')!).render(
  <React.StrictMode>
    <App />
  </React.StrictMode>
);
