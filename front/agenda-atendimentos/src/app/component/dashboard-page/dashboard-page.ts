import { Component, OnInit, inject, input, output, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { finalize } from 'rxjs';
import { environment } from '../../../environments/environment';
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
  private readonly apiUrl = environment.apiUrl;
  private agendaConsultaId = 0;
  private faturamentoConsultaId = 0;

  sessao = input.required<AuthResponse>();
  sair = output<void>();
  sessaoExpirada = output<void>();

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
  enviandoAgendamento = signal(false);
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

  readonly statusOpcoes = [
    { valor: 1, label: 'Agendado' },
    { valor: 2, label: 'Concluído' },
    { valor: 3, label: 'Cancelado' },
    { valor: 4, label: 'Faltou' },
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
    const consultaId = ++this.faturamentoConsultaId;
    const [anoStr, mesStr] = this.dataFiltro().split('-');
    const ano = Number(anoStr);
    const mes = Number(mesStr);

    if (!ano || !mes) {
      this.faturamentoMensal.set(null);
      return;
    }

    this.http
      .get<FaturamentoMensalResponse>(`${this.apiUrl}/api/faturamento/mensal`, {
        params: { mes, ano },
      })
      .subscribe({
        next: (res) => {
          if (consultaId === this.faturamentoConsultaId) {
            this.faturamentoMensal.set(res);
          }
        },
        error: (err: HttpErrorResponse) => {
          if (consultaId === this.faturamentoConsultaId) {
            this.tratarErro(err);
          }
        },
      });
  }

  // ================= AGENDA =================
  buscarAgenda(): void {
    const consultaId = ++this.agendaConsultaId;
    const data = this.dataFiltro();
    if (!data) {
      this.agendamentos.set([]);
      this.carregando.set(false);
      return;
    }

    this.carregando.set(true);
    this.http
      .get<AgendamentoResponse[]>(`${this.apiUrl}/api/agendamentos`, {
        params: { data },
      })
      .subscribe({
        next: (lista) => {
          if (consultaId !== this.agendaConsultaId) {
            return;
          }

          this.agendamentos.set(lista);
          this.carregando.set(false);
        },
        error: (err: HttpErrorResponse) => {
          if (consultaId === this.agendaConsultaId) {
            this.tratarErro(err);
          }
        },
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
    if (this.enviandoAgendamento()) {
      return;
    }

    const data = this.dataFiltro();
    if (!data) {
      this.mensagem.set({ tipo: 'erro', texto: 'Selecione uma data para agendar.' });
      return;
    }

    if (
      !this.clientes().some((c) => c.clienteId === this.novoAgendamentoClienteId) ||
      !this.servicos().some((s) => s.servicoId === this.novoAgendamentoServicoId) ||
      !this.novoAgendamentoHora
    ) {
      this.mensagem.set({ tipo: 'erro', texto: 'Selecione cliente, serviço e horário.' });
      return;
    }

    const payload: CriarAgendamentoRequest = {
      clienteId: this.novoAgendamentoClienteId,
      servicoId: this.novoAgendamentoServicoId,
      horarioInicio: `${data}T${this.novoAgendamentoHora}:00`,
    };

    this.enviandoAgendamento.set(true);
    this.http
      .post<AgendamentoResponse>(`${this.apiUrl}/api/agendamentos`, payload)
      .pipe(finalize(() => this.enviandoAgendamento.set(false)))
      .subscribe({
        next: () => {
          this.mensagem.set({ tipo: 'sucesso', texto: 'Atendimento agendado com sucesso! ✨' });
          this.buscarAgenda();
          this.buscarFaturamento();
        },
        error: (err: HttpErrorResponse) => this.tratarErro(err),
      });
  }

  atualizarStatus(agendamento: AgendamentoResponse, novoStatus: number): void {
    const statusAnterior = agendamento.statusAgendamento;

    // Deixa a lista igual ao que o seletor mostra enquanto espera o backend
    this.definirStatusNaLista(agendamento.agendamentoId, novoStatus);

    const payload: AtualizarStatusAgendamentoRequest = {
      statusAgendamento: novoStatus,
    };

    this.http
      .put(`${this.apiUrl}/api/agendamentos/${agendamento.agendamentoId}/status`, payload)
      .subscribe({
        next: () => {
          this.mensagem.set({ tipo: 'sucesso', texto: 'Status atualizado! ♡' });
          this.buscarAgenda();
          this.buscarFaturamento();
        },
        error: (err: HttpErrorResponse) => {
          // Backend recusou: o seletor volta para o status salvo
          this.definirStatusNaLista(agendamento.agendamentoId, statusAnterior);
          this.tratarErro(err);
        },
      });
  }

  private definirStatusNaLista(agendamentoId: number, status: number): void {
    this.agendamentos.update((lista) =>
      lista.map((a) =>
        a.agendamentoId === agendamentoId ? { ...a, statusAgendamento: status } : a
      )
    );
  }

  // ================= CLIENTES =================
  buscarClientes(): void {
    this.http.get<ClienteResponse[]>(`${this.apiUrl}/api/clientes`).subscribe({
      next: (lista) => {
        if (!this.novoAgendamentoClienteId && this.clientes().length === 0) {
          this.novoAgendamentoClienteId = lista[0]?.clienteId ?? 0;
        } else if (!lista.some((c) => c.clienteId === this.novoAgendamentoClienteId)) {
          this.novoAgendamentoClienteId = 0;
        }
        this.clientes.set(lista);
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
        this.clientes.update((lista) => lista.filter((cliente) => cliente.clienteId !== id));
        if (this.novoAgendamentoClienteId === id) {
          this.novoAgendamentoClienteId = 0;
        }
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
        if (!this.novoAgendamentoServicoId && this.servicos().length === 0) {
          this.novoAgendamentoServicoId = lista[0]?.servicoId ?? 0;
        } else if (!lista.some((s) => s.servicoId === this.novoAgendamentoServicoId)) {
          this.novoAgendamentoServicoId = 0;
        }
        this.servicos.set(lista);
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
        this.servicos.update((lista) => lista.filter((servico) => servico.servicoId !== id));
        if (this.novoAgendamentoServicoId === id) {
          this.novoAgendamentoServicoId = 0;
        }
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
      this.sessaoExpirada.emit();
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