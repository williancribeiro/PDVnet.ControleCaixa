using System;
using System.Collections.Generic;
using System.Text;
using PDVnet.ControleCaixa.Data;
using PDVnet.ControleCaixa.Model;

namespace PDVnet.ControleCaixa.Business
{
    public class MovimentacaoService
    {
        private readonly MovimentacaoRepository _repository;

        public MovimentacaoService()
        {
            _repository = new MovimentacaoRepository();


        }

        public void Cadastrar(MovimentacaoCaixa movimentacao)
        {
            ValidarMovimentacao(movimentacao);

            _repository.Cadastrar(movimentacao);
        }

        public List<MovimentacaoCaixa> Listar()
        {
            return _repository.Listar();
        }

        public void Atualizar(MovimentacaoCaixa movimentacao)
        {
            if (movimentacao.Id <= 0)
            {
                throw new ArgumentException("O Id da movimentação é inválido.");
            }

            ValidarMovimentacao(movimentacao);

            _repository.Atualizar(movimentacao);
        }

        public void Excluir(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("O Id da movimentação é inválido.");
            }

            _repository.Excluir(id);
        }
        public decimal CalcularSaldo()
        {
            var movimentacoes = _repository.Listar();

            decimal saldo = 0;

            foreach (var movimentacao in movimentacoes)
            {
                if (movimentacao.Tipo == 1)
                {
                    saldo += movimentacao.Valor;
                }
                else if (movimentacao.Tipo == 2)
                {
                    saldo -= movimentacao.Valor;
                }
            }

            return saldo;
        }

        public List<MovimentacaoCaixa> Filtrar(
        DateTime? dataInicial,
        DateTime? dataFinal,
        int? tipo,
        string? categoria)
        {
            if (dataInicial.HasValue &&
            dataFinal.HasValue &&
            dataInicial.Value.Date > dataFinal.Value.Date)
            {
                throw new ArgumentException(
                    "A data inicial não pode ser maior que a data final.");
            }

            return _repository.Filtrar(
                dataInicial,
                dataFinal,
                tipo,
                categoria);
        }

        private void ValidarMovimentacao(MovimentacaoCaixa movimentacao)
        {
            if (string.IsNullOrWhiteSpace(movimentacao.Descricao))
            {
                throw new ArgumentException("A descrição é obrigatória.");
            }

            if (movimentacao.Descricao.Length > 200)
            {
                throw new ArgumentException(
                    "A descrição deve possuir no máximo 200 caracteres.");
            }

            if (movimentacao.Categoria != null &&
                    movimentacao.Categoria.Length > 100)
            {
                throw new ArgumentException(
                    "A categoria deve possuir no máximo 100 caracteres.");
            }

            if (movimentacao.Tipo != 1 && movimentacao.Tipo != 2)
            {
                throw new ArgumentException(
                    "O tipo deve ser Entrada ou Saída.");
            }

            if (movimentacao.Valor <= 0)
            {
                throw new ArgumentException(
                    "O valor deve ser maior que zero.");
            }
        }
    }
}
