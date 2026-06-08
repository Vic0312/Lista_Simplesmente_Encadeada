public class NoFuncionario
{
    public string nome;
    public int idade;
    public string telefone;
    public double salario;
    public NoFuncionario prox;

    public NoFuncionario(string Nome, int Idade, string Telefone, double Salario)
    {
        this.nome = Nome;
        this.idade = Idade;
        this.telefone = Telefone;
        this.salario = Salario;
        this.prox = null;
    }

    public void imprimir()
    {
        Console.WriteLine("Nome: " + this.nome);
        Console.WriteLine("Idade: " + this.idade);
        Console.WriteLine("Telefone: " + this.telefone);
        Console.WriteLine("Salário: " + this.salario);
        Console.WriteLine("-------------------------");
    }
}