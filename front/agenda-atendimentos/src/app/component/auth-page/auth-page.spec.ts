import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { AuthPage } from './auth-page';

describe('AuthPage', () => {
  let component: AuthPage;
  let fixture: ComponentFixture<AuthPage>;
  let http: HttpTestingController;

  function enviarFormulario(): HTMLElement {
    fixture.detectChanges();
    const tela = fixture.nativeElement as HTMLElement;
    tela.querySelector<HTMLButtonElement>('button[type="submit"]')?.click();
    fixture.detectChanges();
    return tela;
  }

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AuthPage],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    fixture = TestBed.createComponent(AuthPage);
    component = fixture.componentInstance;
    http = TestBed.inject(HttpTestingController);
    await fixture.whenStable();
  });

  afterEach(() => http.verify());

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it.each([
    { caso: 'sem e-mail nem senha', email: '', senha: '' },
    { caso: 'sem e-mail', email: '', senha: 'senha-de-teste' },
    { caso: 'com senha só de espaços', email: 'teste@example.com', senha: '   ' },
  ])('mostra o aviso e não chama a API ao tentar entrar $caso', ({ email, senha }) => {
    component.email = email;
    component.senha = senha;

    const tela = enviarFormulario();

    expect(tela.querySelector('[role="alert"]')?.textContent).toContain(
      'Preencha seu e-mail e sua senha para entrar.',
    );
    http.expectNone(() => true);
  });

  it('pede os campos obrigatórios sem enviar um cadastro sem nome', () => {
    component.trocarModo('cadastro');
    component.email = 'teste@example.com';
    component.senha = 'senha-de-teste';

    const tela = enviarFormulario();

    expect(tela.querySelector('[role="alert"]')?.textContent).toContain(
      'Preencha seu nome, e-mail e senha para criar a conta.',
    );
    http.expectNone(() => true);
  });

  it('mostra uma mensagem de conexão quando o login preenchido falha na rede', () => {
    component.email = 'teste@example.com';
    component.senha = 'senha-de-teste';
    const tela = enviarFormulario();

    http.expectOne((req) => req.method === 'POST' && req.url.endsWith('/api/auth/login'))
      .error(new ProgressEvent('error'));
    fixture.detectChanges();

    expect(tela.querySelector('[role="alert"]')?.textContent).toContain(
      'Não conseguimos conectar agora. Tente novamente em alguns instantes.',
    );
  });
});
