import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { AuthResponse } from '../types/auth';
import { App } from './app';

const sessao: AuthResponse = {
  profissionalId: 1,
  nome: 'Profissional',
  email: 'profissional@example.com',
  token: 'token-de-teste',
  expiraEm: '2099-01-01T00:00:00Z',
};

describe('App', () => {
  let http: HttpTestingController;

  function salvarSessao(expiraEm: string): void {
    localStorage.setItem('auth_sessao', JSON.stringify({ ...sessao, expiraEm }));
    localStorage.setItem('token', sessao.token);
  }

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [App],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    localStorage.removeItem('token');
    localStorage.removeItem('auth_sessao');
    http.verify();
  });

  it('should create the app', () => {
    const fixture = TestBed.createComponent(App);
    const app = fixture.componentInstance;
    expect(app).toBeTruthy();
  });

  it('abre o login com aviso para uma sessão salva já vencida, sem consultar a API', () => {
    salvarSessao('2000-01-01T00:00:00Z');

    const fixture = TestBed.createComponent(App);
    fixture.detectChanges();

    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.querySelector('app-dashboard-page')).toBeNull();
    expect(compiled.querySelector('app-auth-page [role="alert"]')?.textContent).toContain(
      'Sessão expirada. Faça login novamente.',
    );
    expect(localStorage.getItem('token')).toBeNull();
    expect(localStorage.getItem('auth_sessao')).toBeNull();
    http.expectNone(() => true);
  });

  it('mantém o aviso no login quando a API responde 401 com o painel aberto', () => {
    salvarSessao(sessao.expiraEm);
    const fixture = TestBed.createComponent(App);
    fixture.detectChanges();
    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.querySelector('app-dashboard-page')).not.toBeNull();

    const agenda = http.expectOne((req) => req.url.endsWith('/api/agendamentos'));
    for (const req of http.match((req) => req.method === 'GET')) {
      req.flush(req.request.url.endsWith('/api/faturamento/mensal') ? null : []);
    }
    agenda.flush(null, { status: 401, statusText: 'Unauthorized' });
    fixture.detectChanges();

    expect(compiled.querySelector('app-dashboard-page')).toBeNull();
    expect(compiled.querySelector('app-auth-page [role="alert"]')?.textContent).toContain(
      'Sessão expirada. Faça login novamente.',
    );
    expect(localStorage.getItem('token')).toBeNull();
    expect(localStorage.getItem('auth_sessao')).toBeNull();
  });
});
