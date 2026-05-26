// ============================================================================
// ARQUIVO: context/AuthContext.tsx - Contexto de Autenticação Global
// ============================================================================
// Gerencia o estado de autenticação em toda a aplicação
// Disponibiliza token JWT e informações do usuário através do React Context

import { createContext, useContext, useState, useEffect } from 'react';
import type { AuthContextType } from '../types';
import type { ReactNode } from 'react';
import authService from '../services/authService';

/**
 * Criação do contexto de autenticação
 * undefined é o valor padrão até que o AuthProvider seja renderizado
 */
export const AuthContext = createContext<AuthContextType | undefined>(undefined);

/**
 * Provider do contexto de autenticação
 * Envolve a aplicação e fornece estado de autenticação para todos os componentes
 */
export const AuthProvider = ({ children }: { children: ReactNode }) => {
  const [isAuthenticated, setIsAuthenticated] = useState(false);
  const [user, setUser] = useState<string | null>(null);
  const [loading, setLoading] = useState(true);

  /**
   * Ao carregar o componente, verifica se existe token salvo
   * Se houver, significa que o usuário já estava autenticado
   */
  useEffect(() => {
    const token = localStorage.getItem('authToken');
    const storedUser = localStorage.getItem('user');

    if (token && storedUser) {
      setIsAuthenticated(true);
      setUser(storedUser);
    }

    setLoading(false);
  }, []);

  /**
   * Salva dados de autenticação no localStorage
   * localStorage mantém dados mesmo após fechar/reabrir o navegador
   */
  const login = (token: string, userName: string) => {
    localStorage.setItem('authToken', token);
    localStorage.setItem('user', userName);
    setIsAuthenticated(true);
    setUser(userName);
  };

  /**
   * Remove dados de autenticação
   */
  const logout = () => {
    authService.logout();
    setIsAuthenticated(false);
    setUser(null);
  };

  return (
    <AuthContext.Provider value={{ isAuthenticated, user, loading, login, logout }}>
      {children}
    </AuthContext.Provider>
  );
};

/**
 * Hook customizado para acessar contexto de autenticação
 * Uso: const { isAuthenticated, user, login, logout } = useAuth();
 */
export const useAuth = () => {
  const context = useContext(AuthContext);

  if (context === undefined) {
    throw new Error('useAuth deve ser usado dentro de um AuthProvider');
  }

  return context;
};
