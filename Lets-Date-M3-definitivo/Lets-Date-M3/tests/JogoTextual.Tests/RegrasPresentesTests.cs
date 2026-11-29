using System.Collections.Generic;
using JogoTextual.Dominio;
using JogoTextual.Regras;
using Xunit;

namespace JogoTextual.Tests
{
    public class RegrasPresentesTests
    {
        private static Npc Rafael => new Npc
        {
            Id = "rafael",
            Nome = "Rafael",
            Genero = Genero.Homem,
            Personalidade = "sofisticado",
            PresenteSurpresa = "pelucia",
            Preferencias = new PreferenciasNpc { Roupa = "elegante", Presente = "vinho", Local = "restaurante" }
        };

        private static Item Presente(string id, string[] gostam, string[] odeiam) => new Item
        {
            Id = id,
            Nome = id,
            Categoria = CategoriaItem.Presente,
            Gostam = new List<string>(gostam),
            Odeiam = new List<string>(odeiam)
        };

        private static readonly Item Vinho = Presente("vinho", new[] { "sofisticado" }, new string[0]);
        private static readonly Item Livro = Presente("livro", new[] { "sofisticado" }, new string[0]);
        private static readonly Item Jogo = Presente("jogo-tabuleiro", new string[0], new[] { "sofisticado" });
        private static readonly Item Chocolates = Presente("chocolates", new string[0], new string[0]);
        private static readonly Item Pelucia = Presente("pelucia", new string[0], new[] { "sofisticado" });

        [Fact]
        public void Favorito_SorteiaEntre10e15()
        {
            var a = RegrasPresentes.Avaliar(Rafael, Vinho, "vinho", 0, new AleatorioFixo(13));
            Assert.Equal(ReacaoPresente.Amou, a.Reacao);
            Assert.Equal(13, a.Pontos);
        }

        [Fact]
        public void PersonalidadeGosta_SorteiaEntre5e10()
        {
            var a = RegrasPresentes.Avaliar(Rafael, Livro, "vinho", 0, new AleatorioFixo(7));
            Assert.Equal(ReacaoPresente.Gostou, a.Reacao);
            Assert.Equal(7, a.Pontos);
        }

        [Fact]
        public void PersonalidadeOdeia_SorteiaEntreMenos15eMenos10()
        {
            var a = RegrasPresentes.Avaliar(Rafael, Jogo, "vinho", 0, new AleatorioFixo(-12));
            Assert.Equal(ReacaoPresente.Odiou, a.Reacao);
            Assert.Equal(-12, a.Pontos);
        }

        [Fact]
        public void Neutro_SorteiaEntreMenos5e5()
        {
            var a = RegrasPresentes.Avaliar(Rafael, Chocolates, "vinho", 0, new AleatorioFixo(3));
            Assert.Equal(ReacaoPresente.Neutro, a.Reacao);
            Assert.Equal(3, a.Pontos);
        }

        [Fact]
        public void Surpresa_GanhaDoOdeia()
        {
            var a = RegrasPresentes.Avaliar(Rafael, Pelucia, "vinho", 0, new AleatorioFixo(11));
            Assert.Equal(ReacaoPresente.Surpresa, a.Reacao);
            Assert.Equal(11, a.Pontos);
        }

        [Fact]
        public void SemPresente_ValeMenos10ESemSortear()
        {
            var aleatorio = new AleatorioFixo();
            var a = RegrasPresentes.Avaliar(Rafael, null, "vinho", 0, aleatorio);
            Assert.Equal(ReacaoPresente.SemPresente, a.Reacao);
            Assert.Equal(-10, a.Pontos);
            Assert.Equal(0, aleatorio.Usados);
        }

        [Theory]
        [InlineData(1, 10)]   // 15 - 5
        [InlineData(2, 5)]    // 15 - 10
        [InlineData(10, -15)] // não passa do pior valor
        public void Repetir_VaiEnjoando(int vezes, int esperado)
        {
            var a = RegrasPresentes.Avaliar(Rafael, Vinho, "vinho", vezes, new AleatorioFixo(15));
            Assert.Equal(esperado, a.Pontos);
            Assert.Equal(vezes, a.VezesRepetido);
        }

        [Fact]
        public void SemPersonalidade_TudoQueNaoEFavoritoENeutro()
        {
            var npc = Rafael;
            npc.Personalidade = "";
            npc.PresenteSurpresa = null;
            Assert.Equal(ReacaoPresente.Neutro, RegrasPresentes.Classificar(npc, Jogo, "vinho"));
        }

        [Fact]
        public void Encontro_UsaOsPontosDoPresente()
        {
            var r = RegrasEncontro.Calcular(Rafael, "elegante", "livro", "restaurante", 1, pontosPresente: 7);
            Assert.Equal(7, r.PontosPresente);
            Assert.Equal(97, r.Satisfacao); // 70 + 10 + 7 + 10
        }
    }
}
