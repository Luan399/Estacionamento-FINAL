// ============================================================================
// ARQUIVO: components/Movimentacoes/CheckoutDialog.tsx - Marcar Saída
// ============================================================================
// Diálogo para registrar saída do veículo

import { useState } from 'react';
import type { MovimentacaoDTO } from '../../types';

interface CheckoutDialogProps {
  movimentacao: MovimentacaoDTO;
  onConfirm: (valor?: number, observacoes?: string) => Promise<void>;
  onCancel: () => void;
}

export const CheckoutDialog = ({
  movimentacao,
  onConfirm,
  onCancel,
}: CheckoutDialogProps) => {
  const [valor, setValor] = useState<number>(movimentacao.valor || 0);
  const [observacoes, setObservacoes] = useState<string>(movimentacao.observacoes || '');
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string>('');

  const handleSubmit = async (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    setLoading(true);
    setError('');

    try {
      await onConfirm(valor, observacoes);
    } catch (err) {
      setError('Erro ao marcar saída. Tente novamente.');
      console.error('Erro ao marcar saída:', err);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="modal-overlay">
      <div className="modal-content">
        <h3>Marcar Saída do Veículo</h3>

        <div className="modal-info">
          <p>
            <strong>Placa:</strong> {movimentacao.veiculoId}
          </p>
          <p>
            <strong>Vaga:</strong> {movimentacao.vagaId}
          </p>
          <p>
            <strong>Entrada:</strong>{' '}
            {new Date(movimentacao.dataEntrada).toLocaleString('pt-BR')}
          </p>
        </div>

        {error && <div className="alert alert-danger">{error}</div>}

        <form onSubmit={handleSubmit} noValidate>
          <div className="form-group">
            <label htmlFor="valor">
              Valor da Estadia (R$)
            </label>
            <input
              id="valor"
              type="text"
              inputMode="decimal"
              placeholder="0.00"
              value={valor}
              onChange={(e) => {
                const numValue = parseFloat(e.target.value.replace(',', '.')) || 0;
                setValor(numValue);
              }}
              disabled={loading}
              className="form-input"
            />
          </div>

          <div className="form-group">
            <label htmlFor="observacoes">
              Observações (opcional)
            </label>
            <textarea
              id="observacoes"
              value={observacoes}
              onChange={(e) => setObservacoes(e.target.value)}
              disabled={loading}
              rows={3}
              className="form-input"
            />
          </div>

          <div className="modal-actions">
            <button
              type="submit"
              disabled={loading}
              className="btn btn-primary"
            >
              {loading ? 'Processando...' : 'Confirmar Saída'}
            </button>
            <button
              type="button"
              onClick={onCancel}
              disabled={loading}
              className="btn btn-secondary"
            >
              Cancelar
            </button>
          </div>
        </form>
      </div>
    </div>
  );
};
