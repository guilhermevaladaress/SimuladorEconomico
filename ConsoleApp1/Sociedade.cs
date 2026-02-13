namespace ConsoleApp1.Models
{
    public class Sociedade
    {
        public Prefeitura Prefeitura { get; set; }
        public Comercio Comercio { get; set; }
        public Industria Industria { get; set; }

        public int MesAtual { get; set; }
        public int CiclosGestao { get; set; }
        
        private const int PopulacaoAtiva = 1000;

        public Sociedade()
        {
            Prefeitura = new Prefeitura(54900000m);
            Comercio = new Comercio(100000000m);
            Industria = new Industria(500000000m);

            MesAtual = 0;
            CiclosGestao = 0;
        }

        public void Simular()
        {
            while (true)
            {
                MesAtual++;

                Console.WriteLine($"\nMÊS {MesAtual}");

                bool continua = ExecutarCicloMensal();

                if (!continua)
                    break;

                if (MesAtual % 12 == 0)
                    Console.WriteLine("Passou 1 ano");

                if (MesAtual % 48 == 0)
                {
                    CiclosGestao++;
                    Console.WriteLine($">>> Novo ciclo de gestão ({CiclosGestao})");
                }
            }

            Console.WriteLine($"\nTotal de meses: {MesAtual}");
            Console.WriteLine($"Ciclos de gestão: {CiclosGestao}");
        }

        private bool ExecutarCicloMensal()
        {
            decimal impostosIndustria = 0;
            decimal impostosComercio = 0;
            decimal impostosPopulacao = 0;

     

            if (!PodePagarIndustria()) return false;
            if (!PodePagarComercio()) return false;
            if (!PodePagarPrefeitura()) return false;

            impostosIndustria += PagarSalariosIndustria(ref impostosPopulacao);
            impostosComercio += PagarSalariosComercio(ref impostosPopulacao);
            PagarSalariosPrefeitura(ref impostosPopulacao);

    

            decimal totalBolsa = Prefeitura.TotalBolsa();

            if (Prefeitura.Caixa < totalBolsa)
            {
                Console.WriteLine("Prefeitura não conseguiu pagar benefícios.");
                return false;
            }

            Prefeitura.Caixa -= totalBolsa;

       

            int itensVendidos = PopulacaoAtiva;

            decimal receitaBruta = itensVendidos * Comercio.PrecoVenda;
            decimal impostoVendaComercio = receitaBruta * 0.38m;
            decimal receitaLiquidaComercio = receitaBruta - impostoVendaComercio;

            Comercio.Caixa += receitaLiquidaComercio;
            impostosComercio += impostoVendaComercio;

         

            decimal custoProducao = itensVendidos * Industria.CustoProducao;

            if (Industria.Caixa < custoProducao)
            {
                Console.WriteLine("Indústria não conseguiu produzir.");
                return false;
            }

            Industria.Caixa -= custoProducao;

    

            decimal valorCompraIndustria = itensVendidos * Industria.PrecoVenda;

            if (Comercio.Caixa < valorCompraIndustria)
            {
                Console.WriteLine("Comércio não conseguiu repor estoque.");
                return false;
            }

            Comercio.Caixa -= valorCompraIndustria;

            decimal impostoVendaIndustria = valorCompraIndustria * 0.18m;
            decimal valorLiquidoIndustria = valorCompraIndustria - impostoVendaIndustria;

            Industria.Caixa += valorLiquidoIndustria;
            impostosIndustria += impostoVendaIndustria;

  
            Prefeitura.Caixa += impostosIndustria + impostosComercio + impostosPopulacao;

    

            if (Industria.Caixa <= 0)
            {
                Console.WriteLine("Indústria ficou sem caixa.");
                return false;
            }

            if (Comercio.Caixa <= 0)
            {
                Console.WriteLine("Comércio ficou sem caixa.");
                return false;
            }

    

            Console.WriteLine($"Prefeitura: {Prefeitura.Caixa:C}");
            Console.WriteLine($"Comércio: {Comercio.Caixa:C}");
            Console.WriteLine($"Indústria: {Industria.Caixa:C}");

            Console.WriteLine($"Impostos pagos - Indústria: {impostosIndustria:C}");
            Console.WriteLine($"Impostos pagos - Comércio: {impostosComercio:C}");
            Console.WriteLine($"Impostos pagos - População: {impostosPopulacao:C}");

            return true;
        }



        private bool PodePagarIndustria()
        {
            decimal total = Industria.Empregados.TotalSalarios();
            decimal encargos = total * 0.61m;

            if (Industria.Caixa < total + encargos)
            {
                Console.WriteLine("Indústria não conseguiu pagar salários.");
                return false;
            }

            return true;
        }

        private bool PodePagarComercio()
        {
            decimal total = Comercio.Empregados.TotalSalarios();
            decimal encargos = total * 0.61m;

            if (Comercio.Caixa < total + encargos)
            {
                Console.WriteLine("Comércio não conseguiu pagar salários.");
                return false;
            }

            return true;
        }

        private bool PodePagarPrefeitura()
        {
            decimal total = Prefeitura.Empregados.TotalSalarios();

            if (Prefeitura.Caixa < total)
            {
                Console.WriteLine("Prefeitura não conseguiu pagar salários.");
                return false;
            }

            return true;
        }


        private decimal PagarSalariosIndustria(ref decimal impostosPopulacao)
        {
            decimal total = Industria.Empregados.TotalSalarios();

            decimal impostoEmpregado = total * 0.25m;
            decimal impostoPatronal = total * 0.61m;

            impostosPopulacao += impostoEmpregado;

            Industria.Caixa -= (total + impostoPatronal);

            return impostoPatronal;
        }

        private decimal PagarSalariosComercio(ref decimal impostosPopulacao)
        {
            decimal total = Comercio.Empregados.TotalSalarios();

            decimal impostoEmpregado = total * 0.25m;
            decimal impostoPatronal = total * 0.61m;

            impostosPopulacao += impostoEmpregado;

            Comercio.Caixa -= (total + impostoPatronal);

            return impostoPatronal;
        }

        private void PagarSalariosPrefeitura(ref decimal impostosPopulacao)
        {
            decimal total = Prefeitura.Empregados.TotalSalarios();

            decimal impostoEmpregado = total * 0.25m;

            impostosPopulacao += impostoEmpregado;

            Prefeitura.Caixa -= total;
        }
    }
}
