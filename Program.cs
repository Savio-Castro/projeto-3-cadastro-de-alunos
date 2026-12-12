
class Aluno
{
    public string Nome = "";
    public double Nota1;
    public double Nota2;
    public double Nota3;

    public double Media()
    {
        return (Nota1 + Nota2 + Nota3) / 3;
    }

    public string Situacao()
    {
        if (Media() >= 7) return "aprovado";
        if (Media() >= 5) return "recuperacao";
        return "reprovado";
    }
}

