using System;
using System.Text;

namespace Estacionamento
{
    public class PagamentoPix : IPagamento
    {
        public void FinalizarPagamento(decimal valor)
        {
            const string caracteres = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            StringBuilder chave = new StringBuilder();
            Random random = new Random();

            for (int i = 0; i < 32; i++)
            {
                int indice = random.Next(caracteres.Length);
                chave.Append(caracteres[indice]);
            }

            Console.WriteLine("Pagamento via PIX");
            Console.WriteLine($"Valor a pagar: R$ {valor:F2}");
            Console.WriteLine($"Chave PIX gerada: {chave}");
            Console.WriteLine("Aguardando confirmação do pagamento...");
        }
    }
}