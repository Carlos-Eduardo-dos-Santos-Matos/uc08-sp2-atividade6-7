using System;

namespace Estacionamento
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===== SISTEMA DE ESTACIONAMENTO =====");

            Console.WriteLine("Tipo de veículo:");
            Console.WriteLine("1 - Carro");
            Console.WriteLine("2 - Moto");

            int tipo = int.Parse(Console.ReadLine());

            Console.Write("Placa: ");
            string placa = Console.ReadLine();

            Console.Write("Marca: ");
            string marca = Console.ReadLine();

            Console.Write("Modelo: ");
            string modelo = Console.ReadLine();

            Console.Write("Horário de entrada (HH:mm): ");
            DateTime entrada = DateTime.Parse(Console.ReadLine());

            Console.Write("Horário de saída (HH:mm): ");
            DateTime saida = DateTime.Parse(Console.ReadLine());

            Veiculo veiculo;

            if (tipo == 1)
                veiculo = new Carro(placa, marca, modelo, entrada, saida);
            else
                veiculo = new Moto(placa, marca, modelo, entrada, saida);

            int horas = veiculo.CalcularHoras();
            decimal valor = veiculo.CalcularValor();

            Console.WriteLine($"\nO veículo {marca} {modelo} de placa {placa} ficou {horas} horas no estacionamento.");
            Console.WriteLine($"Valor total: R$ {valor:F2}");

            Console.WriteLine("\nForma de pagamento:");
            Console.WriteLine("1 - Cartão");
            Console.WriteLine("2 - Dinheiro");
            Console.WriteLine("3 - PIX");

            int opcao = int.Parse(Console.ReadLine());

            IPagamento pagamento;

            switch (opcao)
            {
                case 1:
                    pagamento = new PagamentoCartao();
                    break;

                case 2:
                    pagamento = new PagamentoDinheiro();
                    break;

                case 3:
                    pagamento = new PagamentoPix();
                    break;

                default:
                    Console.WriteLine("Opção inválida");
                    return;
            }

            pagamento.FinalizarPagamento(valor);

            Console.WriteLine("\nPagamento finalizado com sucesso.");
            Console.ReadLine();
        }
    }
}