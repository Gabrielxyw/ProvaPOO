using System;
using System.Globalization;
using System.Text;

namespace ProvaVeiculos
{
    internal static class Manager
    {
        private static readonly CultureInfo Culture = new CultureInfo("pt-BR");

        private const int MinOnibus = 2;
        private const int MinCaminhao = 2;

        private static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== Cadastro e Relatório de Aluguel de Veículos ===\n");
            Console.ResetColor();

            int anoAtual = DateTime.Now.Year;

            int capacidade = LerInteiro("Informe o tamanho do vetor (mínimo 4): ", 4, null);
            Veiculo[] vetor = new Veiculo[capacidade];
            int usados = 0;

            int qtOnibus = 0, qtCaminhao = 0;

            while (usados < capacidade)
            {
                int restantes = capacidade - usados;
                int faltaOnibus = Math.Max(0, MinOnibus - qtOnibus);
                int faltaCaminhao = Math.Max(0, MinCaminhao - qtCaminhao);

                bool somenteOnibus = (restantes == faltaOnibus && faltaOnibus > 0);
                bool somenteCaminhao = (restantes == faltaCaminhao && faltaCaminhao > 0);

                Console.Clear();
                DesenharTelaCadastro(usados + 1, capacidade, qtOnibus, qtCaminhao, faltaOnibus, faltaCaminhao, restantes, somenteOnibus, somenteCaminhao);

                int tipo;
                if (somenteOnibus)
                {
                    // força ônibus
                    tipo = 1;
                }
                else if (somenteCaminhao)
                {
                    // força caminhão
                    tipo = 2;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("Escolha o tipo [1-2] ou 0 para finalizar: ");
                    Console.ResetColor();
                    tipo = LerInteiroSemPrompt(0, 2);
                    if (tipo == 0) break;

                    // Bloqueio preventivo para não inviabilizar mínimos
                    if (tipo == 1 && (restantes - 1) < faltaCaminhao)
                    {
                        Aviso("Esta escolha impediria cumprir o mínimo de caminhões. Adicione caminhões agora.");
                        continue;
                    }
                    if (tipo == 2 && (restantes - 1) < faltaOnibus)
                    {
                        Aviso("Esta escolha impediria cumprir o mínimo de ônibus. Adicione ônibus agora.");
                        continue;
                    }
                }

                // Entrada dos dados
                Console.Write("\nPlaca: ");
                string placa = LerNaoVazioSemPrompt().ToUpper();
                int ano = LerInteiro("Ano (<= " + anoAtual + "): ", 1900, anoAtual);

                if (tipo == 1)
                {
                    int assentos = LerInteiro("Quantidade de assentos: ", 1, null);
                    vetor[usados++] = new Onibus(placa, ano, assentos);
                    qtOnibus++;
                }
                else
                {
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Selecione o tipo de caminhão pelo número de eixos:");
                    Console.ResetColor();
                    Console.WriteLine("  1) 2 eixos  - Toco");
                    Console.WriteLine("  2) 3 eixos  - Truck");
                    Console.WriteLine("  3) 4 eixos  - Carreta simples");
                    Console.WriteLine("  4) 5 eixos  - Carreta LS");
                    Console.WriteLine("  5) 6 eixos  - Bitrem/Rodotrem");

                    int opcao = LerInteiro("Escolha uma opção (1 a 5): ", 1, 5);
                    int eixos;
                    switch (opcao)
                    {
                        case 1: eixos = 2; break;
                        case 2: eixos = 3; break;
                        case 3: eixos = 4; break;
                        case 4: eixos = 5; break;
                        default: eixos = 6; break;
                    }

                    vetor[usados++] = new Caminhao(placa, ano, eixos);
                    qtCaminhao++;
                }
            }

            // Garantia final dos mínimos
            if (qtOnibus < MinOnibus || qtCaminhao < MinCaminhao)
            {
                Console.WriteLine();
                Aviso(string.Format("É obrigatório cadastrar ao menos {0} ônibus e {1} caminhões.\nVocê cadastrou: Ônibus={2}, Caminhões={3}.",
                                    MinOnibus, MinCaminhao, qtOnibus, qtCaminhao));
                Pausa();
                return;
            }

            // Relatório
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== Relatório de Aluguel Diário ===");
            Console.ResetColor();
            Console.WriteLine("Ano atual considerado: {0}\n", anoAtual);

            for (int i = 0; i < usados; i++)
            {
                Veiculo v = vetor[i];
                double diaria = v.AluguelDiario(anoAtual);

                // Cor diferenciada por tipo
                if (v is Onibus) Console.ForegroundColor = ConsoleColor.Green;
                else Console.ForegroundColor = ConsoleColor.Magenta;

                Console.WriteLine("{0,2}. {1}", i + 1, v.ToString());
                Console.ResetColor();
                Console.WriteLine("    Diária calculada: {0}", diaria.ToString("C", Culture));
            }

