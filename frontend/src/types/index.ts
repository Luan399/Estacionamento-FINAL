
export interface LoginRequest {
  login: string;
  senha: string;
}

export interface LoginResponse {
  token: string;
  message?: string;
}


export interface UsuarioDTO {
  id: number;
  login: string;
  nome: string;
  email?: string;
}

export interface UsuarioCreateDTO {
  nome: string;
  login: string;
  senha: string;
  email?: string;
}

export interface UsuarioUpdateDTO {
  nome?: string;
  email?: string;
  senha?: string;
}


export interface VagaDTO {
  id: number;
  numero: string;
  andar: number;
  status: 'Disponível' | 'Ocupada' | 'Manutenção';
  observacao?: string;
  dataCriacao: string;
  dataAtualizacao: string;
}

export interface VagaCreateDTO {
  numero: string;
  andar: number;
  status: 'Disponível' | 'Ocupada' | 'Manutenção';
  observacao?: string;
}

export interface VagaUpdateDTO {
  numero?: string;
  andar?: number;
  status?: 'Disponível' | 'Ocupada' | 'Manutenção';
  observacao?: string;
}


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


export interface MovimentacaoDTO {
  id: number;
  vagaId: number;
  veiculoId: number;
  veiculoPlaca?: string;
  veiculoModelo?: string;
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


export interface AuthContextType {
  isAuthenticated: boolean;
  user: string | null;
  loading: boolean;
  login: (token: string, user: string) => void;
  logout: () => void;
}


export interface ApiError {
  message: string;
  status?: number;
}
