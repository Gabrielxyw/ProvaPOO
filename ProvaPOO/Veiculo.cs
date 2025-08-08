using System;

namespace ProvaVeiculos
{
    public abstract class Veiculo
    {
        protected Veiculo(string placa, int ano)
        {
            if (string.IsNullOrWhiteSpace(placa))
                throw new ArgumentNullException("placa");

            Placa = placa.Trim().ToUpper();
            Ano = ano;
        }

        public string Placa { get; private set; }
        public int Ano { get; private set; }

        public abstract double AluguelDiario(int anoAtual);

        public override string ToString()
        {
            return string.Format("{0} | Placa: {1} | Ano: {2}",
                GetType().Name, Placa, Ano);
        }
    }
}
