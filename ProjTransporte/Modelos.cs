using System;
using System.Collections.Generic;
using System.Linq;

namespace Transporte
{
    public class Veiculo
    {
        public int Id { get; }
        public int Lotacao { get; }

        public Veiculo(int id, int lotacao)
        {
            Id = id;
            Lotacao = lotacao;
        }
    }

    public class Garagem
    {
        public int Id { get; }
        public string Nome { get; }
        public Stack<Veiculo> Veiculos { get; } = new(); // topo = próximo a sair
        public int PotencialTransporte => Veiculos.Sum(v => v.Lotacao);

        public Garagem(int id, string nome)
        {
            Id = id;
            Nome = nome;
        }
    }

    public class Viagem
    {
        public Garagem Origem { get; }
        public Garagem Destino { get; }
        public Veiculo Veiculo { get; }
        public int Passageiros { get; }
        public DateTime Saida { get; } = DateTime.Now;

        public Viagem(Garagem origem, Garagem destino, Veiculo veiculo)
        {
            Origem = origem;
            Destino = destino;
            Veiculo = veiculo;
            Passageiros = veiculo.Lotacao; // o carro só sai lotado
        }
    }

    public class Empresa
    {
        public List<Veiculo> Veiculos { get; } = new();
        public List<Garagem> Garagens { get; } = new();
        public List<Viagem> Viagens { get; } = new();
        public bool JornadaAtiva { get; private set; }

        public Garagem? BuscarGaragem(int id) => Garagens.FirstOrDefault(g => g.Id == id);

        public bool CadastrarVeiculo(int id, int lotacao)
        {
            if (JornadaAtiva || Veiculos.Any(v => v.Id == id)) return false;
            Veiculos.Add(new Veiculo(id, lotacao));
            return true;
        }

        public bool CadastrarGaragem(int id, string nome)
        {
            if (JornadaAtiva || BuscarGaragem(id) != null) return false;
            Garagens.Add(new Garagem(id, nome));
            return true;
        }

        public bool IniciarJornada()
        {
            if (JornadaAtiva || Garagens.Count < 2 || Veiculos.Count == 0) return false;

            foreach (var g in Garagens) g.Veiculos.Clear();

            // Distribui alternadamente: 1º veículo na 1ª garagem, 2º na 2ª...
            var ordenados = Veiculos.OrderBy(v => v.Id).ToList();
            for (int i = 0; i < ordenados.Count; i++)
                Garagens[i % Garagens.Count].Veiculos.Push(ordenados[i]);

            JornadaAtiva = true;
            return true;
        }

        // Gera o relatório por veículo e limpa as viagens. Retorna null sem jornada ativa.
        public List<string>? EncerrarJornada()
        {
            if (!JornadaAtiva) return null;

            var relatorio = Veiculos
                .OrderBy(v => v.Id)
                .Select(v => $"Veículo {v.Id}: " +
                    $"{Viagens.Where(x => x.Veiculo == v).Sum(x => x.Passageiros)} passageiro(s)")
                .ToList();

            Viagens.Clear();
            JornadaAtiva = false;
            return relatorio;
        }

        public Viagem? LiberarViagem(Garagem origem, Garagem destino)
        {
            if (!JornadaAtiva || origem == destino || origem.Veiculos.Count == 0) return null;

            var veiculo = origem.Veiculos.Pop();
            destino.Veiculos.Push(veiculo);

            var viagem = new Viagem(origem, destino, veiculo);
            Viagens.Add(viagem);
            return viagem;
        }

        public List<Viagem> ViagensEntre(Garagem origem, Garagem destino) =>
            Viagens.Where(v => v.Origem == origem && v.Destino == destino).ToList();
    }
}
