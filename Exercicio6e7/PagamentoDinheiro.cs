using System;

namespace Estacionamento
{
    public class PagamentoDinheiro : IPagamento
    {
        public void FinalizarPagamento(decimal valor)
        {
            Console.WriteLine("\nPagamento em Dinheiro");
            Console.WriteLine($"Valor a pagar: R$ {valor:F2}");

            Console.Write("Digite o valor entregue: ");
            decimal entregue = decimal.Parse(Console.ReadLine());

            decimal troco = entregue - valor;

            Console.WriteLine($"Troco: R$ {troco:F2}");
        }
    }
}