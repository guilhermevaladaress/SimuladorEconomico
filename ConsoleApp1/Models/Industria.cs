namespace ConsoleApp1.Models
{
    public class Industria
    {
        public decimal Caixa { get; set; }
        public Empregado Empregados { get; set; }

        public decimal CustoProducao = 42.75m;
        public decimal PrecoVenda = 75m;

        public Industria(decimal caixaInicial)
        {
            Caixa = caixaInicial;
            Empregados = new Empregado(625, 10000m);
        }
    }
}
