// ============================================================================
// ARQUIVO: components/Common/Header.tsx - Cabeçalho da Aplicação
// ============================================================================
// Exibe nome do usuário e botão de logout

import { useAuth } from '../../context/AuthContext';
import { useNavigate } from 'react-router-dom';

export const Header = () => {
  const { user, logout } = useAuth();
  const navigate = useNavigate();

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  return (
    <header className="header" role="banner">
      <div className="header-container">
        <h1 className="header-title">
          <span className="header-icon">🅿️</span>
          Estacionamento
        </h1>

        <nav className="header-nav" aria-label="Navegação principal">
          <span className="user-info">
            Bem-vindo, <strong>{user}</strong>
          </span>
          <button
            onClick={handleLogout}
            className="btn btn-secondary btn-small"
            aria-label="Sair do sistema"
          >
            Sair
          </button>
        </nav>
      </div>
    </header>
  );
};
