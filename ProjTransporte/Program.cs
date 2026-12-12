using System;
using System.Linq;

namespace Transporte
{
    class Program
    {
        static readonly Empresa empresa = new();

        static void Main()
        {
            CarregarDadosIniciais();
            int opcao;
            do
            {
                Console.WriteLine($"\n===== TRANSPORTE | Jornada {(empresa.JornadaAtiva ? "INICIADA" : "encerrada")} =====");
                Console.WriteLine("0. Finalizar");
                Console.WriteLine("1. Cadastrar veículo");
                Console.WriteLine("2. Cadastrar garagem");
                Console.WriteLine("3. Iniciar jornada");
                Console.WriteLine("4. Encerrar jornada");
                Console.WriteLine("5. Liberar viagem");
                Console.WriteLine("6. Listar veículos de uma garagem");
                Console.WriteLine("7. Quantidade de viagens (origem/destino)");
                Console.WriteLine("8. Listar viagens (origem/destino)");
                Console.WriteLine("9. Quantidade de passageiros (origem/destino)");
                opcao = LerInteiro("Opção: ", 0);

                switch (opcao)
                {
                    case 0: break;
                    case 1: CadastrarVeiculo(); break;
                    case 2: CadastrarGaragem(); break;
                    case 3:
                        Console.WriteLine(empresa.IniciarJornada()
                            ? "Jornada iniciada e veículos distribuídos."
                            : "Não iniciada: jornada já ativa, ou faltam veículos/garagens (mínimo 2).");
                        break;
                    case 4: EncerrarJornada(); break;
                    case 5: LiberarViagem(); break;
                    case 6: ListarGaragem(); break;
                    case 7:
                    case 8:
                    case 9: ConsultarViagens(opcao); break;
                    default: Console.WriteLine("Opção inválida."); break;
                }
            } while (opcao != 0);
        }

        // Frota e garagens atuais (remova a chamada no Main para começar vazio)
        static void CarregarDadosIniciais()
        {
            for (int i = 1; i <= 8; i++) empresa.CadastrarVeiculo(i, 15);
            empresa.CadastrarGaragem(1, "Congonhas");
            empresa.CadastrarGaragem(2, "Guarulhos");
        }

        static void CadastrarVeiculo()
        {
            if (Bloqueado()) return;
            int id = LerInteiro("Número do veículo: ", 1);
            int lotacao = LerInteiro("Lotação (passageiros): ", 1);
            Console.WriteLine(empresa.CadastrarVeiculo(id, lotacao)
                ? "Veículo cadastrado." : "Número já cadastrado.");
        }

        static void CadastrarGaragem()
        {
            if (Bloqueado()) return;
            int id = LerInteiro("Código da garagem: ", 1);
            string nome = Ler("Nome (aeroporto): ");
            if (nome == "") Console.WriteLine("Nome obrigatório.");
            else Console.WriteLine(empresa.CadastrarGaragem(id, nome)
                ? "Garagem cadastrada." : "Código já cadastrado.");
        }

        static bool Bloqueado()
        {
            if (empresa.JornadaAtiva)
                Console.WriteLine("Encerre a jornada antes de fazer cadastros.");
            return empresa.JornadaAtiva;
        }

        static void EncerrarJornada()
        {
            var relatorio = empresa.EncerrarJornada();
            if (relatorio == null)
            {
                Console.WriteLine("Não há jornada iniciada.");
                return;
            }
            Console.WriteLine("Jornada encerrada. Passageiros por veículo:");
            relatorio.ForEach(Console.WriteLine);
        }

        static void LiberarViagem()
        {
            if (!empresa.JornadaAtiva)
            {
                Console.WriteLine("Inicie a jornada primeiro.");
                return;
            }
            var origem = PedirGaragem("Origem");
            if (origem == null) return;
            var destino = PedirGaragem("Destino");
            if (destino == null) return;

            var viagem = empresa.LiberarViagem(origem, destino);
            Console.WriteLine(viagem != null
                ? $"Veículo {viagem.Veiculo.Id} saiu com {viagem.Passageiros} passageiros."
                : "Viagem não liberada: origem igual ao destino ou garagem de origem vazia.");
        }

        static void ListarGaragem()
        {
            var g = PedirGaragem("Garagem");
            if (g == null) return;

            Console.WriteLine($"{g.Nome}: {g.Veiculos.Count} veículo(s), " +
                              $"potencial de {g.PotencialTransporte} passageiros");
            foreach (var v in g.Veiculos) // começa pelo próximo a sair
                Console.WriteLine($"  Veículo {v.Id} ({v.Lotacao} lugares)");
        }

        static void ConsultarViagens(int opcao)
        {
            var origem = PedirGaragem("Origem");
            if (origem == null) return;
            var destino = PedirGaragem("Destino");
            if (destino == null) return;

            var viagens = empresa.ViagensEntre(origem, destino);
            if (opcao == 7)
                Console.WriteLine($"Viagens: {viagens.Count}");
            else if (opcao == 9)
                Console.WriteLine($"Passageiros transportados: {viagens.Sum(v => v.Passageiros)}");
            else if (viagens.Count == 0)
                Console.WriteLine("Nenhuma viagem.");
            else
                foreach (var v in viagens)
                    Console.WriteLine($"  {v.Saida:HH:mm:ss} | Veículo {v.Veiculo.Id} | {v.Passageiros} passageiros");
        }

        // ---------- Métodos auxiliares ----------
        static Garagem? PedirGaragem(string rotulo)
        {
            foreach (var x in empresa.Garagens)
                Console.WriteLine($"  {x.Id} - {x.Nome}");
            var g = empresa.BuscarGaragem(LerInteiro($"{rotulo}: ", 1));
            if (g == null) Console.WriteLine("Garagem não encontrada.");
            return g;
        }

        static string Ler(string mensagem)
        {
            Console.Write(mensagem);
            return Console.ReadLine()?.Trim() ?? "";
        }

        static int LerInteiro(string mensagem, int minimo)
        {
            int valor;
            while (!int.TryParse(Ler(mensagem), out valor) || valor < minimo)
                Console.WriteLine("Número inválido.");
            return valor;
        }
    }
}
