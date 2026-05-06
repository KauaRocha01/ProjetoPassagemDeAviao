using System;

namespace ProjetoPassagem
{
    class Program
    {
        static Passageiro[] passageiros = new Passageiro[2];
        static int quantidade = 0;

        static void Main(string[] args)
        {
            if (!Login())
                return;

            Menu();
        }

        static bool Login()
        {
            string senhaCorreta = "123456";

            while (true)
            {
                Console.Write("Digite a senha: ");
                string senha = Console.ReadLine();

                if (senha == senhaCorreta)
                {
                    Console.WriteLine("Acesso liberado!\n");
                    return true;
                }

                Console.WriteLine("Senha incorreta!\n");
            }
        }

        static void Menu()
        {
            int opcao;

            do
            {
                Console.WriteLine("\n===== MENU =====");
                Console.WriteLine("1 - Cadastrar passagem");
                Console.WriteLine("2 - Listar passagens");
                Console.WriteLine("0 - Sair");
                Console.Write("Escolha: ");

                opcao = int.Parse(Console.ReadLine());

                switch (opcao)
                {
                    case 1:
                        Cadastrar();
                        break;

                    case 2:
                        Listar();
                        break;

                    case 0:
                        Console.WriteLine("Saindo...");
                        break;

                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }

            } while (opcao != 0);
        }

        static void Cadastrar()
        {
            if (quantidade >= 2)
            {
                Console.WriteLine("Limite atingido!");
                return;
            }

            Passageiro p = new Passageiro();

            Console.Write("Nome: ");
            p.Nome = Console.ReadLine();

            Console.Write("Origem: ");
            p.Origem = Console.ReadLine();

            Console.Write("Destino: ");
            p.Destino = Console.ReadLine();

            Console.Write("Data: ");
            p.DataViagem = Console.ReadLine();

            passageiros[quantidade] = p;
            quantidade++;

            Console.WriteLine("Cadastrado com sucesso!");
        }

        static void Listar()
        {
            if (quantidade == 0)
            {
                Console.WriteLine("Nenhum cadastro.");
                return;
            }

            for (int i = 0; i < quantidade; i++)
            {
                Console.WriteLine($"\nNome: {passageiros[i].Nome}");
                Console.WriteLine($"Origem: {passageiros[i].Origem}");
                Console.WriteLine($"Destino: {passageiros[i].Destino}");
                Console.WriteLine($"Data: {passageiros[i].DataViagem}");
            }
        }
    }

    class Passageiro
    {
        public string Nome;
        public string Origem;
        public string Destino;  
        public string DataViagem;
    }
}