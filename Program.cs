var alunos = new List<Aluno>();
string opcao = "";

while (opcao != "0")
{
    Console.WriteLine("\n1 - Cadastrar | 2 - Listar | 3 -Buscar | 0 - Sair");
    Console.Write("Opcao:");
    opcao = Console.ReadLine() ?? "";

    if(opcao == "1")
    {
        var aluno = new Aluno();
        Console.Write("Nome: ");
        aluno.Nome = Console.ReadLine() ?? "";

        double nota;
        Console.Write("digite a sua Primeira Nota: ");
        while(!double.TryParse(Console.ReadLine(), out nota) || nota < 0 || nota > 10)
        {
            Console.WriteLine("Digite um número válido entre 0 e 10.");
        }
        aluno.Nota1 = nota;

        Console.Write("digite a sua Segunda Nota: ");
        while(!double.TryParse(Console.ReadLine(), out nota) || nota < 0 || nota > 10)
        {
            Console.WriteLine("Digite um número válido entre 0 e 10.");
        }
        aluno.Nota2 = nota;

        Console.Write("digite a sua Terceira Nota: ");
        while(!double.TryParse(Console.ReadLine(), out nota) || nota < 0 || nota > 10)
        {
            Console.WriteLine("Digite um número válido entre 0 e 10.");
        }
        aluno.Nota3 = nota;

        alunos.Add(aluno);
        Console.WriteLine("Cadastrado!");
    }
    else if (opcao == "2")
    {
        if (alunos.Count == 0) Console.WriteLine("Nenhum aluno cadastrado.");

        foreach (Aluno a in alunos)
            Console.WriteLine($"{a.Nome} | Media: {a.Media():F1} | {a.Situacao()}");
    }
    else if (opcao == "3")
    {
        Console.Write("Buscar nome: ");
        string busca = Console.ReadLine () ?? "";
        bool achou = false;

        foreach (Aluno a in alunos)
        {
            if (a.Nome.ToLower() == busca.ToLower())
            {
                Console.WriteLine($"{a.Nome}: {a.Nota1}, {a.Nota2}, {a.Nota3} | Media: {a.Media():F1} | {a.Situacao()}");
                achou = true;
            }
        }

        if (!achou) Console.WriteLine("Nao encontrado.");
    }
}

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

