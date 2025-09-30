namespace DesafioFinal
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Bem-vindo ao jogo de combate!");
            Console.Write("Digite o nome do seu personagem: ");
            string nomePersonagem = Console.ReadLine();
            Console.WriteLine();
            Console.WriteLine("Escolha a classe do seu personagem:");
            Console.WriteLine("1. Guerreiro");
            Console.WriteLine("2. Mago");
            Console.WriteLine("3. Arqueiro");
            Console.WriteLine();

            TipoClasse classePersonagem;
            while (true)
            {
                Console.Write("Digite o número da classe escolhida: ");
                string escolha = Console.ReadLine();
                if (int.TryParse(escolha, out int classeNum) && Enum.IsDefined(typeof(TipoClasse), classeNum))
                {
                    classePersonagem = (TipoClasse)classeNum;
                    break;
                }
                else
                {
                    Console.WriteLine("Escolha inválida. Tente novamente.");
                }
            }

            Personagem personagem = new Personagem(nomePersonagem, classePersonagem);
            Monstro monstro = new Monstro("Goblin", 80, 10);
            Console.WriteLine($"\n{personagem.Nome} ({personagem.Classe}) vs {monstro.Nome}\n");

            while (true)
            {
                Console.WriteLine("Escolha sua ação:");
                Console.WriteLine("1. Atacar");
                Console.WriteLine("2. Usar Poção");
                Console.Write("Digite o número da ação escolhida: ");
                string acao = Console.ReadLine();
                Console.WriteLine();
                if (int.TryParse(acao, out int acaoNum) && (acaoNum == 1 || acaoNum == 2))
                {
                    if (acaoNum == 1)
                    {
                        personagem.Atacar(monstro);
                    }
                    else if (acaoNum == 2)
                    {
                        personagem.UsarPocao();
                    }
                    if (monstro.Vida <= 0)
                    {
                        Console.WriteLine($"\n{monstro.Nome} foi derrotado! {personagem.Nome} venceu!");
                        break;
                    }
                    monstro.Atacar(personagem);
                    if (personagem.Vida <= 0)
                    {
                        Console.WriteLine($"\n{personagem.Nome} foi derrotado! {monstro.Nome} venceu!");
                        break;
                    }
                }
                else
                {
                    Console.WriteLine("Ação inválida. Tente novamente.\n");
                }
            }
            Console.WriteLine("Fim do jogo. Obrigado por jogar!");
        }
    }
}
