// ============================================================================
// ARQUIVO: hooks/useAuth.ts - Hook Customizado de Autenticação
// ============================================================================
// Fornece acesso fácil ao contexto de autenticação

import { useContext } from 'react';
import { AuthContext } from '../context/AuthContext';

/**
 * Hook para acessar contexto de autenticação
 * Sintaxe melhorada em relação a useContext direto
 */
export const useAuthHook = () => {
  const context = useContext(AuthContext);

  if (!context) {
    throw new Error('useAuthHook deve estar dentro de AuthProvider');
  }

  return context;
};
