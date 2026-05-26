// ============================================================================
// ARQUIVO: components/Auth/LoginForm.tsx - Formulário de Login
// ============================================================================
// Componente com validações HTML5 + React
// Validações: login obrigatório (min 3 chars), senha obrigatória (min 6 chars)

import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../../context/AuthContext';
import authService from '../../services/authService';

interface FormErrors {
  login?: string;
  senha?: string;
  submit?: string;
}

export const LoginForm = () => {
  const [formData, setFormData] = useState({ login: '', senha: '' });
  const [errors, setErrors] = useState<FormErrors>({});
  const [loading, setLoading] = useState(false);
  const navigate = useNavigate();
  const { login } = useAuth();

  /**
   * Validações dos campos
   * - Login: obrigatório, mínimo 3 caracteres
   * - Senha: obrigatória, mínimo 6 caracteres
   */
  const validateForm = (): boolean => {
    const newErrors: FormErrors = {};

    // Validação do login
    if (!formData.login.trim()) {
      newErrors.login = 'Usuário é obrigatório';
    } else if (formData.login.length < 3) {
      newErrors.login = 'Usuário deve ter pelo menos 3 caracteres';
    } else if (formData.login.length > 50) {
      newErrors.login = 'Usuário não pode ter mais de 50 caracteres';
    }

    // Validação da senha
    if (!formData.senha) {
      newErrors.senha = 'Senha é obrigatória';
    } else if (formData.senha.length < 6) {
      newErrors.senha = 'Senha deve ter pelo menos 6 caracteres';
    } else if (formData.senha.length > 100) {
      newErrors.senha = 'Senha não pode ter mais de 100 caracteres';
    }

    setErrors(newErrors);
    return Object.keys(newErrors).length === 0;
  };

  const handleSubmit = async (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault();

    // Validar antes de enviar
    if (!validateForm()) return;

    setLoading(true);
    try {
      const response = await authService.login(formData);
      login(response.token, formData.login);
      navigate('/dashboard');
    } catch (err: any) {
      setErrors({
        submit:
          err.response?.data?.message || 'Erro ao fazer login. Tente novamente.',
      });
    } finally {
      setLoading(false);
    }
  };

  return (
    <main className="page-container">
      <section className="login-section" aria-labelledby="login-title">
        <h1 id="login-title">Sistema de Gerenciamento de Estacionamento</h1>
        <p className="login-subtitle">Faça login para continuar</p>

        <form onSubmit={handleSubmit} noValidate className="login-form">
          <fieldset>
            <legend className="sr-only">Formulário de Login</legend>

            <div className="form-group">
              <label htmlFor="login">
                Usuário <span className="required">*</span>
              </label>
              <input
                id="login"
                type="text"
                value={formData.login}
                onChange={(e) =>
                  setFormData({ ...formData, login: e.target.value })
                }
                onBlur={() => validateForm()}
                required
                minLength={3}
                maxLength={50}
                placeholder="Digite seu usuário"
                aria-label="Campo de usuário"
                aria-invalid={!!errors.login}
                aria-describedby={errors.login ? 'login-error' : undefined}
                className={errors.login ? 'input-error' : ''}
              />
              {errors.login && (
                <span
                  id="login-error"
                  className="error-message"
                  role="alert"
                >
                  {errors.login}
                </span>
              )}
            </div>

            <div className="form-group">
              <label htmlFor="senha">
                Senha <span className="required">*</span>
              </label>
              <input
                id="senha"
                type="password"
                value={formData.senha}
                onChange={(e) =>
                  setFormData({ ...formData, senha: e.target.value })
                }
                onBlur={() => validateForm()}
                required
                minLength={6}
                maxLength={100}
                placeholder="Digite sua senha"
                aria-label="Campo de senha"
                aria-invalid={!!errors.senha}
                aria-describedby={errors.senha ? 'senha-error' : undefined}
                className={errors.senha ? 'input-error' : ''}
              />
              {errors.senha && (
                <span
                  id="senha-error"
                  className="error-message"
                  role="alert"
                >
                  {errors.senha}
                </span>
              )}
            </div>

            {errors.submit && (
              <div className="alert alert-error" role="alert">
                <strong>Erro:</strong> {errors.submit}
              </div>
            )}
          </fieldset>

          <button
            type="submit"
            disabled={loading}
            className="btn btn-primary btn-large"
          >
            {loading ? 'Entrando...' : 'Entrar no Sistema'}
          </button>
        </form>
      </section>
    </main>
  );
};
