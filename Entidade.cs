namespace DesafioFinal
{
    public abstract class Entidade : ICombate
    {
        public string Nome { get; }
        public int Vida { get; protected set; }

        public Entidade(string nome, int vida)
        {
            Nome = nome;
            Vida = vida;
        }

        public void tomarPocao()
        {
            Vida += 20;
            if (Vida > 100) Vida = 100;
        }
        public void ReceberDano(int dano)
        {
            Vida -= dano;
            if (Vida < 0) Vida = 0;
        }

        public abstract void Atacar(ICombate alvo);
    }
}
