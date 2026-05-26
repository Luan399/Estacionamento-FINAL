// ============================================================================
// ARQUIVO: components/Movimentacoes/MovimentacaoForm.tsx - Registrar Entrada/Saída
// ============================================================================
// CRUD: Registrar movimentação de entrada ou saída de veículos

import { useState, useEffect } from 'react';
import type { MovimentacaoCreateDTO, VagaDTO, VeiculoDTO } from '../../types';
import movimentacoesService from '../../services/movimentacoesService';
import vagasService from '../../services/vagasService';
import veiculosService from '../../services/veiculosService';

interface MovimentacaoFormProps {
  onSuccess: () => void;
  onCancel: () => void;
}

interface FormErrors {
  vagaId?: string;
  veiculoId?: string;
}

export const MovimentacaoForm = ({
  onSuccess,
  onCancel,
}: MovimentacaoFormProps) => {
  const [formData, setFormData] = useState<MovimentacaoCreateDTO>({
    vagaId: 0,
    veiculoId: 0,
    valor: 0,
  });
  const [errors, setErrors] = useState<FormErrors>({});
  const [loading, setLoading] = useState(false);
  const [vagas, setVagas] = useState<VagaDTO[]>([]);
  const [veiculos, setVeiculos] = useState<VeiculoDTO[]>([]);
  const [loadingData, setLoadingData] = useState(true);

  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      const [vagasData, veiculosData] = await Promise.all([
        vagasService.getAll(),
        veiculosService.getAll(),
      ]);
      setVagas(vagasData);
      setVeiculos(veiculosData);
    } catch (error) {
      console.error('Erro ao carregar dados:', error);
    } finally {
      setLoadingData(false);
    }
  };

  const validateForm = (): boolean => {
    const newErrors: FormErrors = {};

    if (!formData.vagaId) {
      newErrors.vagaId = 'Selecione uma vaga';
    }

    if (!formData.veiculoId) {
      newErrors.veiculoId = 'Selecione um veículo';
    }

    setErrors(newErrors);
    return Object.keys(newErrors).length === 0;
  };

  const handleSubmit = async (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault();

    if (!validateForm()) return;

    setLoading(true);
    try {
      await movimentacoesService.create(formData);
      onSuccess();
    } catch (error) {
      console.error('Erro ao registrar movimentação:', error);
      alert('Erro ao registrar movimentação. Tente novamente.');
    } finally {
      setLoading(false);
    }
  };

  if (loadingData) {
    return <div className="loading-container"><div className="spinner"></div></div>;
  }

  return (
    <section className="form-container">
      <h2>Registrar Movimentação</h2>

      <form onSubmit={handleSubmit} noValidate>
        <fieldset>
          <legend className="sr-only">Formulário de movimentação</legend>

          <div className="form-group">
            <label htmlFor="tipo">
              Tipo de Movimentação <span className="required">*</span>
            </label>
            <select
              id="veiculoId"
              value={formData.veiculoId}
              onChange={(e) =>
                setFormData({
                  ...formData,
                  veiculoId: parseInt(e.target.value),
                })
              }
              required
              aria-invalid={!!errors.veiculoId}
              aria-describedby={errors.veiculoId ? 'veiculoId-error' : undefined}
              className={errors.veiculoId ? 'input-error' : ''}
            >
              <option value="">-- Selecione um veículo --</option>
              {veiculos.map((v) => (
                <option key={v.id} value={v.id}>
                  {v.placa} - {v.marca} {v.modelo}
                </option>
              ))}
            </select>
            {errors.veiculoId && (
              <span
                id="veiculoId-error"
                className="error-message"
                role="alert"
              >
                {errors.veiculoId}
              </span>
            )}
          </div>

          <div className="form-group">
            <label htmlFor="vagaId">
              Vaga <span className="required">*</span>
            </label>
            <select
              id="vagaId"
              value={formData.vagaId}
              onChange={(e) =>
                setFormData({
                  ...formData,
                  vagaId: parseInt(e.target.value),
                })
              }
              required
              aria-invalid={!!errors.vagaId}
              aria-describedby={errors.vagaId ? 'vagaId-error' : undefined}
              className={errors.vagaId ? 'input-error' : ''}
            >
              <option value="">-- Selecione uma vaga --</option>
              {vagas.map((v) => (
                <option key={v.id} value={v.id}>
                  {v.numero} - Andar {v.andar} ({v.status})
                </option>
              ))}
            </select>
            {errors.vagaId && (
              <span
                id="vagaId-error"
                className="error-message"
                role="alert"
              >
                {errors.vagaId}
              </span>
            )}
          </div>
        </fieldset>

        <div className="form-actions">
          <button type="submit" disabled={loading} className="btn btn-primary">
            {loading ? 'Registrando...' : 'Registrar Movimentação'}
          </button>
          <button
            type="button"
            onClick={onCancel}
            className="btn btn-secondary"
            disabled={loading}
          >
            Cancelar
          </button>
        </div>
      </form>
    </section>
  );
};
