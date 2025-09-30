namespace DesafioFinal
{
    public class Monstro : ICombate
    {
        public string Nome { get; }
        public int Vida = 100;
        public int Ataque { get; private set; }

        int ICombate.Vida => throw new NotImplementedException();

        public Monstro(string nome, int vida, int ataque)
        {
            Nome = nome;
            Vida = vida;
            Ataque = ataque;
        }
        public void Atacar(ICombate alvo)
        {
            Console.WriteLine($"{Nome} ataca {alvo.Nome} causando {Ataque} de dano.");
            alvo.ReceberDano(Ataque);
        }
        public void ReceberDano(int dano)
        {
            Vida -= dano;
            if (Vida < 0) Vida = 0;
            Console.WriteLine($"{Nome} recebeu {dano} de dano. Vida restante: {Vida}");
        }
    }
}
