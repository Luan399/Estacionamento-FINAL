// ============================================================================
// ARQUIVO: components/Usuarios/UsuarioForm.tsx - Formulário de Usuários
// ============================================================================
// CRUD: Criar e Editar usuários com validação

import { useState, useEffect } from 'react';
import type { UsuarioCreateDTO, UsuarioUpdateDTO } from '../../types';
import usuariosService from '../../services/usuariosService';

interface UsuarioFormProps {
  usuarioId?: number;
  onSuccess: () => void;
  onCancel: () => void;
}

interface FormErrors {
  nome?: string;
  login?: string;
  senha?: string;
  email?: string;
}

export const UsuarioForm = ({
  usuarioId,
  onSuccess,
  onCancel,
}: UsuarioFormProps) => {
  const [formData, setFormData] = useState<UsuarioCreateDTO>({
    nome: '',
    login: '',
    senha: '',
    email: '',
  });
  const [errors, setErrors] = useState<FormErrors>({});
  const [loading, setLoading] = useState(false);
  const [loadingForm, setLoadingForm] = useState(false);

  useEffect(() => {
    if (usuarioId) {
      loadUsuario();
    }
  }, [usuarioId]);

  const loadUsuario = async () => {
    setLoadingForm(true);
    try {
      const usuario = await usuariosService.getById(usuarioId!);
      setFormData({
        nome: usuario.nome,
        login: usuario.login,
        senha: '',
        email: usuario.email || '',
      });
    } catch (error) {
      console.error('Erro ao carregar usuário:', error);
      alert('Erro ao carregar usuário');
    } finally {
      setLoadingForm(false);
    }
  };

  /**
   * Validações:
   * - Nome: obrigatório, entre 3 e 100 caracteres
   * - Login: obrigatório, entre 3 e 50 caracteres
   * - Senha: obrigatório ao criar (mínimo 6 caracteres), opcional ao editar
   * - Email: opcional, deve ser um email válido
   */
  const validateForm = (): boolean => {
    const newErrors: FormErrors = {};
    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

    if (!formData.nome.trim()) {
      newErrors.nome = 'Nome é obrigatório';
    } else if (formData.nome.length < 3 || formData.nome.length > 100) {
      newErrors.nome = 'Nome deve ter entre 3 e 100 caracteres';
    }

    if (!formData.login.trim()) {
      newErrors.login = 'Login é obrigatório';
    } else if (formData.login.length < 3 || formData.login.length > 50) {
      newErrors.login = 'Login deve ter entre 3 e 50 caracteres';
    }

    if (!usuarioId) {
      // Validação de senha ao criar novo usuário
      if (!formData.senha.trim()) {
        newErrors.senha = 'Senha é obrigatória';
      } else if (formData.senha.length < 6) {
        newErrors.senha = 'Senha deve ter no mínimo 6 caracteres';
      }
    } else {
      // Ao editar, senha é opcional
      if (
        formData.senha &&
        formData.senha.trim() &&
        formData.senha.length < 6
      ) {
        newErrors.senha =
          'Se definir uma nova senha, ela deve ter no mínimo 6 caracteres';
      }
    }

    if (formData.email && formData.email.trim()) {
      if (!emailRegex.test(formData.email)) {
        newErrors.email = 'Email deve ser válido';
      } else if (formData.email.length > 100) {
        newErrors.email = 'Email não pode ter mais de 100 caracteres';
      }
    }

    setErrors(newErrors);
    return Object.keys(newErrors).length === 0;
  };

  const handleSubmit = async (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault();

    if (!validateForm()) return;

    setLoading(true);
    try {
      if (usuarioId) {
        // Ao editar, não enviamos login e senha na requisição PUT
        const updateData: UsuarioUpdateDTO = {
          nome: formData.nome,
          email: formData.email || undefined,
        };
        await usuariosService.update(usuarioId, updateData);
      } else {
        // Ao criar, enviamos todos os dados
        await usuariosService.create(formData);
      }
      onSuccess();
    } catch (error) {
      console.error('Erro ao salvar usuário:', error);
      alert('Erro ao salvar usuário. Tente novamente.');
    } finally {
      setLoading(false);
    }
  };

  if (loadingForm) {
    return (
      <div className="loading-container">
        <div className="spinner"></div>
      </div>
    );
  }

  return (
    <section className="form-container">
      <h2>{usuarioId ? 'Editar Usuário' : 'Adicionar Novo Usuário'}</h2>

      <form onSubmit={handleSubmit} noValidate>
        <fieldset>
          <legend className="sr-only">
            {usuarioId ? 'Editar dados do usuário' : 'Adicionar novo usuário'}
          </legend>

          <div className="form-group">
            <label htmlFor="nome">
              Nome <span className="required">*</span>
            </label>
            <input
              id="nome"
              type="text"
              value={formData.nome}
              onChange={(e) =>
                setFormData({ ...formData, nome: e.target.value })
              }
              placeholder="Nome completo"
              required
              maxLength={100}
              aria-invalid={!!errors.nome}
              aria-describedby={errors.nome ? 'nome-error' : undefined}
            />
            {errors.nome && (
              <span id="nome-error" className="error-message">
                {errors.nome}
              </span>
            )}
          </div>

          <div className="form-group">
            <label htmlFor="login">
              Login <span className="required">*</span>
            </label>
            <input
              id="login"
              type="text"
              value={formData.login}
              onChange={(e) =>
                setFormData({ ...formData, login: e.target.value })
              }
              placeholder="Nome de usuário para login"
              required
              maxLength={50}
              disabled={!!usuarioId}
              aria-invalid={!!errors.login}
              aria-describedby={errors.login ? 'login-error' : undefined}
            />
            {errors.login && (
              <span id="login-error" className="error-message">
                {errors.login}
              </span>
            )}
            {usuarioId && (
              <small style={{ color: '#666' }}>
                Login não pode ser alterado
              </small>
            )}
          </div>

          <div className="form-group">
            <label htmlFor="senha">
              Senha {!usuarioId && <span className="required">*</span>}
            </label>
            <input
              id="senha"
              type="password"
              value={formData.senha}
              onChange={(e) =>
                setFormData({ ...formData, senha: e.target.value })
              }
              placeholder={usuarioId ? 'Deixe em branco para manter a senha' : 'Mínimo 6 caracteres'}
              required={!usuarioId}
              maxLength={255}
              aria-invalid={!!errors.senha}
              aria-describedby={errors.senha ? 'senha-error' : undefined}
            />
            {errors.senha && (
              <span id="senha-error" className="error-message">
                {errors.senha}
              </span>
            )}
          </div>

          <div className="form-group">
            <label htmlFor="email">Email</label>
            <input
              id="email"
              type="email"
              value={formData.email}
              onChange={(e) =>
                setFormData({ ...formData, email: e.target.value })
              }
              placeholder="email@exemplo.com"
              maxLength={100}
              aria-invalid={!!errors.email}
              aria-describedby={errors.email ? 'email-error' : undefined}
            />
            {errors.email && (
              <span id="email-error" className="error-message">
                {errors.email}
              </span>
            )}
          </div>
        </fieldset>

        <div className="form-actions">
          <button
            type="submit"
            disabled={loading}
            className="btn btn-primary"
          >
            {loading ? 'Salvando...' : usuarioId ? 'Atualizar Usuário' : 'Criar Usuário'}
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
    </section>
  );
};
