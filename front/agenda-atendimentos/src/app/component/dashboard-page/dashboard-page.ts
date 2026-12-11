import { Component, OnInit, inject, input, output, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { AuthResponse, ProblemDetailsError } from '../../../types/auth';
import {
  AgendamentoResponse,
  AtualizarClienteRequest,
  AtualizarServicoRequest,
  AtualizarStatusAgendamentoRequest,
  ClienteResponse,
  CriarAgendamentoRequest,
  CriarClienteRequest,
  CriarServicoRequest,
  FaturamentoMensalResponse,
  RequestAtualizarExpediente,
  RequestCriarExpediente,
  ResponseExpediente,
  ServicoResponse,
} from '../../../types/agenda';

type AbaDashboard = 'agenda' | 'clientes' | 'servicos' | 'expedientes';

@Component({
  selector: 'app-dashboard-page',
  imports: [CommonModule, FormsModule],
  templateUrl: './dashboard-page.html',
  styleUrl: './dashboard-page.css',
})
export class DashboardPage implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = 'https://agenda-atendimentos-api.onrender.com';

  sessao = input.required<AuthResponse>();
  sair = output<void>();

  abaAtiva = signal<AbaDashboard>('agenda');
  carregando = signal(false);
  mensagem = signal<{ tipo: 'sucesso' | 'erro'; texto: string } | null>(null);

  // Listas & Resumos
  agendamentos = signal<AgendamentoResponse[]>([]);
  clientes = signal<ClienteResponse[]>([]);
  servicos = signal<ServicoResponse[]>([]);
  expedientes = signal<ResponseExpediente[]>([]);
  faturamentoMensal = signal<FaturamentoMensalResponse | null>(null);

  // Filtro Agenda (YYYY-MM-DD)
  dataFiltro = signal(this.hojeFormatado());

  // Form Novo Agendamento
  novoAgendamentoClienteId = 0;
  novoAgendamentoServicoId = 0;
  novoAgendamentoHora = '09:00';

  // Form Cliente
  clienteEditandoId = signal<number | null>(null);
  nomeCliente = '';
  telefoneCliente = '';

  // Form Serviço
  servicoEditandoId = signal<number | null>(null);
  nomeServico = '';
  duracaoMinutos = 30;
  precoServico = 0;

  // Form Expediente
  expedienteEditandoId = signal<number | null>(null);
  diaSemana = 1;
  horaInicio = '09:00:00';
  horaFim = '18:00:00';

  readonly diasSemanaOpcoes = [
    { valor: 0, label: 'Domingo' },
    { valor: 1, label: 'Segunda-feira' },
    { valor: 2, label: 'Terça-feira' },
    { valor: 3, label: 'Quarta-feira' },
    { valor: 4, label: 'Quinta-feira' },
    { valor: 5, label: 'Sexta-feira' },
    { valor: 6, label: 'Sábado' },
  ];

  // Ajuste os valores numéricos caso o enum StatusAgendamento no C# comece em 1
  readonly statusOpcoes = [
    { valor: 0, label: 'Agendado' },
    { valor: 1, label: 'Confirmado' },
    { valor: 2, label: 'Concluído' },
    { valor: 3, label: 'Cancelado' },
  ];

  ngOnInit(): void {
    this.carregarDadosIniciais();
  }

  private hojeFormatado(): string {
    const hoje = new Date();
    const ano = hoje.getFullYear();
    const mes = String(hoje.getMonth() + 1).padStart(2, '0');
    const dia = String(hoje.getDate()).padStart(2, '0');
    return `${ano}-${mes}-${dia}`;
  }

  trocarAba(aba: AbaDashboard): void {
    this.abaAtiva.set(aba);
    this.mensagem.set(null);
  }

  carregarDadosIniciais(): void {
    this.buscarAgenda();
    this.buscarClientes();
    this.buscarServicos();
    this.buscarExpedientes();
    this.buscarFaturamento();
  }

  // ================= FATURAMENTO =================
  buscarFaturamento(): void {
    const [anoStr, mesStr] = this.dataFiltro().split('-');
    const ano = Number(anoStr);
    const mes = Number(mesStr);

    if (!ano || !mes) {
      return;
    }

    this.http
      .get<FaturamentoMensalResponse>(`${this.apiUrl}/api/faturamento/mensal`, {
        params: { mes, ano },
      })
      .subscribe({
        next: (res) => this.faturamentoMensal.set(res),
        error: (err: HttpErrorResponse) => this.tratarErro(err),
      });
  }

  // ================= AGENDA =================
  buscarAgenda(): void {
    this.carregando.set(true);
    this.http
      .get<AgendamentoResponse[]>(`${this.apiUrl}/api/agendamentos`, {
        params: { data: this.dataFiltro() },
      })
      .subscribe({
        next: (lista) => {
          this.agendamentos.set(lista);
          this.carregando.set(false);
        },
        error: (err: HttpErrorResponse) => this.tratarErro(err),
      });
  }

  alterarDataFiltro(novaData: string): void {
    const [anoAnterior, mesAnterior] = this.dataFiltro().split('-');
    const [anoNovo, mesNovo] = novaData.split('-');

    this.dataFiltro.set(novaData);
    this.buscarAgenda();

    if (anoAnterior !== anoNovo || mesAnterior !== mesNovo) {
      this.buscarFaturamento();
    }
  }

  criarAgendamento(): void {
    if (!this.novoAgendamentoClienteId || !this.novoAgendamentoServicoId || !this.novoAgendamentoHora) {
      this.mensagem.set({ tipo: 'erro', texto: 'Selecione cliente, serviço e horário.' });
      return;
    }

    const payload: CriarAgendamentoRequest = {
      clienteId: Number(this.novoAgendamentoClienteId),
      servicoId: Number(this.novoAgendamentoServicoId),
      horarioInicio: `${this.dataFiltro()}T${this.novoAgendamentoHora}:00`,
    };

    this.carregando.set(true);
    this.http.post<AgendamentoResponse>(`${this.apiUrl}/api/agendamentos`, payload).subscribe({
      next: () => {
        this.mensagem.set({ tipo: 'sucesso', texto: 'Atendimento agendado com sucesso! ✨' });
        this.buscarAgenda();
        this.buscarFaturamento();
      },
      error: (err: HttpErrorResponse) => this.tratarErro(err),
    });
  }

  atualizarStatus(agendamentoId: number, novoStatus: string | number): void {
    const payload: AtualizarStatusAgendamentoRequest = {
      statusAgendamento: Number(novoStatus),
    };

    this.http
      .put(`${this.apiUrl}/api/agendamentos/${agendamentoId}/status`, payload)
      .subscribe({
        next: () => {
          this.mensagem.set({ tipo: 'sucesso', texto: 'Status atualizado! ♡' });
          this.buscarAgenda();
          this.buscarFaturamento();
        },
        error: (err: HttpErrorResponse) => this.tratarErro(err),
      });
  }

  // ================= CLIENTES =================
  buscarClientes(): void {
    this.http.get<ClienteResponse[]>(`${this.apiUrl}/api/clientes`).subscribe({
      next: (lista) => {
        this.clientes.set(lista);
        if (!this.novoAgendamentoClienteId && lista.length > 0) {
          this.novoAgendamentoClienteId = lista[0].clienteId;
        }
      },
      error: (err: HttpErrorResponse) => this.tratarErro(err),
    });
  }

  salvarCliente(): void {
    const id = this.clienteEditandoId();
    if (id !== null) {
      const payload: AtualizarClienteRequest = {
        nomeCliente: this.nomeCliente,
        telefone: this.telefoneCliente,
      };
      this.http.put(`${this.apiUrl}/api/clientes/${id}`, payload).subscribe({
        next: () => {
          this.mensagem.set({ tipo: 'sucesso', texto: 'Cliente atualizado! ✨' });
          this.cancelarEdicaoCliente();
          this.buscarClientes();
        },
        error: (err: HttpErrorResponse) => this.tratarErro(err),
      });
    } else {
      const payload: CriarClienteRequest = {
        nomeCliente: this.nomeCliente,
        telefone: this.telefoneCliente,
      };
      this.http.post(`${this.apiUrl}/api/clientes`, payload).subscribe({
        next: () => {
          this.mensagem.set({ tipo: 'sucesso', texto: 'Cliente cadastrado! ♡' });
          this.cancelarEdicaoCliente();
          this.buscarClientes();
        },
        error: (err: HttpErrorResponse) => this.tratarErro(err),
      });
    }
  }

  editarCliente(cliente: ClienteResponse): void {
    this.clienteEditandoId.set(cliente.clienteId);
    this.nomeCliente = cliente.nomeCliente;
    this.telefoneCliente = cliente.telefone;
  }

  cancelarEdicaoCliente(): void {
    this.clienteEditandoId.set(null);
    this.nomeCliente = '';
    this.telefoneCliente = '';
  }

  excluirCliente(id: number): void {
    this.http.delete(`${this.apiUrl}/api/clientes/${id}`).subscribe({
      next: () => {
        this.mensagem.set({ tipo: 'sucesso', texto: 'Cliente removido.' });
        this.buscarClientes();
      },
      error: (err: HttpErrorResponse) => this.tratarErro(err),
    });
  }

  // ================= SERVIÇOS =================
  buscarServicos(): void {
    this.http.get<ServicoResponse[]>(`${this.apiUrl}/api/servicos`).subscribe({
      next: (lista) => {
        this.servicos.set(lista);
        if (!this.novoAgendamentoServicoId && lista.length > 0) {
          this.novoAgendamentoServicoId = lista[0].servicoId;
        }
      },
      error: (err: HttpErrorResponse) => this.tratarErro(err),
    });
  }

  salvarServico(): void {
    const id = this.servicoEditandoId();
    if (id !== null) {
      const payload: AtualizarServicoRequest = {
        nomeServico: this.nomeServico,
        duracaoMinutos: Number(this.duracaoMinutos),
        preco: Number(this.precoServico),
      };
      this.http.put(`${this.apiUrl}/api/servicos/${id}`, payload).subscribe({
        next: () => {
          this.mensagem.set({ tipo: 'sucesso', texto: 'Serviço atualizado! ✨' });
          this.cancelarEdicaoServico();
          this.buscarServicos();
        },
        error: (err: HttpErrorResponse) => this.tratarErro(err),
      });
    } else {
      const payload: CriarServicoRequest = {
        nomeServico: this.nomeServico,
        duracaoMinutos: Number(this.duracaoMinutos),
        preco: Number(this.precoServico),
      };
      this.http.post(`${this.apiUrl}/api/servicos`, payload).subscribe({
        next: () => {
          this.mensagem.set({ tipo: 'sucesso', texto: 'Serviço cadastrado! ♡' });
          this.cancelarEdicaoServico();
          this.buscarServicos();
        },
        error: (err: HttpErrorResponse) => this.tratarErro(err),
      });
    }
  }

  editarServico(servico: ServicoResponse): void {
    this.servicoEditandoId.set(servico.servicoId);
    this.nomeServico = servico.nomeServico;
    this.duracaoMinutos = servico.duracaoMinutos;
    this.precoServico = servico.preco;
  }

  cancelarEdicaoServico(): void {
    this.servicoEditandoId.set(null);
    this.nomeServico = '';
    this.duracaoMinutos = 30;
    this.precoServico = 0;
  }

  excluirServico(id: number): void {
    this.http.delete(`${this.apiUrl}/api/servicos/${id}`).subscribe({
      next: () => {
        this.mensagem.set({ tipo: 'sucesso', texto: 'Serviço removido.' });
        this.buscarServicos();
      },
      error: (err: HttpErrorResponse) => this.tratarErro(err),
    });
  }

  // ================= EXPEDIENTES =================
  buscarExpedientes(): void {
    this.http.get<ResponseExpediente[]>(`${this.apiUrl}/api/expedientes`).subscribe({
      next: (lista) => this.expedientes.set(lista),
      error: (err: HttpErrorResponse) => this.tratarErro(err),
    });
  }

  salvarExpediente(): void {
    const id = this.expedienteEditandoId();
    const inicioFormatado = this.normalizarHora(this.horaInicio);
    const fimFormatado = this.normalizarHora(this.horaFim);

    if (id !== null) {
      const payload: RequestAtualizarExpediente = {
        horaInicio: inicioFormatado,
        horaFim: fimFormatado,
      };
      this.http.put(`${this.apiUrl}/api/expedientes/${id}`, payload).subscribe({
        next: () => {
          this.mensagem.set({ tipo: 'sucesso', texto: 'Expediente atualizado! ✨' });
          this.cancelarEdicaoExpediente();
          this.buscarExpedientes();
        },
        error: (err: HttpErrorResponse) => this.tratarErro(err),
      });
    } else {
      const payload: RequestCriarExpediente = {
        diaSemana: Number(this.diaSemana),
        horaInicio: inicioFormatado,
        horaFim: fimFormatado,
      };
      this.http.post(`${this.apiUrl}/api/expedientes/`, payload).subscribe({
        next: () => {
          this.mensagem.set({ tipo: 'sucesso', texto: 'Expediente cadastrado! ♡' });
          this.cancelarEdicaoExpediente();
          this.buscarExpedientes();
        },
        error: (err: HttpErrorResponse) => this.tratarErro(err),
      });
    }
  }

  private normalizarHora(hora: string): string {
    return hora.slice(0, 5);
  }

  editarExpediente(exp: ResponseExpediente): void {
    this.expedienteEditandoId.set(exp.id);
    this.diaSemana = exp.diaSemana;
    this.horaInicio = exp.horaInicio.slice(0, 5);
    this.horaFim = exp.horaFim.slice(0, 5);
  }

  cancelarEdicaoExpediente(): void {
    this.expedienteEditandoId.set(null);
    this.diaSemana = 1;
    this.horaInicio = '09:00';
    this.horaFim = '18:00';
  }

  excluirExpediente(id: number): void {
    this.http.delete(`${this.apiUrl}/api/expedientes/${id}`).subscribe({
      next: () => {
        this.mensagem.set({ tipo: 'sucesso', texto: 'Expediente removido.' });
        this.buscarExpedientes();
      },
      error: (err: HttpErrorResponse) => this.tratarErro(err),
    });
  }

  // ================= ERROS =================
  private tratarErro(err: HttpErrorResponse): void {
    this.carregando.set(false);

    if (err.status === 401) {
      this.mensagem.set({
        tipo: 'erro',
        texto: 'Sessão expirada. Faça login novamente.',
      });
      this.sair.emit();
      return;
    }

    const body = err.error as ProblemDetailsError | null;
    if (body?.errors) {
      const msgs = Object.values(body.errors).flat();
      if (msgs.length > 0) {
        this.mensagem.set({ tipo: 'erro', texto: msgs.join(' | ') });
        return;
      }
    }

    this.mensagem.set({
      tipo: 'erro',
      texto: body?.detail || body?.title || `Erro HTTP ${err.status}.`,
    });
  }
}