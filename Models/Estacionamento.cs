using System.Text.RegularExpressions;

namespace DesafioFundamentos.Models
{
    public class Estacionamento
    {
        private decimal precoInicial = 0;
        private decimal precoPorHora = 0;
        private List<string> veiculos = new List<string>();

        public Estacionamento(decimal precoInicial, decimal precoPorHora)
        {
            this.precoInicial = precoInicial;
            this.precoPorHora = precoPorHora;
        }

        public bool VeiculoJaEstacionado(string placa)
        {
            foreach (var veiculo in veiculos)
            {
                if (veiculo.ToUpper() == placa.ToUpper())
                {
                    return true;
                }
            }
            return false;
        }

        public void AdicionarVeiculo()
        {
            Console.WriteLine("Digite a placa do veículo para estacionar:");
            string placa = Console.ReadLine();
            while (!ValidarPlaca(placa))
            {
                Console.WriteLine($"Placa:{placa} inválida");
                Console.WriteLine("Digite uma placa de veiculo valida:");
                placa = Console.ReadLine();
            }

            while (veiculos.Any(x => x.ToUpper() == placa.ToUpper()))
            {
                Console.WriteLine($"Veiculo  de PLACA:{placa}  já esta estacionado");
                Console.WriteLine("Digite uma placa de veiculo valida:");
                Console.WriteLine("Ou digite 0 para sair");
                placa = Console.ReadLine();
                if (placa == "0")
                {
                    return;
                }
            }
            veiculos.Add(placa);
            Console.WriteLine("Veiculo Cadastrado com sucesso\n");
            return;
        }

        public void RemoverVeiculo()
        {
            Console.WriteLine("Digite a placa do veículo para remover:");
            string placa = Console.ReadLine();

            while (!veiculos.Any(x => x.ToUpper() == placa.ToUpper()))
            {
                Console.WriteLine($"Desculpe, o veículo de PLACA:{placa} não está estacionado aqui. Confira se digitou a placa corretamente. Você digitou {placa}");
                Console.WriteLine("Digite uma placa valida:");
                placa = Console.ReadLine();
            }
            // Verifica se o veículo existe
            if (veiculos.Any(x => x.ToUpper() == placa.ToUpper()))
            {
                Console.WriteLine("Digite a quantidade de horas que o veículo permaneceu estacionado:");

                int horas = int.Parse(Console.ReadLine());
                decimal valorTotal = precoInicial + precoPorHora * horas;

                veiculos.Remove(placa);

                Console.WriteLine($"O veículo de PLACA:{placa} foi removido e o preço total foi de: R$ {valorTotal}");
                return;
            }
        }

        public void ListarVeiculos()
        {
            if (veiculos.Any())
            {
                Console.WriteLine("Os veículos estacionados são:");
                foreach (var veiculo in veiculos)
                {
                    Console.WriteLine(veiculo);
                }
                Console.WriteLine("\n");
            }
            else
            {
                Console.WriteLine("Não há veículos estacionados.\n");
            }
        }

        public bool ValidarPlaca(string placa)
        {
            placa= placa.Trim();
            string padrao = @"^(?:[A-Z]{3}[0-9][0-9A-Z][0-9]{2}|[A-Z]{3}-?[0-9]{4})$";
            return Regex.IsMatch(placa.ToUpper(), padrao);
        }
    }
}
