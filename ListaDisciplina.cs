public class ListaDisciplina
{
    public NoDisciplina inicio;
    public NoDisciplina fim;

    public ListaDisciplina()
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

    public void inserirOrdenado(string Nome, int Periodo, int CargaHoraria, string ProfessorResponsavel)
    {
        NoDisciplina novoNo = new NoDisciplina(Nome, Periodo, CargaHoraria, ProfessorResponsavel);

        if (this.estaVazia())
        {
            this.inicio = novoNo;
            this.fim = novoNo;
            return;
        }

        if (String.Compare(Nome, this.inicio.nome) < 0)
        {
            novoNo.prox = this.inicio;
            this.inicio = novoNo;
            return;
        }

        if (String.Compare(Nome, this.fim.nome) > 0)
        {
            this.fim.prox = novoNo;
            this.fim = novoNo;
            return;
        }

        NoDisciplina noAtual = this.inicio;

        while (noAtual.prox != null && String.Compare(Nome, noAtual.prox.nome) > 0)
        {
            noAtual = noAtual.prox;
        }

        novoNo.prox = noAtual.prox;
        noAtual.prox = novoNo;
    }

    public Boolean buscar(string Nome)
    {
        NoDisciplina noAtual = this.inicio;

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

    public void removerPorNome(string Nome)
    {
        if (this.estaVazia())
        {
            Console.WriteLine("Lista vazia!");
            return;
        }

        if (this.inicio.nome == Nome)
        {
            if (this.inicio == this.fim)
            {
                this.inicio = null;
                this.fim = null;
                return;
            }

            this.inicio = this.inicio.prox;
            return;
        }

        NoDisciplina noAtual = this.inicio;

        while (noAtual.prox != null && noAtual.prox.nome != Nome)
        {
            noAtual = noAtual.prox;
        }

        if (noAtual.prox == null)
        {
            Console.WriteLine("Disciplina não encontrada!");
            return;
        }

        if (noAtual.prox == this.fim)
        {
            this.fim = noAtual;
        }

        noAtual.prox = noAtual.prox.prox;
    }

    public void percurso()
    {
        NoDisciplina noAtual = this.inicio;

        while (noAtual != null)
        {
            noAtual.imprimir();
            noAtual = noAtual.prox;
        }
    }
}