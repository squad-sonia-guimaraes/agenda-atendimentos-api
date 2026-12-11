import { Component, signal } from '@angular/core';
import { AuthPage } from './component/auth-page/auth-page';
import { DashboardPage } from './component/dashboard-page/dashboard-page';
import { AuthResponse } from '../types/auth';

const AVISO_SESSAO_EXPIRADA = 'Sessão expirada. Faça login novamente.';

@Component({
  selector: 'app-root',
  imports: [AuthPage, DashboardPage],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App {
  avisoLogin = signal<string | null>(null);
  sessao = signal<AuthResponse | null>(this.lerSessao());

  private lerSessao(): AuthResponse | null {
    const salvo = localStorage.getItem('auth_sessao');
    if (salvo === null) {
      localStorage.removeItem('token');
      return null;
    }

    try {
      const dados = JSON.parse(salvo) as AuthResponse | null;
      if (typeof dados?.expiraEm === 'string' && Date.parse(dados.expiraEm) > Date.now()) {
        return dados;
      }

      this.avisoLogin.set(AVISO_SESSAO_EXPIRADA);
    } catch (erro) {
      if (!(erro instanceof SyntaxError)) {
        throw erro;
      }

      this.avisoLogin.set('Não foi possível restaurar a sessão. Faça login novamente.');
    }

    this.limparSessaoSalva();
    return null;
  }

  aoAutenticar(dados: AuthResponse): void {
    this.avisoLogin.set(null);
    this.sessao.set(dados);
  }

  aoSair(aviso: string | null = null): void {
    this.avisoLogin.set(aviso);
    this.sessao.set(null);
    this.limparSessaoSalva();
  }

  aoExpirarSessao(): void {
    this.aoSair(AVISO_SESSAO_EXPIRADA);
  }

  private limparSessaoSalva(): void {
    localStorage.removeItem('token');
    localStorage.removeItem('auth_sessao');
  }
}