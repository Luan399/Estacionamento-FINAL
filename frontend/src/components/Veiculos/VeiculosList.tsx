import { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import type { VeiculoDTO } from '../../types';
import veiculosService from '../../services/veiculosService';
import { VeiculoForm } from './VeiculoForm';

export const VeiculosList = () => {
  const navigate = useNavigate();
  const [veiculos, setVeiculos] = useState<VeiculoDTO[]>([]);
  const [loading, setLoading] = useState(true);
  const [showForm, setShowForm] = useState(false);
  const [editingId, setEditingId] = useState<number | undefined>(undefined);
  const [searchTerm, setSearchTerm] = useState('');

  useEffect(() => {
    loadVeiculos();
  }, []);

  const loadVeiculos = async () => {
    try {
      const data = await veiculosService.getAll();
      setVeiculos(data);
    } catch (error) {
      console.error('Erro ao carregar veículos:', error);
      alert('Erro ao carregar veículos');
    } finally {
      setLoading(false);
    }
  };

  const handleEdit = (id: number) => {
    setEditingId(id);
    setShowForm(true);
  };

  const handleDelete = async (id: number) => {
    if (!confirm('Tem certeza que deseja deletar este veículo?')) return;

    try {
      await veiculosService.delete(id);
      setVeiculos(veiculos.filter((v) => v.id !== id));
    } catch (error) {
      console.error('Erro ao deletar veículo:', error);
      alert('Erro ao deletar veículo');
    }
  };

  const handleFormSuccess = () => {
    navigate('/dashboard');
  };

  const filteredVeiculos = veiculos.filter((veiculo) =>
    veiculo.placa.toLowerCase().includes(searchTerm.toLowerCase()) ||
    veiculo.marca.toLowerCase().includes(searchTerm.toLowerCase()) ||
    veiculo.modelo.toLowerCase().includes(searchTerm.toLowerCase())
  );

  if (loading) {
    return (
      <div className="loading-container">
        <div className="spinner"></div>
        <p>Carregando veículos...</p>
      </div>
    );
  }

  return (
    <section className="crud-container">
      <h2>Gerenciamento de Veículos</h2>

      {showForm ? (
        <VeiculoForm
          veiculoId={editingId}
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
              + Novo Veículo
            </button>

            <input
              type="text"
              placeholder="Buscar por placa, marca ou modelo..."
              value={searchTerm}
              onChange={(e) => setSearchTerm(e.target.value)}
              aria-label="Buscar veículos"
              className="search-input"
            />
          </div>

          <div className="table-responsive">
            <table role="table" aria-label="Lista de veículos">
              <thead>
                <tr>
                  <th scope="col">Placa</th>
                  <th scope="col">Marca</th>
                  <th scope="col">Modelo</th>
                  <th scope="col">Cor</th>
                  <th scope="col">Ações</th>
                </tr>
              </thead>
              <tbody>
                {filteredVeiculos.length > 0 ? (
                  filteredVeiculos.map((veiculo) => (
                    <tr key={veiculo.id}>
                      <td>
                        <strong>{veiculo.placa}</strong>
                      </td>
                      <td>{veiculo.marca}</td>
                      <td>{veiculo.modelo}</td>
                      <td>{veiculo.cor || '-'}</td>
                      <td className="actions-cell">
                        <button
                          onClick={() => handleEdit(veiculo.id)}
                          className="btn btn-secondary btn-small"
                          aria-label={`Editar veículo ${veiculo.placa}`}
                        >
                          ✏️ Editar
                        </button>
                        <button
                          onClick={() => handleDelete(veiculo.id)}
                          className="btn btn-danger btn-small"
                          aria-label={`Deletar veículo ${veiculo.placa}`}
                        >
                          🗑️ Deletar
                        </button>
                      </td>
                    </tr>
                  ))
                ) : (
                  <tr>
                    <td colSpan={5} style={{ textAlign: 'center' }}>
                      Nenhum veículo encontrado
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
