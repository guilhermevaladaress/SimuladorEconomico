namespace ConsoleApp1.Models
{
    public class Comercio
    {
        public decimal Caixa { get; set; }
        public Empregado Empregados { get; set; }

        public decimal PrecoVenda = 203m;

        public Comercio(decimal caixaInicial)
        {
            Caixa = caixaInicial;
            Empregados = new Empregado(250, 7500m);
        }
    }
}
