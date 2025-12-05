

namespace tabuleiro
{
    abstract class Peca
    {
        public Posicao posicao { get; set; }
        public Cor cor { get; protected set; }
        public int qteteMovimentos { get; protected set; }
        public Tabuleiro tab { get; protected set; }

        public Peca(Tabuleiro tab, Cor cor)
        {
            this.posicao = null;
            this.cor = cor;
            this.tab = tab;
            this.qteteMovimentos = 0;
        }

        public void incrementaQteMovimentos()
        {
            qteteMovimentos++;
        }

        public abstract bool[,] movimentosPossiveis();
    }
}
