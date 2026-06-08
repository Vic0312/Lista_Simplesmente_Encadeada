public class Lista{

    //Atributos
    public No inicio; //cabeça

    public No fim; //cauda

    public Lista(){
        this.inicio = null;
        this.fim = null;
    }

    public Boolean estaVazia(){
        if(inicio == null && fim == null){
            return(true); //Lista está vazia
        }
        return(false);
    }

    public void inserirInicio(int Valor){
        No novoNo = new No(Valor);

        if (this.estaVazia()){
            this.inicio = novoNo;
            this.fim = novoNo;
        }
        else{
            novoNo.prox = this.inicio;
            this.inicio = novoNo;
        }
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

    public void inserirFim(int Valor){
        No novoNo = new No(Valor);

        if(this.estaVazia()){
            this.inicio = novoNo;
            this.fim = novoNo;
        }
        else{
            this.fim.prox = novoNo;
            this.fim = novoNo;
        }
    }

    public void RemoverFim(){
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

        No noAtual = this.inicio;

        while(noAtual.prox != this.fim)
        {
            noAtual = noAtual.prox;
        }

        noAtual.prox = null;
        this.fim = noAtual;
    }

    public Boolean buscar(int chave){
        
        No noAtual = this.inicio; //Copia do inicio

        while(noAtual != null){
            if(noAtual.valor == chave) return(true); //Encontrou o elemento
            noAtual = noAtual.prox;
        }
        return(false); //Não encontrou o elemento!
    }


    public void percurso(){
        
        No noAtual = this.inicio; //Copia do inicio

        while(noAtual != null){
            Console.WriteLine(noAtual.valor + "-> ");
            noAtual = noAtual.prox;
        }
    }

    public void inserirNoMeio(int Valor)
{
    if (this.estaVazia())
    {
        this.inserirInicio(Valor);
        return;
    }
    
    if (this.inicio == this.fim)
    {
        this.inserirFim(Valor);
        return;
    }

    // Lógica para inserir exatamente após o primeiro nó
    No novoNo = new No(Valor);
    
    // O novo nó aponta para o que vinha depois do início
    novoNo.prox = this.inicio.prox;
    
    // O início agora aponta para o novo nó
    this.inicio.prox = novoNo;
}
}