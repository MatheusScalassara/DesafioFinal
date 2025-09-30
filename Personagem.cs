namespace DesafioFinal
{
    public class Personagem : Entidade
    {
        public TipoClasse Classe { get; }
        public int Ataque { get; private set; }

        public Personagem(string nome, int vida, int ataque) : base(nome, vida)
        {
            Ataque = ataque;
            Classe = TipoClasse.Guerreiro;
        }
        public Personagem(string nome, TipoClasse classe) : base(nome, 100)
        {
            Classe = classe;
            Vida = 100;
            switch (classe)
            {
                case TipoClasse.Guerreiro:
                    Ataque = 15;
                    Vida = 120;
                    break;
                case TipoClasse.Mago:
                    Ataque = 20;
                    Vida = 80;
                    break;
                case TipoClasse.Arqueiro:
                    Ataque = 18;
                    Vida = 100;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(classe), "Classe desconhecida");
            }
        }
        public override void Atacar(ICombate alvo)
        {
            Console.WriteLine($"{Nome} ({Classe}) ataca {alvo.Nome} causando {Ataque} de dano.");
            alvo.ReceberDano(Ataque);
        }

        public void UsarPocao()
        {
            tomarPocao();
            Console.WriteLine($"{Nome} usou uma poção e recuperou vida. Vida atual: {Vida}");
        }
    }
}
