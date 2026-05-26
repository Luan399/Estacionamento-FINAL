// ============================================================================
// ARQUIVO: types/index.ts - Tipos e Interfaces Globais
// ============================================================================
// Define as estruturas de dados que vêm da API backend

// ============================================================================
// AUTENTICAÇÃO
// ============================================================================
export interface LoginRequest {
  login: string;
  senha: string;
}

export interface LoginResponse {
  token: string;
  message?: string;
}

// ============================================================================
// USUÁRIO
// ============================================================================
export interface UsuarioDTO {
  id: number;
  login: string;
  email?: string;
  nome: string;
  dataCriacao: string;
  dataAtualizacao: string;
}

export interface UsuarioCreateDTO {
  login: string;
  senha: string;
  email?: string;
  nome: string;
}

export interface UsuarioUpdateDTO {
  email?: string;
  nome?: string;
}

// ============================================================================
// VAGA
// ============================================================================
export interface VagaDTO {
  id: number;
  numero: string;
  andar: number;
  status: 'disponivel' | 'ocupada' | 'manutencao';
  observacao?: string;
  dataCriacao: string;
  dataAtualizacao: string;
}

export interface VagaCreateDTO {
  numero: string;
  andar: number;
  status: 'disponivel' | 'ocupada' | 'manutencao';
  observacao?: string;
}

export interface VagaUpdateDTO {
  numero?: string;
  andar?: number;
  status?: 'disponivel' | 'ocupada' | 'manutencao';
  observacao?: string;
}

// ============================================================================
// VEÍCULO
// ============================================================================
export interface VeiculoDTO {
  id: number;
  placa: string;
  marca: string;
  modelo: string;
  cor?: string;
  dataCriacao: string;
  dataAtualizacao: string;
}

export interface VeiculoCreateDTO {
  placa: string;
  marca: string;
  modelo: string;
  cor?: string;
}

export interface VeiculoUpdateDTO {
  placa?: string;
  marca?: string;
  modelo?: string;
  cor?: string;
}

// ============================================================================
// MOVIMENTAÇÃO (Estacionamento/Saída)
// ============================================================================
export interface MovimentacaoDTO {
  id: number;
  vagaId: number;
  veiculoId: number;
  dataEntrada: string;
  dataSaida?: string;
  valor: number;
  status: 'Ativo' | 'Finalizado' | 'Cancelado';
  observacoes?: string;
  dataCriacao: string;
  dataAtualizacao: string;
}

export interface MovimentacaoCreateDTO {
  vagaId: number;
  veiculoId: number;
  valor?: number;
  observacoes?: string;
}

export interface MovimentacaoUpdateDTO {
  dataSaida?: string;
  valor?: number;
  status?: string;
  observacoes?: string;
}

// ============================================================================
// CONTEXTO DE AUTENTICAÇÃO
// ============================================================================
export interface AuthContextType {
  isAuthenticated: boolean;
  user: string | null;
  loading: boolean;
  login: (token: string, user: string) => void;
  logout: () => void;
}

// ============================================================================
// RESPOSTAS DE ERRO
// ============================================================================
export interface ApiError {
  message: string;
  status?: number;
}
