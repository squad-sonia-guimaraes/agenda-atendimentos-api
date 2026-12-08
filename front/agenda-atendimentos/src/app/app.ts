import { Component, signal } from '@angular/core';
import { AuthPage } from './component/auth-page/auth-page';
import { DashboardPage } from './component/dashboard-page/dashboard-page';
import { AuthResponse } from '../types/auth';

@Component({
  selector: 'app-root',
  imports: [AuthPage, DashboardPage],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App {
  sessao = signal<AuthResponse | null>(this.lerSessao());

  private lerSessao(): AuthResponse | null {
    const salvo = localStorage.getItem('auth_sessao');
    return salvo ? (JSON.parse(salvo) as AuthResponse) : null;
  }

  aoAutenticar(dados: AuthResponse): void {
    this.sessao.set(dados);
  }

  aoSair(): void {
    this.sessao.set(null);
    localStorage.removeItem('token');
    localStorage.removeItem('auth_sessao');
  }
}