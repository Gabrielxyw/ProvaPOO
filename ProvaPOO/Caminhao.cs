namespace ProvaVeiculos
{
    public sealed class Caminhao : Veiculo
    {
        public Caminhao(string placa, int ano, int eixos) : base(placa, ano)
        {
            Eixos = eixos;
        }

        public int Eixos { get; private set; }

    
        public override double AluguelDiario(int anoAtual)
        {
            return (300.0 * Eixos) - ((anoAtual - Ano) * 50.0);
        }

        public override string ToString()
        {
            return base.ToString() + " | Eixos: " + Eixos;
        }
    }
}
