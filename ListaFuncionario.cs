public class ListaFuncionario
{
    public NoFuncionario inicio;
    public NoFuncionario fim;

    public ListaFuncionario()
    {
        this.inicio = null;
        this.fim = null;
    }

    public Boolean estaVazia()
    {
        if (inicio == null && fim == null)
        {
            return true;
        }

        return false;
    }

    public void inserirInicio(string Nome, int Idade, string Telefone, double Salario)
    {
        NoFuncionario novoNo = new NoFuncionario(Nome, Idade, Telefone, Salario);

        if (this.estaVazia())
        {
            this.inicio = novoNo;
            this.fim = novoNo;
        }
        else
        {
            novoNo.prox = this.inicio;
            this.inicio = novoNo;
        }
    }

    public void inserirFim(string Nome, int Idade, string Telefone, double Salario)
    {
        NoFuncionario novoNo = new NoFuncionario(Nome, Idade, Telefone, Salario);

        if (this.estaVazia())
        {
            this.inicio = novoNo;
            this.fim = novoNo;
        }
        else
        {
            this.fim.prox = novoNo;
            this.fim = novoNo;
        }
    }

    public Boolean buscar(string Nome)
    {
        NoFuncionario noAtual = this.inicio;

        while (noAtual != null)
        {
            if (noAtual.nome == Nome)
            {
                return true;
            }

            noAtual = noAtual.prox;
        }

        return false;
    }

    public void removerInicio()
    {
        if (this.estaVazia())
        {
            Console.WriteLine("Lista vazia!");
            return;
        }

        if (this.inicio == this.fim)
        {
            this.inicio = null;
            this.fim = null;
            return;
        }

        this.inicio = this.inicio.prox;
    }

    public void removerFim()
    {
        if (this.estaVazia())
        {
            Console.WriteLine("Lista vazia!");
            return;
        }

        if (this.inicio == this.fim)
        {
            this.inicio = null;
            this.fim = null;
            return;
        }

        NoFuncionario noAtual = this.inicio;

        while (noAtual.prox != this.fim)
        {
            noAtual = noAtual.prox;
        }

        noAtual.prox = null;
        this.fim = noAtual;
    }

    public void percurso()
    {
        NoFuncionario noAtual = this.inicio;

        while (noAtual != null)
        {
            noAtual.imprimir();
            noAtual = noAtual.prox;
        }
    }
}