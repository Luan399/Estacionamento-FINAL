// ============================================================================
// ARQUIVO: components/Auth/ProtectedRoute.tsx - Rota Protegida
// ============================================================================
// Verifica autenticação antes de renderizar componente
// Se não autenticado, redireciona para login

import { Navigate } from 'react-router-dom';
import { useAuth } from '../../context/AuthContext';

interface ProtectedRouteProps {
  children: React.ReactNode;
}

export const ProtectedRoute = ({ children }: ProtectedRouteProps) => {
  const { isAuthenticated, loading } = useAuth();

  // Enquanto carrega a verificação de autenticação
  if (loading) {
    return (
      <div className="loading-container">
        <div className="spinner"></div>
        <p>Carregando...</p>
      </div>
    );
  }

  // Se não autenticado, redireciona para login
  if (!isAuthenticated) {
    return <Navigate to="/login" replace />;
  }

  // Se autenticado, renderiza o componente
  return <>{children}</>;
};
