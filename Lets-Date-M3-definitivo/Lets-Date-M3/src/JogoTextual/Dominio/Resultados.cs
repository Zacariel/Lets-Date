namespace JogoTextual.Dominio
{
    // Resultados devolvidos pelas classes de regras. As telas só leem esses
    // resultados para decidir o que mostrar, sem repetir a lógica das regras.

    public class ResultadoFlerte
    {
        public bool Permitido { get; set; }
        public int Dado { get; set; }
        public int Variacao { get; set; }
        public string Fala { get; set; } = string.Empty;
    }

    public enum MotivoConvite
    {
        Aceito,
        InteresseBaixo,
        RecusadoNoSorteio
    }

    public class ResultadoConvite
    {
        public bool Aceito => Motivo == MotivoConvite.Aceito;
        public MotivoConvite Motivo { get; set; }

        /// Número sorteado de 1 a 100 (0 quando não houve sorteio).
        public int Sorteio { get; set; }

        /// Loja cujo desconto foi liberado com este convite (se houver).
        public LojaNpc? DescontoLiberado { get; set; }
    }

    public enum ResultadoCompra
    {
        Sucesso,
        SemDinheiro,
        ItemInexistente
    }

    public enum ResultadoCompraConversa
    {
        Sucesso,
        NomeIncorreto,
        JaComprouHoje,
        LimiteAtingido,
        SemDinheiro,
        Cancelada
    }

    public enum ResultadoUsoItem
    {
        Sucesso,
        NaoPossui,
        NaoUsavelAgora,
        JaUsado,
        SemEfeito
    }

    public class ResultadoEncontro
    {
        public int Satisfacao { get; set; }
        public AvaliacaoEncontro Avaliacao { get; set; }
        public bool RoupaCerta { get; set; }
        public bool PresenteCerto { get; set; }
        public bool LocalCerto { get; set; }
        public int PenalidadeEncontrosExtras { get; set; }

        /// pontos perdidos por repetir presente ou lugar com a mesma pessoa.
        public int PenalidadeRepeticao { get; set; }
        public int Bonus { get; set; }
        
        /// Pontos que o presente deu (ou tirou) neste encontro.
        public int PontosPresente { get; set; }
    }
    
    /// Resultado da avaliação do presente: a reação do NPC e quantos pontos valeu.
    public class AvaliacaoPresente
    {
        public ReacaoPresente Reacao { get; set; }
        public int Pontos { get; set; }

        /// Quantas vezes esse mesmo presente já tinha sido dado para esse NPC antes.
        public int VezesRepetido { get; set; }
    }
}
