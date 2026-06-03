import { useState, useEffect } from 'react';
import type { VagaDTO } from '../../types';
import vagasService from '../../services/vagasService';
import { VagaForm } from './VagaForm';

export const VagasList = () => {
  const [vagas, setVagas] = useState<VagaDTO[]>([]);
  const [loading, setLoading] = useState(true);
  const [showForm, setShowForm] = useState(false);
  const [editingId, setEditingId] = useState<number | undefined>(undefined);
  const [searchTerm, setSearchTerm] = useState('');

  useEffect(() => {
    loadVagas();
  }, []);

  const loadVagas = async () => {
    try {
      const data = await vagasService.getAll();
      setVagas(data);
    } catch (error) {
      console.error('Erro ao carregar vagas:', error);
      alert('Erro ao carregar vagas');
    } finally {
      setLoading(false);
    }
  };

  const handleEdit = (id: number) => {
    setEditingId(id);
    setShowForm(true);
  };

  const handleDelete = async (id: number) => {
    if (!confirm('Tem certeza que deseja deletar esta vaga?')) return;

    try {
      await vagasService.delete(id);
      setVagas(vagas.filter((v) => v.id !== id));
    } catch (error) {
      console.error('Erro ao deletar vaga:', error);
      alert('Erro ao deletar vaga');
    }
  };

  const handleFormSuccess = () => {
    setShowForm(false);
    setEditingId(undefined);
    loadVagas();
  };

  const filteredVagas = vagas.filter((vaga) =>
    vaga.numero.toString().includes(searchTerm)
  );

  if (loading) {
    return (
      <div className="loading-container">
        <div className="spinner"></div>
        <p>Carregando vagas...</p>
      </div>
    );
  }

  return (
    <section className="crud-container">
      <h2>Gerenciamento de Vagas</h2>

      {showForm ? (
        <VagaForm
          vagaId={editingId}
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
              + Nova Vaga
            </button>

            <input
              type="text"
              placeholder="Buscar por número..."
              value={searchTerm}
              onChange={(e) => setSearchTerm(e.target.value)}
              aria-label="Buscar vagas por número"
              className="search-input"
            />
          </div>

          <div className="table-responsive">
            <table role="table" aria-label="Lista de vagas de estacionamento">
              <thead>
                <tr>
                  <th scope="col">Número</th>
                  <th scope="col">Andar</th>
                  <th scope="col">Status</th>
                  <th scope="col">Observação</th>
                  <th scope="col">Ações</th>
                </tr>
              </thead>
              <tbody>
                {filteredVagas.length > 0 ? (
                  filteredVagas.map((vaga) => (
                    <tr key={vaga.id}>
                      <td>{vaga.numero}</td>
                      <td>{vaga.andar}</td>
                      <td>
                        <span
                          className={`status-badge ${
                            vaga.status === 'Disponível' ? 'status-disponivel'
                            : vaga.status === 'Ocupada' ? 'status-ocupada'
                            : 'status-manutencao'
                          }`}
                        >
                          {vaga.status === 'Disponível'
                            ? '✓ Disponível'
                            : vaga.status === 'Ocupada'
                              ? '✗ Ocupada'
                              : '⚙️ Manutenção'}
                        </span>
                      </td>
                      <td>{vaga.observacao || '-'}</td>
                      <td className="actions-cell">
                        <button
                          onClick={() => handleEdit(vaga.id)}
                          className="btn btn-secondary btn-small"
                          aria-label={`Editar vaga ${vaga.numero}`}
                        >
                          ✏️ Editar
                        </button>
                        <button
                          onClick={() => handleDelete(vaga.id)}
                          className="btn btn-danger btn-small"
                          aria-label={`Deletar vaga ${vaga.numero}`}
                        >
                          🗑️ Deletar
                        </button>
                      </td>
                    </tr>
                  ))
                ) : (
                  <tr>
                    <td colSpan={5} style={{ textAlign: 'center' }}>
                      Nenhuma vaga encontrada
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
