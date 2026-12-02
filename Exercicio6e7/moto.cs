namespace Estacionamento
{
    public class Moto : Veiculo
    {
        private const decimal PRIMEIRA_HORA = 7m;
        private const decimal HORA_ADICIONAL = 3m;

        public Moto(string placa, string marca, string modelo, DateTime entrada, DateTime saida)
            : base(placa, marca, modelo, entrada, saida)
        {
        }

        public override decimal CalcularValor()
        {
            int horas = CalcularHoras();

            if (horas <= 1)
                return PRIMEIRA_HORA;

            return PRIMEIRA_HORA + (horas - 1) * HORA_ADICIONAL;
        }
    }
}