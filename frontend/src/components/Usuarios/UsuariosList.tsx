// ============================================================================
// ARQUIVO: components/Usuarios/UsuariosList.tsx - Lista de Usuários
// ============================================================================
// CRUD: Listar, editar e deletar usuários

import { useState, useEffect } from 'react';
import type { UsuarioDTO } from '../../types';
import usuariosService from '../../services/usuariosService';
import { UsuarioForm } from './UsuarioForm';

export const UsuariosList = () => {
  const [usuarios, setUsuarios] = useState<UsuarioDTO[]>([]);
  const [loading, setLoading] = useState(true);
  const [showForm, setShowForm] = useState(false);
  const [editingId, setEditingId] = useState<number | undefined>(undefined);
  const [searchTerm, setSearchTerm] = useState('');

  useEffect(() => {
    loadUsuarios();
  }, []);

  const loadUsuarios = async () => {
    try {
      const data = await usuariosService.getAll();
      setUsuarios(data);
    } catch (error) {
      console.error('Erro ao carregar usuários:', error);
      alert('Erro ao carregar usuários');
    } finally {
      setLoading(false);
    }
  };

  const handleEdit = (id: number) => {
    setEditingId(id);
    setShowForm(true);
  };

  const handleDelete = async (id: number) => {
    if (!confirm('Tem certeza que deseja deletar este usuário?')) return;

    try {
      await usuariosService.delete(id);
      setUsuarios(usuarios.filter((u) => u.id !== id));
    } catch (error) {
      console.error('Erro ao deletar usuário:', error);
      alert('Erro ao deletar usuário');
    }
  };

  const handleFormSuccess = () => {
    setShowForm(false);
    setEditingId(undefined);
    loadUsuarios();
  };

  const filteredUsuarios = usuarios.filter((usuario) =>
    usuario.login.toLowerCase().includes(searchTerm.toLowerCase()) ||
    usuario.nome.toLowerCase().includes(searchTerm.toLowerCase())
  );

  if (loading) {
    return (
      <div className="loading-container">
        <div className="spinner"></div>
        <p>Carregando usuários...</p>
      </div>
    );
  }

  return (
    <section className="crud-container">
      <h2>Gerenciamento de Usuários</h2>

      {showForm ? (
        <UsuarioForm
          usuarioId={editingId}
          onSuccess={handleFormSuccess}
          onCancel={() => {
            setShowForm(false);
            setEditingId(undefined);
          }}
        />
      ) : (
        <>
          <div className="crud-actions">
            <button
              onClick={() => {
                setEditingId(undefined);
                setShowForm(true);
              }}
              className="btn btn-primary"
            >
              + Novo Usuário
            </button>

            <input
              type="text"
              placeholder="Buscar por login ou nome..."
              value={searchTerm}
              onChange={(e) => setSearchTerm(e.target.value)}
              aria-label="Buscar usuários"
              className="search-input"
            />
          </div>

          <div className="table-responsive">
            <table role="table" aria-label="Lista de usuários">
              <thead>
                <tr>
                  <th scope="col">Login</th>
                  <th scope="col">Nome</th>
                  <th scope="col">Email</th>
                  <th scope="col">Ações</th>
                </tr>
              </thead>
              <tbody>
                {filteredUsuarios.length > 0 ? (
                  filteredUsuarios.map((usuario) => (
                    <tr key={usuario.id}>
                      <td>
                        <strong>{usuario.login}</strong>
                      </td>
                      <td>{usuario.nome}</td>
                      <td>{usuario.email || '-'}</td>
                      <td className="actions-cell">
                        <button
                          onClick={() => handleEdit(usuario.id)}
                          className="btn btn-secondary btn-small"
                          aria-label={`Editar usuário ${usuario.login}`}
                        >
                          ✏️ Editar
                        </button>
                        <button
                          onClick={() => handleDelete(usuario.id)}
                          className="btn btn-danger btn-small"
                          aria-label={`Deletar usuário ${usuario.login}`}
                        >
                          🗑️ Deletar
                        </button>
                      </td>
                    </tr>
                  ))
                ) : (
                  <tr>
                    <td colSpan={4} style={{ textAlign: 'center' }}>
                      Nenhum usuário encontrado
                    </td>
                  </tr>
                )}
              </tbody>
            </table>
          </div>
        </>
      )}
    </section>
  );
};