            Console.WriteLine("\nFim do relatório.");
            Pausa();
        }


        private static void DesenharTelaCadastro(int indice, int capacidade, int qtOnibus, int qtCaminhao,
                                                 int faltaOnibus, int faltaCaminhao, int restantes,
                                                 bool somenteOnibus, bool somenteCaminhao)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("CADASTRO DE FROTA");
            Console.ResetColor();
            Console.Write("  •  ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("[{0}/{1}]", indice, capacidade);
            Console.ResetColor();

            Linha();

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Resumo atual");
            Console.ResetColor();
            Console.Write("  ├─ ");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("Ônibus");
            Console.ResetColor();
            Console.WriteLine("................. {0}", qtOnibus);
            Console.Write("  └─ ");
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Write("Caminhões");
            Console.ResetColor();
            Console.WriteLine(".............. {0}", qtCaminhao);

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Regras mínimas");
            Console.ResetColor();
            Console.Write("  ├─ ");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("Ônibus (mín.)");
            Console.ResetColor();
            Console.WriteLine(".......... {0}", faltaOnibus > 0 ? MinOnibus.ToString() : MinOnibus.ToString());
            Console.Write("  └─ ");
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Write("Caminhões (mín.)");
            Console.ResetColor();
            Console.WriteLine("....... {0}", faltaCaminhao > 0 ? MinCaminhao.ToString() : MinCaminhao.ToString());

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Vagas restantes............. {0}", restantes);
            Console.ResetColor();

            Linha();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("VEÍCULO A SER CADASTRADO");
            Console.ResetColor();

            // Menu de tipo (com restrição visual quando aplicável)
            if (somenteOnibus)
            {
                Console.WriteLine("  1) Ônibus");
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("  2) Caminhão  (bloqueado: mínimos de caminhão já satisfeitos/insuficientes vagas)");
                Console.ResetColor();
            }
            else if (somenteCaminhao)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("  1) Ônibus  (bloqueado: mínimos de ônibus já satisfeitos/insuficientes vagas)");
                Console.ResetColor();
                Console.WriteLine("  2) Caminhão");
            }
            else
            {
                Console.WriteLine("  1) Ônibus");
                Console.WriteLine("  2) Caminhão");
            }

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Observações\n");
            Console.ResetColor();

            Console.Write("  • ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Quando os mínimos forem obrigatórios, opções incompatíveis serão bloqueadas.");
            Console.ResetColor();

            Linha();

            if (somenteOnibus)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("Escolha o tipo [1] ou 0 para finalizar: ");
                Console.ResetColor();
            }
            else if (somenteCaminhao)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("Escolha o tipo [2] ou 0 para finalizar: ");
                Console.ResetColor();
            }
            // quando não há restrição, o prompt padrão é impresso fora (no fluxo principal)
        }

        private static void Linha()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("────────────────────────────────────────────────────────────────────");
            Console.ResetColor();
        }

        private static void Aviso(string mensagem)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n[Aviso] " + mensagem);
            Console.ResetColor();
            PausaProsseguir();
        }

        

        private static string LerNaoVazio(string label)
        {
            while (true)
            {
                Console.Write(label);
                string s = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(s)) return s.Trim();
                Console.WriteLine("Valor inválido. Tente novamente.");
            }
        }

        private static string LerNaoVazioSemPrompt()
        {
            while (true)
            {
                string s = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(s)) return s.Trim();
                Console.WriteLine("Valor inválido. Tente novamente.");
                Console.Write("> ");
            }
        }

        private static int LerInteiro(string label, int? min, int? max)
        {
            while (true)
            {
                Console.Write(label);
                string s = Console.ReadLine();
                int val;
                if (int.TryParse(s, out val))
                {
                    if ((min == null || val >= min.Value) && (max == null || val <= max.Value))
                        return val;
                }
                Console.WriteLine("Valor inválido. Tente novamente.");
            }
        }

        private static int LerInteiroSemPrompt(int? min, int? max)
        {
            while (true)
            {
                string s = Console.ReadLine();
                int val;
                if (int.TryParse(s, out val))
                {
                    if ((min == null || val >= min.Value) && (max == null || val <= max.Value))
                        return val;
                }
                Console.Write("Valor inválido. ");
                Console.Write("Escolha o tipo [1-2] ou 0 para finalizar: ");
            }
        }

        private static void Pausa()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\nPressione qualquer tecla para sair...");
            Console.ResetColor();
            Console.ReadKey(true);
        }

        private static void PausaProsseguir()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ResetColor();
            Console.ReadKey(true);
        }
    }
}
