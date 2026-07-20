using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using PDVnet.ControleCaixa.Business;
using PDVnet.ControleCaixa.Model;

namespace PDVnet.ControleCaixa.UI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly MovimentacaoService _service = new MovimentacaoService();
        private int? _idMovimentacaoEmEdicao;
        public MainWindow()
        {
            InitializeComponent();

            CarregarMovimentacoes();

        }
        private void btnSalvar_Click(object sender, RoutedEventArgs e)
        {
            string descricao = txtDescricao.Text.Trim();

            string? categoria = string.IsNullOrWhiteSpace(txtCategoria.Text)
                ? null
                : txtCategoria.Text.Trim();

            if (cmbTipo.SelectedIndex == -1)
            {
                MessageBox.Show("Selecione o tipo da movimentação.");
                return;
            }
            int tipo = cmbTipo.SelectedIndex == 0 ? 1 : 2;
            if (!decimal.TryParse(txtValor.Text, out decimal valor))
            {
                MessageBox.Show("Informe um valor válido.");
                return;
            }
            MovimentacaoCaixa movimentacao = new MovimentacaoCaixa
            {
                Id = _idMovimentacaoEmEdicao ?? 0,
                Descricao = descricao,
                Tipo = tipo,
                Categoria = categoria,
                Valor = valor
            };
            try
            {
                if (_idMovimentacaoEmEdicao.HasValue)
                {
                    _service.Atualizar(movimentacao);

                    MessageBox.Show("Movimentação atualizada com sucesso.");

                    _idMovimentacaoEmEdicao = null;

                    btnSalvar.Content = "Salvar";
                }
                else
                {
                    _service.Cadastrar(movimentacao);

                    MessageBox.Show("Movimentação cadastrada com sucesso.");
                }

                txtDescricao.Clear();
                txtCategoria.Clear();
                txtValor.Clear();
                cmbTipo.SelectedIndex = -1;
                CarregarMovimentacoes();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception)
            {
                MessageBox.Show("Ocorreu um erro ao cadastrar a movimentação.");
            }
        }
        private void CarregarMovimentacoes()
        {
            var movimentacoes = _service.Listar();

            dgMovimentacoes.ItemsSource = movimentacoes;

            txtTotalMovimentacoes.Text = movimentacoes.Count.ToString();

            decimal saldo = _service.CalcularSaldo();

            txtSaldo.Text = saldo.ToString("C2");

            if (!decimal.TryParse(txtSaldoMinimo.Text, out decimal saldoMinimo))
            {
                saldoMinimo = 100m;
                txtSaldoMinimo.Text = "100";
            }

            if (saldo < saldoMinimo)
            {
                txtAlertaSaldo.Text = "Saldo baixo";
            }
            else
            {
                txtAlertaSaldo.Text = "Saldo normal";
            }
        }
        private void txtSaldoMinimo_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!decimal.TryParse(txtSaldoMinimo.Text, out decimal saldoMinimo))
            {
                return;
            }

            decimal saldo = _service.CalcularSaldo();

            if (saldo < saldoMinimo)
            {
                txtAlertaSaldo.Text = "Saldo baixo";
            }
            else
            {
                txtAlertaSaldo.Text = "Saldo normal";
            }
        }
        private void btnEditar_Click(object sender, RoutedEventArgs e)
        {
            if (dgMovimentacoes.SelectedItem is not MovimentacaoCaixa movimentacao)
            {
                MessageBox.Show("Selecione uma movimentação para editar.");
                return;
            }

            _idMovimentacaoEmEdicao = movimentacao.Id;

            btnSalvar.Content = "Atualizar";

            txtDescricao.Text = movimentacao.Descricao;
            txtCategoria.Text = movimentacao.Categoria;
            txtValor.Text = movimentacao.Valor.ToString();

            cmbTipo.SelectedIndex = movimentacao.Tipo == 1 ? 0 : 1;
        }
        private void btnExcluir_Click(object sender, RoutedEventArgs e)
        {
            if (dgMovimentacoes.SelectedItem is not MovimentacaoCaixa movimentacao)
            {
                MessageBox.Show("Selecione uma movimentação para excluir.");
                return;
            }

            MessageBoxResult resultado = MessageBox.Show(
                "Tem certeza que deseja excluir esta movimentação?",
                "Confirmar exclusão",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning
            );

            if (resultado != MessageBoxResult.Yes)
            {
                return;
            }

            _service.Excluir(movimentacao.Id);

            _idMovimentacaoEmEdicao = null;

            btnSalvar.Content = "Salvar";

            txtDescricao.Clear();
            txtCategoria.Clear();
            txtValor.Clear();
            cmbTipo.SelectedIndex = -1;

            MessageBox.Show("Movimentação excluída com sucesso.");

            CarregarMovimentacoes();
        }

        private void btnFiltrar_Click(object sender, RoutedEventArgs e)
        {
            DateTime? dataInicial = dpDataInicial.SelectedDate;
            DateTime? dataFinal = dpDataFinal.SelectedDate;

            int? tipo = null;

            if (cmbFiltroTipo.SelectedIndex == 1)
            {
                tipo = 1;
            }
            else if (cmbFiltroTipo.SelectedIndex == 2)
            {
                tipo = 2;
            }

            string? categoria = string.IsNullOrWhiteSpace(txtFiltroCategoria.Text)
                ? null
                : txtFiltroCategoria.Text.Trim();

            try
            {
                var movimentacoes = _service.Filtrar(
                    dataInicial,
                    dataFinal,
                    tipo,
                    categoria);

                dgMovimentacoes.ItemsSource = movimentacoes;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnLimparFiltros_Click(object sender, RoutedEventArgs e)
        {
            dpDataInicial.SelectedDate = null;
            dpDataFinal.SelectedDate = null;
            cmbFiltroTipo.SelectedIndex = 0;
            txtFiltroCategoria.Clear();

            CarregarMovimentacoes();
        }

    }
}