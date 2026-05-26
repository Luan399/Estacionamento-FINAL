// ============================================================================
// ARQUIVO: pages/DashboardPage.tsx - Página Inicial do Dashboard
// ============================================================================
// Página privada com informações resumidas

import { Header } from '../components/Common/Header';
import { Sidebar } from '../components/Common/Sidebar';
import '../styles/common.css';

export default function DashboardPage() {
  return (
    <div className="page-container">
      <Sidebar />
      <div className="page-wrapper">
        <Header />
        <main className="page-content">
          <section className="dashboard-section">
            <h2>Dashboard - Bem-vindo ao Sistema</h2>

            <div className="dashboard-grid">
              <article className="dashboard-card">
                <h3>🅿️ Vagas</h3>
                <p>Gerencie as vagas de estacionamento</p>
                <a href="/vagas" className="btn btn-primary btn-small">
                  Acessar
                </a>
              </article>

              <article className="dashboard-card">
                <h3>🚗 Veículos</h3>
                <p>Cadastre e gerencie veículos</p>
                <a href="/veiculos" className="btn btn-primary btn-small">
                  Acessar
                </a>
              </article>

              <article className="dashboard-card">
                <h3>📍 Movimentações</h3>
                <p>Registre entradas e saídas</p>
                <a href="/movimentacoes" className="btn btn-primary btn-small">
                  Acessar
                </a>
              </article>

              <article className="dashboard-card">
                <h3>👥 Usuários</h3>
                <p>Gerencie usuários do sistema</p>
                <a href="/usuarios" className="btn btn-primary btn-small">
                  Acessar
                </a>
              </article>
            </div>
          </section>
        </main>
      </div>
    </div>
  );
}
