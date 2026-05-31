// ============================================================================
// ARQUIVO: pages/UsuariosPage.tsx - Página de Usuários
// ============================================================================
// Página privada para gerenciamento de usuários com CRUD completo

import { Header } from '../components/Common/Header';
import { Sidebar } from '../components/Common/Sidebar';
import { UsuariosList } from '../components/Usuarios/UsuariosList';
import '../styles/common.css';

export default function UsuariosPage() {
  return (
    <div className="page-container">
      <Sidebar />
      <div className="page-wrapper">
        <Header />
        <main className="page-content">
          <UsuariosList />
        </main>
      </div>
    </div>
  );
}
