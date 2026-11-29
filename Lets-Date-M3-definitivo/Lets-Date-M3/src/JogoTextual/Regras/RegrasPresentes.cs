using System;
using JogoTextual.Dominio;

namespace JogoTextual.Regras
{
    /// Reação do NPC ao presente, com base no favorito dele, na personalidade e nas repetições.
    public static class RegrasPresentes
    {
        /// Descobre a reação, na ordem: sem presente, favorito, surpresa, odeia, gosta, neutro.
        public static ReacaoPresente Classificar(Npc npc, Item? item, string presenteFavorito)
        {
            if (item == null) return ReacaoPresente.SemPresente;
            if (item.Id == presenteFavorito) return ReacaoPresente.Amou;
            if (!string.IsNullOrWhiteSpace(npc.PresenteSurpresa) && item.Id == npc.PresenteSurpresa) return ReacaoPresente.Surpresa;
            if (!string.IsNullOrWhiteSpace(npc.Personalidade))
            {
                if (item.Odeiam.Contains(npc.Personalidade)) return ReacaoPresente.Odiou;
                if (item.Gostam.Contains(npc.Personalidade)) return ReacaoPresente.Gostou;
            }
            return ReacaoPresente.Neutro;
        }

        /// Sorteia os pontos da faixa da reação e tira 5 para cada vez que o mesmo presente já foi dado.
        /// Sem presente vale sempre -10 (como antes) e não sorteia nada.
        public static AvaliacaoPresente Avaliar(Npc npc, Item? item, string presenteFavorito, int vezesJaDado, IAleatorio aleatorio)
        {
            ReacaoPresente reacao = Classificar(npc, item, presenteFavorito);

            int pontos = reacao switch
            {
                ReacaoPresente.SemPresente => -Constantes.AjusteEscolha,
                ReacaoPresente.Amou or ReacaoPresente.Surpresa => aleatorio.Entre(Constantes.PresenteAmaMinimo, Constantes.PresenteAmaMaximo),
                ReacaoPresente.Gostou => aleatorio.Entre(Constantes.PresenteGostaMinimo, Constantes.PresenteGostaMaximo),
                ReacaoPresente.Odiou => aleatorio.Entre(Constantes.PresenteOdeiaMinimo, Constantes.PresenteOdeiaMaximo),
                _ => aleatorio.Entre(Constantes.PresenteNeutroMinimo, Constantes.PresenteNeutroMaximo)
            };

            int vezes = reacao == ReacaoPresente.SemPresente ? 0 : Math.Max(0, vezesJaDado);
            if (vezes > 0)
            {
                // enjoa: -5 por repetição, sem passar do pior valor possível
                pontos = Math.Max(Constantes.PresenteOdeiaMinimo, pontos - vezes * Constantes.PenalidadeRepeticao);
            }

            return new AvaliacaoPresente { Reacao = reacao, Pontos = pontos, VezesRepetido = vezes };
        }

        /// Frase mostrada no resumo do encontro.
        public static string Comentario(AvaliacaoPresente a, Npc npc)
        {
            string frase = a.Reacao switch
            {
                ReacaoPresente.SemPresente => "Você chegou de mãos vazias...",
                ReacaoPresente.Amou => $"{npc.Nome} abriu um sorriso enorme: era exatamente o que queria!",
                ReacaoPresente.Surpresa => !string.IsNullOrWhiteSpace(npc.ReacaoSurpresa)
                    ? $"{npc.Nome}: \"{npc.ReacaoSurpresa}\""
                    : $"{npc.Nome} ficou sem reação... e depois sorriu de verdade. Quem diria!",
                ReacaoPresente.Gostou => $"{npc.Nome} gostou do presente.",
                ReacaoPresente.Odiou => $"{npc.Nome} forçou um sorriso, mas claramente não gostou.",
                _ => a.Pontos > 0 ? $"{npc.Nome}: \"Ah... gostei.\""
                   : a.Pontos == 0 ? $"{npc.Nome}: \"Ah... {npc.Flexao("obrigado", "obrigada")}.\""
                   : $"{npc.Nome}: \"Ah... valeu, eu acho.\""
            };

            if (a.VezesRepetido > 0) frase += " (De novo esse presente?)";
            return frase;
        }
    }
}
