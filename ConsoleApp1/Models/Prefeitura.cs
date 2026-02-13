namespace ConsoleApp1.Models
{
    public class Prefeitura
    {
        public decimal Caixa { get; set; }
        public Empregado Empregados { get; set; }

        public int Beneficiarios = 1200;
        public decimal Bolsa = 793.33m;

        public Prefeitura(decimal caixaInicial)
        {
            Caixa = caixaInicial;
            Empregados = new Empregado(125, 20000m);
        }

        public decimal TotalBolsa()
        {
            return Beneficiarios * Bolsa;
        }
    }
}
