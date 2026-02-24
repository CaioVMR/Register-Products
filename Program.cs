using System;
using System.Reflection;
using System.Threading.Channels;


namespace Cadastro_Produto
{
    class Program
    {
        static void Main(string[] args)
        {
            int a = -1;
            List<Produto> produto = new List<Produto>();
            Console.WriteLine("Este é o programa inicial de cadastramento de Produtos");
            Console.WriteLine("Você pode selecionar através do numero ao lado as seguintes opções:");
            
           

            while (a != 0)
            {
                Console.WriteLine("1 - Cadastrar um novo produto");
                Console.WriteLine("2 - Listar Produtos");
                Console.WriteLine("3 - Adicionar quantidade a um produto");
                Console.WriteLine("4 - Remover quantidade de um produto");
                Console.WriteLine("5 - Alterar preço de um produto");
                Console.WriteLine("6 - Calcular valor total do estoque de um produto");
                Console.WriteLine("7 - Remover Produto");
                Console.WriteLine("0 - Sair do programa");
                Console.WriteLine("Selecione uma opção:");
                a = int.Parse(Console.ReadLine());

                switch (a)
                {
                    case 0:
                        Console.WriteLine("Fim do Programa");
                        Console.WriteLine("-------------------------------------------------");
                        break;
                    case 1:
                        Console.WriteLine("Opção 1 selecionada: Cadastrar um novo produto");
                        Console.WriteLine("-------------------------------------------------");
                        Console.WriteLine("Digite o Nome do Produto");
                        string nome = Console.ReadLine();
                        Console.WriteLine("Digite o Preço do Produto");
                        decimal preco = decimal.Parse(Console.ReadLine());
                        Console.WriteLine("Digite a Quantidade do Produto");
                        int quantProduto = int.Parse(Console.ReadLine());
                        produto.Add(new Produto(nome, preco, quantProduto));
                        Console.WriteLine(produto.Last());
                        break;
                    case 2:
                        Console.WriteLine("Opção 2 selecionada: Listar produtos!");
                        Console.WriteLine("-------------------------------------------------");
                        foreach (var item in produto)
                        {
                            int i = 0;
                            Console.Write(i);
                            Console.Write(" - "+ item);
                            Console.WriteLine();
                            i++;

                            Console.WriteLine();
                            Console.WriteLine();
                            Console.WriteLine("________________________________________________");
                            Console.WriteLine();

                        }
                        break;
                    case 3:
                        Console.WriteLine("Opção 3 selecionada: Adicionar quantidade a um produto");
                        Console.WriteLine("-------------------------------------------------------");
                        Console.WriteLine("Selecione o indice do produto");
                        int x = int.Parse(Console.ReadLine());
                        Console.WriteLine("Digite a quantidade a ser acrescida: ");
                        produto[x].AddProduto(int.Parse(Console.ReadLine()));
                        break;
                    case 4:
                        Console.WriteLine("Opção 4 selecionada: Remover quantidade de um produto");
                        Console.WriteLine("-------------------------------------------------------");
                        Console.WriteLine("Selecione o indice do produto");
                        int y = int.Parse(Console.ReadLine());
                        Console.WriteLine("Digite a quantidade a ser removida: ");
                        produto[y].RmvProduto(int.Parse(Console.ReadLine()));
                        break;
                    case 5:
                        Console.WriteLine("Opção 5 selecionada: Alterar preço de um produto");
                        Console.WriteLine("-------------------------------------------------------");
                        Console.WriteLine("Selecione o indice do produto");
                        int z = int.Parse(Console.ReadLine());
                        Console.WriteLine("Digite o novo valor do produto: ");
                        produto[z].altPreço(decimal.Parse(Console.ReadLine()));
                        break;
                    case 6:
                        Console.WriteLine("Opção 6 selecionada: Calcular valor total em estoque do produto");
                        Console.WriteLine("________________________________________________________________");
                        Console.WriteLine("Selecione o indice do produto");
                        int w = int.Parse(Console.ReadLine());
                        produto[w].ValorTotal();
                        Console.WriteLine("R$ " + produto[w].ValorTotal);
                        break;
                    case 7:
                        Console.WriteLine("Opção 7 selecionada: Remover Produto");
                        Console.WriteLine("-------------------------------------------------------");
                        Console.WriteLine("Digite a sua opção:");
                        Console.WriteLine("1 - Remover pelo indice");
                        Console.WriteLine("2 - Remover pelo nome");
                        Console.WriteLine("0 - Voltar ao menu principal");
                        int b = int.Parse(Console.ReadLine());
                        switch (b)
                        {
                            case 0: 
                                Console.WriteLine("Voltando ao menu principal");
                                break;
                            case 1: Console.WriteLine("Opção 1 selecionada - Remover pelo indice");
                                int c = int.Parse(Console.ReadLine());
                                if (c < 0 || c >= produto.Count)
                                {
                                    Console.WriteLine("Índice inválido. Por favor, tente novamente.");
                                    break;
                                }
                                else
                                {
                                    produto.RemoveAt(c);
                                }
                                    break;
                            case 2: Console.WriteLine("Opção 2 selecionada - Remover pelo nome");
                                string d = Console.ReadLine();
                                var produtoToRemove = produto.FirstOrDefault(p => p.Nome == d);
                                if (produtoToRemove == null)
                                {
                                    Console.WriteLine("Produto não encontrado. Por favor, tente novamente.");
                                    break;
                                }
                                else
                                {
                                    produto.Remove(produtoToRemove);
                                }
                                    break;
                        }

                        break;







                }
            }
        }
        class Produto
        {
            public string Nome { get; set; }
            public decimal Preco { get;private set; }
            public int QuantProduto { get; private set; }

            public Produto()
            {

            }

            public Produto(string nome, decimal preco, int quantproduto)
            {
                Nome = nome;
                Preco = preco;
                QuantProduto = quantproduto;
            }

            public void AddProduto(int quantidade)
            {
                QuantProduto += quantidade;
            }

            public void RmvProduto(int quantidade)
            {
                QuantProduto -= quantidade;

            }

            public void altPreço(decimal preco)
            {
                if (preco < 0)
                {
                    Console.WriteLine("Preço não pode ser negativo.");
                    return;
                }
                else
                {
                    Preco = preco;

                }
            }

            public decimal ValorTotal()
            {
                return Preco * QuantProduto;
            }


            public override string ToString()
            {
                return $"Produto: {Nome}, Preço: {Preco}, Quantidade: {QuantProduto}";
            }

        }
    }
}