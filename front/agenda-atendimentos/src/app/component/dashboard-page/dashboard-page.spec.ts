import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ClienteResponse, ServicoResponse } from '../../../types/agenda';
import { DashboardPage } from './dashboard-page';

const cliente: ClienteResponse = { clienteId: 1, nomeCliente: 'Cliente', telefone: '11999999999' };
const servico: ServicoResponse = {
  servicoId: 1,
  nomeServico: 'Serviço',
  duracaoMinutos: 30,
  preco: 50,
};

describe('DashboardPage', () => {
  let component: DashboardPage;
  let fixture: ComponentFixture<DashboardPage>;
  let http: HttpTestingController;

  function preencherAgendamento(): void {
    component.dataFiltro.set('2026-03-15');
    component.clientes.set([cliente]);
    component.servicos.set([servico]);
    component.novoAgendamentoClienteId = cliente.clienteId;
    component.novoAgendamentoServicoId = servico.servicoId;
  }

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DashboardPage],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    fixture = TestBed.createComponent(DashboardPage);
    component = fixture.componentInstance;
    fixture.componentRef.setInput('sessao', {
      profissionalId: 1,
      nome: 'Profissional',
      email: 'profissional@example.com',
      token: 'token',
      expiraEm: '2099-01-01',
    });
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('mantém os dados da consulta mais recente quando respostas chegam fora de ordem', () => {
    component.dataFiltro.set('2026-01-15');

    component.alterarDataFiltro('2026-02-15');
    component.alterarDataFiltro('2026-03-15');

    const consultasAgenda = http.match((request) =>
      request.url.endsWith('/api/agendamentos'),
    );
    const consultasFaturamento = http.match((request) =>
      request.url.endsWith('/api/faturamento/mensal'),
    );

    expect(consultasAgenda).toHaveLength(2);
    expect(consultasFaturamento).toHaveLength(2);

    consultasAgenda[1].flush([
      {
        agendamentoId: 2,
        clienteId: 1,
        nomeCliente: 'Cliente novo',
        servicoId: 1,
        nomeServico: 'Serviço',
        horarioInicio: '2026-03-15T09:00:00',
        horarioFim: '2026-03-15T09:30:00',
        valorAtendimento: 50,
        statusAgendamento: 1,
        statusDescricao: 'Agendado',
      },
    ]);
    consultasFaturamento[1].flush({
      mes: 3,
      ano: 2026,
      valorTotal: 300,
      quantidadeAtendimentosConcluidos: 3,
    });

    consultasAgenda[0].flush([
      {
        agendamentoId: 1,
        clienteId: 1,
        nomeCliente: 'Cliente antigo',
        servicoId: 1,
        nomeServico: 'Serviço',
        horarioInicio: '2026-02-15T09:00:00',
        horarioFim: '2026-02-15T09:30:00',
        valorAtendimento: 50,
        statusAgendamento: 1,
        statusDescricao: 'Agendado',
      },
    ]);
    consultasFaturamento[0].flush({
      mes: 2,
      ano: 2026,
      valorTotal: 200,
      quantidadeAtendimentosConcluidos: 2,
    });

    expect(component.agendamentos()[0].agendamentoId).toBe(2);
    expect(component.faturamentoMensal()?.mes).toBe(3);
    expect(component.faturamentoMensal()?.valorTotal).toBe(300);
  });

  it('não consulta nem agenda com a data vazia e descarta respostas pendentes', () => {
    preencherAgendamento();
    component.alterarDataFiltro('2026-04-15');
    const agenda = http.expectOne((req) => req.url.endsWith('/api/agendamentos'));
    const faturamento = http.expectOne((req) => req.url.endsWith('/api/faturamento/mensal'));

    component.alterarDataFiltro('');
    component.criarAgendamento();

    http.expectNone(() => true);
    expect(component.mensagem()?.texto).toContain('Selecione uma data');
    agenda.flush([{ agendamentoId: 1 }]);
    faturamento.flush({
      mes: 4,
      ano: 2026,
      valorTotal: 50,
      quantidadeAtendimentosConcluidos: 1,
    });
    expect(component.agendamentos()).toEqual([]);
    expect(component.faturamentoMensal()).toBeNull();

    component.alterarDataFiltro('2026-04-16');
    http.expectOne((req) => req.params.get('data') === '2026-04-16').flush([]);
    http.expectOne((req) => req.params.get('mes') === '4' && req.params.get('ano') === '2026')
      .flush({ mes: 4, ano: 2026, valorTotal: 50, quantidadeAtendimentosConcluidos: 1 });
  });

  it('limpa a cliente removida antes da atualização da lista e não envia seu ID', () => {
    preencherAgendamento();
    const outraCliente = { ...cliente, clienteId: 2, nomeCliente: 'Outra cliente' };
    component.clientes.set([cliente, outraCliente]);

    component.excluirCliente(cliente.clienteId);
    http.expectOne((req) => req.method === 'DELETE' && req.url.endsWith('/api/clientes/1'))
      .flush(null, { status: 204, statusText: 'No Content' });

    expect(component.novoAgendamentoClienteId).toBe(0);
    expect(component.clientes()).toEqual([outraCliente]);

    component.novoAgendamentoClienteId = cliente.clienteId;
    component.criarAgendamento();
    http.expectNone((req) => req.method === 'POST');
    http.expectOne((req) => req.method === 'GET' && req.url.endsWith('/api/clientes'))
      .flush([outraCliente]);
    expect(component.novoAgendamentoClienteId).toBe(0);
  });

  it.each([201, 409])('envia só um agendamento até a resposta %i liberar o formulário', (status) => {
    preencherAgendamento();
    component.criarAgendamento();
    component.criarAgendamento();
    component.buscarAgenda();
    http.expectOne((req) => req.method === 'GET' && req.url.endsWith('/api/agendamentos'))
      .flush([]);
    component.criarAgendamento();

    const envio = http.expectOne(
      (req) => req.method === 'POST' && req.url.endsWith('/api/agendamentos'),
    );
    expect(envio.request.body).toEqual({
      clienteId: cliente.clienteId,
      servicoId: servico.servicoId,
      horarioInicio: '2026-03-15T09:00:00',
    });
    expect(component.enviandoAgendamento()).toBe(true);

    if (status === 201) {
      envio.flush({}, { status, statusText: 'Created' });
      http.expectOne((req) => req.url.endsWith('/api/agendamentos')).flush([]);
      http.expectOne((req) => req.url.endsWith('/api/faturamento/mensal')).flush(null);
    } else {
      envio.flush({ detail: 'Horário indisponível.' }, { status, statusText: 'Conflict' });
      expect(component.mensagem()?.texto).toBe('Horário indisponível.');
    }

    expect(component.enviandoAgendamento()).toBe(false);
  });
});
