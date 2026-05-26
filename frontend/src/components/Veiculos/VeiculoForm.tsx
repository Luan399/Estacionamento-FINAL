// ============================================================================
// ARQUIVO: components/Veiculos/VeiculoForm.tsx - Formulário de Veículos
// ============================================================================
// CRUD: Criar e Editar veículos com validação de placa

import { useState, useEffect } from 'react';
import type { VeiculoCreateDTO } from '../../types';
import veiculosService from '../../services/veiculosService';

interface VeiculoFormProps {
  veiculoId?: number;
  onSuccess: () => void;
  onCancel: () => void;
}

interface FormErrors {
  placa?: string;
  marca?: string;
  modelo?: string;
  cor?: string;
}

export const VeiculoForm = ({
  veiculoId,
  onSuccess,
  onCancel,
}: VeiculoFormProps) => {
  const [formData, setFormData] = useState<VeiculoCreateDTO>({
    placa: '',
    marca: '',
    modelo: '',
    cor: '',
  });
  const [errors, setErrors] = useState<FormErrors>({});
  const [loading, setLoading] = useState(false);
  const [loadingForm, setLoadingForm] = useState(false);

  useEffect(() => {
    if (veiculoId) {
      loadVeiculo();
    }
  }, [veiculoId]);

  const loadVeiculo = async () => {
    setLoadingForm(true);
    try {
      const veiculo = await veiculosService.getById(veiculoId!);
      setFormData({
        placa: veiculo.placa,
        marca: veiculo.marca,
        modelo: veiculo.modelo,
        cor: veiculo.cor,
      });
    } catch (error) {
      console.error('Erro ao carregar veículo:', error);
    } finally {
      setLoadingForm(false);
    }
  };

  /**
   * Validações:
   * - Placa: formato brasileiro XXX-XXXX ou XXXX-XXX
   * - Marca: obrigatória, máx 50 caracteres
   * - Modelo: obrigatório, máx 50 caracteres
   * - Cor: opcional
   */
  const validateForm = (): boolean => {
    const newErrors: FormErrors = {};
    const placaRegex = /^[A-Z]{3}-\d{4}$|^[A-Z]{3}-\d{2}[A-Z]{2}$/;

    if (!formData.placa.trim()) {
      newErrors.placa = 'Placa é obrigatória';
    } else if (!placaRegex.test(formData.placa.toUpperCase())) {
      newErrors.placa =
        'Placa deve estar no formato: ABC-1234 ou ABC-12CD';
    }

    if (!formData.marca.trim()) {
      newErrors.marca = 'Marca é obrigatória';
    } else if (formData.marca.length > 50) {
      newErrors.marca = 'Marca não pode ter mais de 50 caracteres';
    }

    if (!formData.modelo.trim()) {
      newErrors.modelo = 'Modelo é obrigatório';
    } else if (formData.modelo.length > 50) {
      newErrors.modelo = 'Modelo não pode ter mais de 50 caracteres';
    }

    if (formData.cor && formData.cor.length > 20) {
      newErrors.cor = 'Cor não pode ter mais de 20 caracteres';
    }

    setErrors(newErrors);
    return Object.keys(newErrors).length === 0;
  };

  const handleSubmit = async (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault();

    if (!validateForm()) return;

    setLoading(true);
    try {
      if (veiculoId) {
        await veiculosService.update(veiculoId, formData);
      } else {
        await veiculosService.create(formData);
      }
      onSuccess();
    } catch (error) {
      console.error('Erro ao salvar veículo:', error);
      alert('Erro ao salvar veículo. Tente novamente.');
    } finally {
      setLoading(false);
    }
  };

  if (loadingForm) {
    return <div className="loading-container"><div className="spinner"></div></div>;
  }

  return (
    <section className="form-container">
      <h2>{veiculoId ? 'Editar Veículo' : 'Adicionar Novo Veículo'}</h2>

      <form onSubmit={handleSubmit} noValidate>
        <fieldset>
          <legend className="sr-only">
            {veiculoId ? 'Editar dados do veículo' : 'Adicionar novo veículo'}
          </legend>

          <div className="form-group">
            <label htmlFor="placa">
              Placa <span className="required">*</span>
            </label>
            <input
              id="placa"
              type="text"
              value={formData.placa}
              onChange={(e) =>
                setFormData({
                  ...formData,
                  placa: e.target.value.toUpperCase(),
                })
              }
              placeholder="ABC-1234 ou ABC-12CD"
              required
              maxLength={8}
              aria-invalid={!!errors.placa}
              aria-describedby={errors.placa ? 'placa-error' : undefined}
              className={errors.placa ? 'input-error' : ''}
            />
            {errors.placa && (
              <span id="placa-error" className="error-message" role="alert">
                {errors.placa}
              </span>
            )}
          </div>

          <div className="form-group">
            <label htmlFor="marca">
              Marca <span className="required">*</span>
            </label>
            <input
              id="marca"
              type="text"
              value={formData.marca}
              onChange={(e) =>
                setFormData({ ...formData, marca: e.target.value })
              }
              placeholder="Ex: Toyota, Volkswagen"
              required
              maxLength={50}
              aria-invalid={!!errors.marca}
              aria-describedby={errors.marca ? 'marca-error' : undefined}
              className={errors.marca ? 'input-error' : ''}
            />
            {errors.marca && (
              <span id="marca-error" className="error-message" role="alert">
                {errors.marca}
              </span>
            )}
          </div>

          <div className="form-group">
            <label htmlFor="modelo">
              Modelo <span className="required">*</span>
            </label>
            <input
              id="modelo"
              type="text"
              value={formData.modelo}
              onChange={(e) =>
                setFormData({ ...formData, modelo: e.target.value })
              }
              placeholder="Ex: Corolla, Gol"
              required
              maxLength={50}
              aria-invalid={!!errors.modelo}
              aria-describedby={errors.modelo ? 'modelo-error' : undefined}
              className={errors.modelo ? 'input-error' : ''}
            />
            {errors.modelo && (
              <span id="modelo-error" className="error-message" role="alert">
                {errors.modelo}
              </span>
            )}
          </div>

          <div className="form-group">
            <label htmlFor="cor">Cor (opcional)</label>
            <input
              id="cor"
              type="text"
              value={formData.cor || ''}
              onChange={(e) => setFormData({ ...formData, cor: e.target.value })}
              placeholder="Ex: Preto, Branco"
              maxLength={20}
              aria-invalid={!!errors.cor}
              aria-describedby={errors.cor ? 'cor-error' : undefined}
              className={errors.cor ? 'input-error' : ''}
            />
            {errors.cor && (
              <span id="cor-error" className="error-message" role="alert">
                {errors.cor}
              </span>
            )}
          </div>
        </fieldset>

        <div className="form-actions">
          <button type="submit" disabled={loading} className="btn btn-primary">
            {loading ? 'Salvando...' : veiculoId ? 'Atualizar' : 'Adicionar'}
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
