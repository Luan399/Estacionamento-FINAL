import { useState, useEffect } from 'react';
import type { VagaCreateDTO } from '../../types';
import vagasService from '../../services/vagasService';

interface VagaFormProps {
  vagaId?: number;
  onSuccess: () => void;
  onCancel: () => void;
}

interface FormErrors {
  numero?: string;
  andar?: string;
  status?: string;
}

export const VagaForm = ({ vagaId, onSuccess, onCancel }: VagaFormProps) => {
  const [formData, setFormData] = useState<VagaCreateDTO>({
    numero: '',
    andar: 1,
    status: 'Disponível',
    observacao: '',
  });
  const [errors, setErrors] = useState<FormErrors>({});
  const [loading, setLoading] = useState(false);
  const [loadingForm, setLoadingForm] = useState(false);

  
  useEffect(() => {
    if (vagaId) {
      loadVaga();
    }
  }, [vagaId]);

  const loadVaga = async () => {
    setLoadingForm(true);
    try {
      const vaga = await vagasService.getById(vagaId!);
      setFormData({
        numero: vaga.numero,
        andar: vaga.andar,
        status: vaga.status,
        observacao: vaga.observacao,
      });
    } catch (error) {
      console.error('Erro ao carregar vaga:', error);
    } finally {
      setLoadingForm(false);
    }
  };

  
  const validateForm = (): boolean => {
    const newErrors: FormErrors = {};

    if (!formData.numero.trim()) {
      newErrors.numero = 'Número da vaga é obrigatório';
    } else if (formData.numero.length > 10) {
      newErrors.numero = 'Número não pode ter mais de 10 caracteres';
    }

    if (formData.andar < 1 || formData.andar > 10) {
      newErrors.andar = 'Andar deve estar entre 1 e 10';
    }

    if (!['Disponível', 'Ocupada', 'Manutenção'].includes(formData.status)) {
      newErrors.status = 'Status inválido';
    }

    setErrors(newErrors);
    return Object.keys(newErrors).length === 0;
  };

  const handleSubmit = async (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault();

    if (!validateForm()) return;

    setLoading(true);
    try {
      if (vagaId) {
        await vagasService.update(vagaId, formData);
      } else {
        await vagasService.create(formData);
      }
      onSuccess();
    } catch (error) {
      console.error('Erro ao salvar vaga:', error);
      alert('Erro ao salvar vaga. Tente novamente.');
    } finally {
      setLoading(false);
    }
  };

  if (loadingForm) {
    return <div className="loading-container"><div className="spinner"></div></div>;
  }

  return (
    <section className="form-container">
      <h2>{vagaId ? 'Editar Vaga' : 'Criar Nova Vaga'}</h2>

      <form onSubmit={handleSubmit} noValidate>
        <fieldset>
          <legend className="sr-only">
            {vagaId ? 'Editar dados da vaga' : 'Criar nova vaga'}
          </legend>

          <div className="form-group">
            <label htmlFor="numero">
              Número da Vaga <span className="required">*</span>
            </label>
            <input
              id="numero"
              type="text"
              value={formData.numero}
              onChange={(e) =>
                setFormData({ ...formData, numero: e.target.value })
              }
              required
              maxLength={10}
              aria-invalid={!!errors.numero}
              aria-describedby={errors.numero ? 'numero-error' : undefined}
              placeholder="Ex: A-01"
              className={errors.numero ? 'input-error' : ''}
            />
            {errors.numero && (
              <span id="numero-error" className="error-message" role="alert">
                {errors.numero}
              </span>
            )}
          </div>

          <div className="form-group">
            <label htmlFor="andar">
              Andar <span className="required">*</span>
            </label>
            <input
              id="andar"
              type="number"
              value={formData.andar}
              onChange={(e) =>
                setFormData({ ...formData, andar: parseInt(e.target.value) })
              }
              min={1}
              max={10}
              required
              aria-invalid={!!errors.andar}
              aria-describedby={errors.andar ? 'andar-error' : undefined}
              className={errors.andar ? 'input-error' : ''}
            />
            {errors.andar && (
              <span id="andar-error" className="error-message" role="alert">
                {errors.andar}
              </span>
            )}
          </div>

          <div className="form-group">
            <label htmlFor="status">
              Status <span className="required">*</span>
            </label>
            <select
              id="status"
              value={formData.status}
              onChange={(e) =>
                setFormData({
                  ...formData,
                  status: e.target.value as any,
                })
              }
              required
              aria-invalid={!!errors.status}
              aria-describedby={errors.status ? 'status-error' : undefined}
              className={errors.status ? 'input-error' : ''}
            >
              <option value="Disponível">✓ Disponível</option>
              <option value="Ocupada">✗ Ocupada</option>
              <option value="Manutenção">⚠ Manutenção</option>
            </select>
            {errors.status && (
              <span id="status-error" className="error-message" role="alert">
                {errors.status}
              </span>
            )}
          </div>

          <div className="form-group">
            <label htmlFor="observacao">Observação (opcional)</label>
            <textarea
              id="observacao"
              value={formData.observacao || ''}
              onChange={(e) =>
                setFormData({ ...formData, observacao: e.target.value })
              }
              maxLength={500}
              placeholder="Observações adicionais"
            ></textarea>
            <small>
              {(formData.observacao || '').length}/500 caracteres
            </small>
          </div>
        </fieldset>

        <div className="form-actions">
          <button type="submit" disabled={loading} className="btn btn-primary">
            {loading ? 'Salvando...' : vagaId ? 'Atualizar' : 'Criar'}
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
