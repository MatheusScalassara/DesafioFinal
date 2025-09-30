namespace DesafioFinal
{
    public interface ICombate
    {
        public string Nome { get; }

        public int Vida { get; }

        public void Atacar(ICombate alvo);

        public void ReceberDano(int dano, int Vida, int ataque)
        {

        }

        void ReceberDano(int ataque);
    }
}
