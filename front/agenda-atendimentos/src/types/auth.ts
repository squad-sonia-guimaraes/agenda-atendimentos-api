export interface LoginRequest {
  email: string;
  senha: string;
}

export interface RegisterRequest {
  nome: string;
  email: string;
  senha: string;
}

export interface AuthResponse {
  profissionalId: number;
  nome: string;
  email: string;
  token: string;
  expiraEm: string;
}

export interface ProblemDetailsError {
  title?: string;
  detail?: string;
  status?: number;
  errors?: Record<string, string[]>;
}