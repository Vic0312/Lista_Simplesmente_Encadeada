
class Program
{
    static void Main(string[] args)
    {
        ListaFuncionario listaFuncionarios = new ListaFuncionario();
        ListaDisciplina listaDisciplinas = new ListaDisciplina();

        int opcao = -1;

        while (opcao != 0)
        {
            Console.WriteLine("===== MENU =====");
            Console.WriteLine("1 - Exercício 2: Funcionários");
            Console.WriteLine("2 - Exercício 3: Disciplinas");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha: ");
            opcao = int.Parse(Console.ReadLine());

            if (opcao == 1)
            {
                int opFunc = -1;

                while (opFunc != 0)
                {
                    Console.WriteLine("===== MENU FUNCIONÁRIOS =====");
                    Console.WriteLine("1 - Inserir no início");
                    Console.WriteLine("2 - Inserir no fim");
                    Console.WriteLine("3 - Buscar por nome");
                    Console.WriteLine("4 - Remover início");
                    Console.WriteLine("5 - Remover fim");
                    Console.WriteLine("6 - Percurso");
                    Console.WriteLine("0 - Voltar");
                    Console.Write("Escolha: ");
                    opFunc = int.Parse(Console.ReadLine());

                    if (opFunc == 1 || opFunc == 2)
                    {
                        Console.Write("Nome: ");
                        string nome = Console.ReadLine();

                        Console.Write("Idade: ");
                        int idade = int.Parse(Console.ReadLine());

                        Console.Write("Telefone: ");
                        string telefone = Console.ReadLine();

                        Console.Write("Salário: ");
                        double salario = double.Parse(Console.ReadLine());

                        if (opFunc == 1)
                        {
                            listaFuncionarios.inserirInicio(nome, idade, telefone, salario);
                        }
                        else
                        {
                            listaFuncionarios.inserirFim(nome, idade, telefone, salario);
                        }
                    }
                    else if (opFunc == 3)
                    {
                        Console.Write("Digite o nome: ");
                        string nome = Console.ReadLine();

                        if (listaFuncionarios.buscar(nome))
                        {
                            Console.WriteLine("Funcionário encontrado!");
                        }
                        else
                        {
                            Console.WriteLine("Funcionário não encontrado!");
                        }
                    }
                    else if (opFunc == 4)
                    {
                        listaFuncionarios.removerInicio();
                    }
                    else if (opFunc == 5)
                    {
                        listaFuncionarios.removerFim();
                    }
                    else if (opFunc == 6)
                    {
                        listaFuncionarios.percurso();
                    }
                }
            }
            else if (opcao == 2)
            {
                int opDisc = -1;

                while (opDisc != 0)
                {
                    Console.WriteLine("===== MENU DISCIPLINAS =====");
                    Console.WriteLine("1 - Inserir ordenado por nome");
                    Console.WriteLine("2 - Buscar por nome");
                    Console.WriteLine("3 - Remover por nome");
                    Console.WriteLine("4 - Percurso");
                    Console.WriteLine("0 - Voltar");
                    Console.Write("Escolha: ");
                    opDisc = int.Parse(Console.ReadLine());

                    if (opDisc == 1)
                    {
                        Console.Write("Nome da disciplina: ");
                        string nome = Console.ReadLine();

                        Console.Write("Período: ");
                        int periodo = int.Parse(Console.ReadLine());

                        Console.Write("Carga horária: ");
                        int cargaHoraria = int.Parse(Console.ReadLine());

                        Console.Write("Professor responsável: ");
                        string professor = Console.ReadLine();

                        listaDisciplinas.inserirOrdenado(nome, periodo, cargaHoraria, professor);
                    }
                    else if (opDisc == 2)
                    {
                        Console.Write("Digite o nome da disciplina: ");
                        string nome = Console.ReadLine();

                        if (listaDisciplinas.buscar(nome))
                        {
                            Console.WriteLine("Disciplina encontrada!");
                        }
                        else
                        {
                            Console.WriteLine("Disciplina não encontrada!");
                        }
                    }
                    else if (opDisc == 3)
                    {
                        Console.Write("Digite o nome da disciplina para remover: ");
                        string nome = Console.ReadLine();

                        listaDisciplinas.removerPorNome(nome);
                    }
                    else if (opDisc == 4)
                    {
                        listaDisciplinas.percurso();
                    }
                }
            }
        }
    }
}