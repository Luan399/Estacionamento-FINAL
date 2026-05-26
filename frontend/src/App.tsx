import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom';
import { AuthProvider } from './context/AuthContext';
import { ProtectedRoute } from './components/Auth/ProtectedRoute';
import LoginPage from './pages/LoginPage';
import DashboardPage from './pages/DashboardPage';
import VagasPage from './pages/VagasPage';
import VeiculosPage from './pages/VeiculosPage';
import MovimentacoesPage from './pages/MovimentacoesPage';
import UsuariosPage from './pages/UsuariosPage';
import './styles/common.css';
import './styles/crud.css';

export default function App() {
  return (
    <AuthProvider>
      <BrowserRouter>
        <Routes>
          <Route path="/login" element={<LoginPage />} />

          <Route
            path="/dashboard"
            element={
              <ProtectedRoute>
                <DashboardPage />
              </ProtectedRoute>
            }
          />

          <Route
            path="/vagas"
            element={
              <ProtectedRoute>
                <VagasPage />
              </ProtectedRoute>
            }
          />

          <Route
            path="/veiculos"
            element={
              <ProtectedRoute>
                <VeiculosPage />
              </ProtectedRoute>
            }
          />

          <Route
            path="/movimentacoes"
            element={
              <ProtectedRoute>
                <MovimentacoesPage />
              </ProtectedRoute>
            }
          />

          <Route
            path="/usuarios"
            element={
              <ProtectedRoute>
                <UsuariosPage />
              </ProtectedRoute>
            }
          />

          <Route path="/" element={<Navigate to="/dashboard" replace />} />

          <Route
            path="*"
            element={
              <div style={{ textAlign: 'center', paddingTop: '2rem' }}>
                <h1>Página não encontrada</h1>
                <a href="/dashboard" className="btn btn-primary">
                  Voltar para Dashboard
                </a>
              </div>
            }
          />
        </Routes>
      </BrowserRouter>
    </AuthProvider>
  );
}
