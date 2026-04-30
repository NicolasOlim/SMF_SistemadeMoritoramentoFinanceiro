using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Linq.Expressions;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Shared;
using TransacaoInterface.Commands;
using TransacaoInterface.Data;
using TransacaoInterface.DTOs;

namespace TransacaoInterface.ViewModels
{
    internal class MainViewModel : BaseViewModel
    {

        public ObservableCollection<TransacaoDTO> Transacao { get; set; }

        private double _saldoTotal;
        public double SaldoTotal
        {
            get => _saldoTotal;
            set { _saldoTotal = value; OnPropertyChanged(nameof(SaldoTotal)); }
        }

        private double _totalEntradas;
        public double TotalEntradas
        {
            get => _totalEntradas;
            set { _totalEntradas = value; OnPropertyChanged(nameof(TotalEntradas)); }
        }

        private double _totalSaidas;
        public double TotalSaidas
        {
            get => _totalSaidas;
            set { _totalSaidas = value; OnPropertyChanged(nameof(TotalSaidas)); }
        }

        public ICommand CarregarTransacoesCommand { get; }

        public MainViewModel()
        {
            Transacao = new ObservableCollection<TransacaoDTO>();
            CarregarTransacoesCommand = new RelayCommand(CarregarTransacoes);
        }

        private async void CarregarTransacoes()
        {
            try
            {
                var http = new System.Net.Http.HttpClient();
                var transacoesdaApi = await http.GetFromJsonAsync<List<TransacaoDTO>>("http://localhost:5293/api/v1/transacoes");

                using (var db = new AppDbContext())
                {
                    db.Transacoes.RemoveRange(db.Transacoes);

                    if (transacoesdaApi != null)
                    {
                        var dados = transacoesdaApi.Select(dto => new TransacaoData
                        {
                            Id = dto.Id,
                            Titulo = dto.Titulo,
                            Valor = dto.Valor,
                            Data = dto.Data,
                            Tipo = dto.Tipo,
                            Categoria = dto.Categoria
                        }).ToList();

                        db.Transacoes.AddRange(dados);
                        await db.SaveChangesAsync();
                    }

                    var transacoes = db.Transacoes.ToList();

                    Transacao.Clear();
                    foreach (var t in transacoes)
                    {
                        Transacao.Add(new TransacaoDTO
                        {
                            Id = t.Id,
                            Titulo = t.Titulo,
                            Valor = t.Valor,
                            Data = t.Data,
                            Tipo = t.Tipo,
                            Categoria = t.Categoria
                        });
                    }

                    TotalEntradas = transacoes.Where(t => t.Valor > 0).Sum(t => t.Valor);
                    TotalSaidas = transacoes.Where(t => t.Valor < 0).Sum(t => t.Valor);
                    SaldoTotal = TotalEntradas - TotalSaidas;
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Erro ao carregar dados: {ex.Message}", "Erro", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }
    }
}
