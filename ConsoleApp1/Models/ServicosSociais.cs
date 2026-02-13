namespace ConsoleApp1.Models
{
    public class ServicosSociais
    {
        public int Beneficiarios { get; set; } = 1200;
        public decimal Bolsa { get; set; } = 793.33m;

        public decimal TotalPago()
        {
            return Beneficiarios * Bolsa;
        }
    }
}
