// ============================================================================
// ARQUIVO: components/Common/Sidebar.tsx - Barra Lateral de Navegação
// ============================================================================
// Menu de navegação entre as diferentes áreas do sistema

import { Link } from 'react-router-dom';

export const Sidebar = () => {
  return (
    <aside className="sidebar" role="navigation" aria-label="Menu lateral">
      <nav className="sidebar-nav">
        <ul className="nav-list">
          <li>
            <Link to="/dashboard" className="nav-link">
              📊 Dashboard
            </Link>
          </li>
          <li>
            <Link to="/vagas" className="nav-link">
              🅿️ Vagas
            </Link>
          </li>
          <li>
            <Link to="/veiculos" className="nav-link">
              🚗 Veículos
            </Link>
          </li>
          <li>
            <Link to="/movimentacoes" className="nav-link">
              📍 Movimentações
            </Link>
          </li>
          <li>
            <Link to="/usuarios" className="nav-link">
              👥 Usuários
            </Link>
          </li>
        </ul>
      </nav>
    </aside>
  );
};
