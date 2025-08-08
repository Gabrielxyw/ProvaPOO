namespace ProvaVeiculos
{
    public sealed class Onibus : Veiculo
    {
        public Onibus(string placa, int ano, int assentos) : base(placa, ano)
        {
            Assentos = assentos;
        }

        public int Assentos { get; private set; }

        public override double AluguelDiario(int anoAtual)
        {
            return (30.0 * Assentos) - ((anoAtual - Ano) * 70.0);
        }

        public override string ToString()
        {
            return base.ToString() + " | Assentos: " + Assentos;
        }
    }
}
