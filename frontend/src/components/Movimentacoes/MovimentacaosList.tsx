import { useState, useEffect } from 'react';
import type { MovimentacaoDTO } from '../../types';
import movimentacoesService from '../../services/movimentacoesService';
import { MovimentacaoForm } from './MovimentacaoForm';
import { CheckoutDialog } from './CheckoutDialog';

export const MovimentacaosList = () => {
  const [movimentacoes, setMovimentacoes] = useState<MovimentacaoDTO[]>([]);
  const [loading, setLoading] = useState(true);
  const [showForm, setShowForm] = useState(false);
  const [filterTipo, setFilterTipo] = useState('');
  const [checkoutId, setCheckoutId] = useState<number | null>(null);

  useEffect(() => {
    loadMovimentacoes();
  }, []);

  const loadMovimentacoes = async () => {
    try {
      const data = await movimentacoesService.getAll();
      setMovimentacoes(data.sort((a, b) => {
        return (
          new Date(b.dataEntrada).getTime() - new Date(a.dataEntrada).getTime()
        );
      }));
    } catch (error) {
      console.error('Erro ao carregar movimentações:', error);
      alert('Erro ao carregar movimentações');
    } finally {
      setLoading(false);
    }
  };

  const handleDelete = async (id: number) => {
    if (!confirm('Tem certeza que deseja deletar esta movimentação?')) return;

    try {
      await movimentacoesService.delete(id);
      setMovimentacoes(movimentacoes.filter((m) => m.id !== id));
    } catch (error) {
      console.error('Erro ao deletar movimentação:', error);
      alert('Erro ao deletar movimentação');
    }
  };

  const handleFormSuccess = () => {
    setShowForm(false);
    loadMovimentacoes();
  };

  const handleCheckout = async (valor?: number, observacoes?: string) => {
    if (!checkoutId) return;

    try {
      await movimentacoesService.checkout(checkoutId, valor, observacoes);
      setCheckoutId(null);
      loadMovimentacoes();
      alert('Saída registrada com sucesso!');
    } catch (error) {
      console.error('Erro ao marcar saída:', error);
      alert('Erro ao marcar saída. Tente novamente.');
    }
  };

  const filteredMovimentacoes = filterTipo
    ? movimentacoes.filter((m) => {
        if (filterTipo === 'entrada') return !m.dataSaida;
        if (filterTipo === 'saida') return !!m.dataSaida;
        return true;
      })
    : movimentacoes;

  const formatarData = (data: string) => {
    return new Date(data).toLocaleString('pt-BR');
  };

  if (loading) {
    return (
      <div className="loading-container">
        <div className="spinner"></div>
        <p>Carregando movimentações...</p>
      </div>
    );
  }

  return (
    <section className="crud-container">
      <h2>Histórico de Movimentações</h2>

      {showForm ? (
        <MovimentacaoForm
          onSuccess={handleFormSuccess}
          onCancel={() => setShowForm(false)}
        />
      ) : (
        <>
          <div className="crud-actions">
            <button
              onClick={() => setShowForm(true)}
              className="btn btn-primary"
            >
              + Registrar Movimentação
            </button>

            <select
              value={filterTipo}
              onChange={(e) => setFilterTipo(e.target.value)}
              aria-label="Filtrar por tipo de movimentação"
              className="search-input"
            >
              <option value="">Todos os tipos</option>
              <option value="entrada">Entrada</option>
              <option value="saida">Saída</option>
            </select>
          </div>

          <div className="table-responsive">
            <table role="table" aria-label="Lista de movimentações">
              <thead>
                <tr>
                  <th scope="col">Data/Hora</th>
                  <th scope="col">Tipo</th>
                  <th scope="col">Vaga ID</th>
                  <th scope="col">Veículo</th>
                  <th scope="col">Ações</th>
                </tr>
              </thead>
              <tbody>
                {filteredMovimentacoes.length > 0 ? (
                  filteredMovimentacoes.map((mov) => {
                    const isAtivo = !mov.dataSaida;
                    return (
                      <tr key={mov.id}>
                        <td>{formatarData(mov.dataEntrada)}</td>
                        <td>
                          <span
                            className={`badge ${
                              isAtivo
                                ? 'badge-success'
                                : 'badge-danger'
                            }`}
                          >
                            {isAtivo ? '📍 Entrada' : '📍 Saída'}
                          </span>
                        </td>
                        <td>{mov.vagaId}</td>
                        <td>
                          <strong>{mov.veiculoPlaca ?? mov.veiculoId}</strong>
                          {mov.veiculoModelo && <><br /><small>{mov.veiculoModelo}</small></>}
                        </td>
                        <td className="actions-cell">
                          {isAtivo && (
                            <button
                              onClick={() => setCheckoutId(mov.id)}
                              className="btn btn-success btn-small"
                              aria-label={`Retirar veículo ${mov.id}`}
                            >
                              🚗 Retirar
                            </button>
                          )}
                          <button
                            onClick={() => handleDelete(mov.id)}
                            className="btn btn-danger btn-small"
                            aria-label={`Deletar movimentação ${mov.id}`}
                          >
                            🗑️ Deletar
                          </button>
                        </td>
                      </tr>
                    );
                  })
                ) : (
                  <tr>
                    <td colSpan={5} style={{ textAlign: 'center' }}>
                      Nenhuma movimentação encontrada
                    </td>
                  </tr>
                )}
              </tbody>
            </table>
          </div>
        </>
      )}

      {checkoutId && (
        <CheckoutDialog
          movimentacao={movimentacoes.find((m) => m.id === checkoutId)!}
          onConfirm={handleCheckout}
          onCancel={() => setCheckoutId(null)}
        />
      )}
    </section>
  );
};
