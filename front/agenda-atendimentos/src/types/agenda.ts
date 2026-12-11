export interface AgendamentoResponse {
  agendamentoId: number;
  clienteId: number;
  nomeCliente: string;
  servicoId: number;
  nomeServico: string;
  horarioInicio: string;
  horarioFim: string;
  valorAtendimento: number;
  statusAgendamento: number;
  statusDescricao: string;
}

export interface CriarAgendamentoRequest {
  clienteId: number;
  servicoId: number;
  horarioInicio: string;
}

export interface AtualizarStatusAgendamentoRequest {
  statusAgendamento: number;
}

export interface ClienteResponse {
  clienteId: number;
  nomeCliente: string;
  telefone: string;
}

export interface CriarClienteRequest {
  nomeCliente: string;
  telefone: string;
}

export interface AtualizarClienteRequest {
  nomeCliente: string;
  telefone: string;
}

export interface ServicoResponse {
  servicoId: number;
  nomeServico: string;
  duracaoMinutos: number;
  preco: number;
}

export interface CriarServicoRequest {
  nomeServico: string;
  duracaoMinutos: number;
  preco: number;
}

export interface AtualizarServicoRequest {
  nomeServico: string;
  duracaoMinutos: number;
  preco: number;
}

export interface ResponseExpediente {
  id: number;
  profissionalId: number;
  diaSemana: number;
  diaSemanaDescricao: string;
  horaInicio: string;
  horaFim: string;
}

export interface RequestCriarExpediente {
  diaSemana: number;
  horaInicio: string;
  horaFim: string;
}

export interface RequestAtualizarExpediente {
  horaInicio: string;
  horaFim: string;
}
export interface FaturamentoMensalResponse {
  mes: number;
  ano: number;
  valorTotal: number;
  quantidadeAtendimentosConcluidos: number;
}