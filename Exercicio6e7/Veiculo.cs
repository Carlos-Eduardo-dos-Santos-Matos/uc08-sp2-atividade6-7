using System;

namespace Estacionamento
{
    public abstract class Veiculo
    {
        public string Placa { get; private set; }
        public string Marca { get; private set; }
        public string Modelo { get; private set; }

        protected DateTime Entrada { get; private set; }
        protected DateTime Saida { get; private set; }

        protected Veiculo(string placa, string marca, string modelo, DateTime entrada, DateTime saida)
        {
            Placa = placa;
            Marca = marca;
            Modelo = modelo;
            Entrada = entrada;
            Saida = saida;
        }

        public int CalcularHoras()
        {
            TimeSpan tempo = Saida - Entrada;
            return (int)Math.Ceiling(tempo.TotalHours);
        }

        public abstract decimal CalcularValor();
    }
}