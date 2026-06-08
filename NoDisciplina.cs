public class NoDisciplina
{
    public string nome;
    public int periodo;
    public int cargaHoraria;
    public string professorResponsavel;
    public NoDisciplina prox;

    public NoDisciplina(string Nome, int Periodo, int CargaHoraria, string ProfessorResponsavel)
    {
        this.nome = Nome;
        this.periodo = Periodo;
        this.cargaHoraria = CargaHoraria;
        this.professorResponsavel = ProfessorResponsavel;
        this.prox = null;
    }

    public void imprimir()
    {
        Console.WriteLine("Nome da disciplina: " + this.nome);
        Console.WriteLine("Período: " + this.periodo);
        Console.WriteLine("Carga horária: " + this.cargaHoraria);
        Console.WriteLine("Professor responsável: " + this.professorResponsavel);
        Console.WriteLine("-------------------------");
    }
}