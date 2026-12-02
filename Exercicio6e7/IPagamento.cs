namespace Estacionamento
{
    public interface IPagamento
    {
        void FinalizarPagamento(decimal valor);
    }
}