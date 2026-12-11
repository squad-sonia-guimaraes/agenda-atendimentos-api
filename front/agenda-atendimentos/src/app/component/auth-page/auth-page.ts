import { Component, inject, input, linkedSignal, output, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import {
  AuthResponse,
  LoginRequest,
  ProblemDetailsError,
  RegisterRequest,
} from '../../../types/auth';

@Component({
  selector: 'app-auth-page',
  imports: [CommonModule, FormsModule],
  templateUrl: './auth-page.html',
  styleUrl: './auth-page.css',
})
export class AuthPage {
  private readonly http = inject(HttpClient);

  private readonly apiUrl = environment.apiUrl;
  private readonly loginUrl = `${this.apiUrl}/api/auth/login`;
  private readonly registerUrl = `${this.apiUrl}/api/auth/cadastro`;

  avisoSessao = input<string | null>(null);
  autenticado = output<AuthResponse>();

  modo = signal<'login' | 'cadastro'>('login');
  nome = '';
  email = '';
  senha = '';
  carregando = signal(false);
  erro = linkedSignal(() => this.avisoSessao());
  sessao = signal<AuthResponse | null>(null);

  trocarModo(novoModo: 'login' | 'cadastro'): void {
    this.modo.set(novoModo);
    this.erro.set(null);
    this.nome = '';
    this.email = '';
    this.senha = '';
  }

  onSubmit(): void {
    const cadastro = this.modo() === 'cadastro';
    if (!this.email.trim() || !this.senha.trim() || (cadastro && !this.nome.trim())) {
      this.erro.set(
        cadastro
          ? 'Preencha seu nome, e-mail e senha para criar a conta.'
          : 'Preencha seu e-mail e sua senha para entrar.',
      );
      return;
    }

    this.erro.set(null);
    this.carregando.set(true);

    if (!cadastro) {
      const payload: LoginRequest = {
        email: this.email,
        senha: this.senha,
      };

      this.http.post<AuthResponse>(this.loginUrl, payload).subscribe({
        next: (dados) => this.salvarSessao(dados),
        error: (err: HttpErrorResponse) => this.tratarErro(err),
      });
    } else {
      const payload: RegisterRequest = {
        nome: this.nome,
        email: this.email,
        senha: this.senha,
      };

      this.http.post<AuthResponse>(this.registerUrl, payload).subscribe({
        next: (dados) => this.salvarSessao(dados),
        error: (err: HttpErrorResponse) => this.tratarErro(err),
      });
    }
  }

  private salvarSessao(dados: AuthResponse): void {
    this.sessao.set(dados);
    this.senha = '';
    this.carregando.set(false);
    localStorage.setItem('token', dados.token);
    localStorage.setItem('auth_sessao', JSON.stringify(dados));
    this.autenticado.emit(dados);
  }

  private tratarErro(err: HttpErrorResponse): void {
    this.carregando.set(false);

    if (err.status === 0) {
      this.erro.set('Não conseguimos conectar agora. Tente novamente em alguns instantes.');
      return;
    }

    if (err.status === 401) {
      this.erro.set('E-mail ou senha inválidos.');
      return;
    }

    const body = err.error as ProblemDetailsError | null;
    if (body?.errors) {
      const mensagens = Object.values(body.errors).flat();
      if (mensagens.length > 0) {
        this.erro.set(mensagens.join(' | '));
        return;
      }
    }

    this.erro.set(body?.detail || body?.title || `Erro HTTP ${err.status}.`);
  }

  logout(): void {
    this.sessao.set(null);
    this.nome = '';
    this.email = '';
    this.senha = '';
    localStorage.removeItem('token');
    localStorage.removeItem('auth_sessao');
  }
}