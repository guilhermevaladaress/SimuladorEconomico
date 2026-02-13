namespace ConsoleApp1.Models
{
    public class Empregado
    {
        public int Quantidade { get; set; }
        public decimal Salario { get; set; }

        public Empregado(int quantidade, decimal salario)
        {
            Quantidade = quantidade;
            Salario = salario;
        }

        public decimal TotalSalarios()
        {
            return Quantidade * Salario;
        }
    }
}
