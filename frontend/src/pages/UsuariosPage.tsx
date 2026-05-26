// ============================================================================
// ARQUIVO: pages/UsuariosPage.tsx - Página de Usuários (Placeholder)
// ============================================================================
// Página privada para gerenciamento de usuários

import { Header } from '../components/Common/Header';
import { Sidebar } from '../components/Common/Sidebar';
import '../styles/common.css';

export default function UsuariosPage() {
  return (
    <div className="page-container">
      <Sidebar />
      <div className="page-wrapper">
        <Header />
        <main className="page-content">
          <section className="crud-container">
            <h2>Gerenciar Usuários</h2>
            <div className="alert alert-warning">
              ⚠️ Funcionalidade de gerenciamento de usuários em desenvolvimento
            </div>
          </section>
        </main>
      </div>
    </div>
  );
}
