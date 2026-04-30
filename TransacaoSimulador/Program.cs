using Shared;
using System.Net.Http.Json;
using TransacaoSimulador.Data;

using (var db = new AppDbContext())
{
    db.Database.EnsureCreated();
}


var http = new HttpClient();
int index = 0;
while (true)
{

    string[] categorias = {"Alimentação", "Transporte", "Moradia", "Saúde", "Lazer", "Recebimento"};

    string[] tipos = { "PIX", "Cartão de Crédito", "Cartão de Débito", "Dinheiro", "Boleto", "TED"};
    string[] titulos = {"Amazon","João Silva","Mercado Central","Netflix","Maria Fernandes","Farmácia São João","Apple","Carlos Eduardo","Lojas Renner","Padaria do Zé"};

    var dto = new TransacaoSimulador.DTOs.TransacaoDTO
    {
        Titulo = titulos[new Random().Next(titulos.Length)],
        Valor = new Random().Next(1, 1000),
        Data = DateTime.Now,
        Tipo = tipos[new Random().Next(tipos.Length)],
        Categoria = categorias[new Random().Next(categorias.Length)]
    };



    try
    {
        var response = await http.PostAsJsonAsync("http://localhost:5293/api/v1/transacoes", dto);

        if (!response.IsSuccessStatusCode)
        {
            var errorMessage = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Erro: {response.StatusCode} - {errorMessage}");
        }
        else
        {
            Console.WriteLine($"Transação enviada com sucesso: {dto.Valor} em {dto.Data}");

            var dados = await response.Content.ReadFromJsonAsync<TransacaoData>();
            if (dados != null)
            {
                var itens = new TransacaoData
                {
                    Id = dados.Id,
                    Titulo = dados.Titulo,
                    Valor = dados.Valor,
                    Data = dados.Data,
                    Tipo = dados.Tipo,
                    Categoria = dados.Categoria
                };
                
                using (var db = new AppDbContext())
            {
                db.Transacao.Add(itens);
                db.SaveChanges();

            }
            }

           
        }
     }
    catch (Exception ex)
    {
        Console.WriteLine($"Erro ao enviar transação: {ex.Message}");
    }
    await Task.Delay(10000);

}
