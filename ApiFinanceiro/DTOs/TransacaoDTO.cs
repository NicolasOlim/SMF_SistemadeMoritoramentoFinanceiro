namespace ApiFinanceiro.DTOs
{
    public class TransacaoDTO
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public double Valor { get; set; }
        public DateTime Data { get; set; }
        public string Tipo { get; set; }
        public string Categoria { get; set; }
    }
}
