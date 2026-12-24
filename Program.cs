namespace Exercicio;

class Program
{
    static void Main(string[] args)
    {
        var alunos = new List<Aluno>
        {
            new Aluno(1,"Lauter Eleotério",29,"lauter@gmail.com"),
            new Aluno(2,"Rachel Fernandes",34,"rachel@silva.com"),
            new Aluno(3,"Roberto Diniz",23,"roberto@diniz.com"),
            new Aluno(4,"Maria Luiza",17,"maria@gmail.com"),
            new Aluno(5,"Gabrielle Eleotério",16,"gab@gmail.com"),
            new Aluno(6,"Caio Silva",36,"silva@gmail"),
            new Aluno(7,"Mateus Souyza",20,"mateus@gmail.com")
        };

        var cursos = new List<Curso>
        {
            new Curso(1,"C# .Net FrameWork",1),
            new Curso(2,"Front-End",2),
            new Curso(3,"Analista de Dados",3),
            new Curso(4,"Desenvolvedor Full-Stack",4 )

        };
   
        while (true)
        {
            System.Console.WriteLine();
            System.Console.WriteLine("=== SISTEMA DE ALUNOS E CURSOS ===");
            System.Console.WriteLine();
            System.Console.WriteLine("1 - Listar todos os Alunos");
            System.Console.WriteLine("2 - Listar sem curso");
            System.Console.WriteLine("3 - Buscar Aluno por Nome ");
            System.Console.WriteLine("4 - Estatísticas");
            System.Console.WriteLine("5 - Cadastrar aluno");
            System.Console.WriteLine("0 - Sair");
            System.Console.WriteLine("Digite a opção desejada:");
          

            string opcao = Console.ReadLine();
            if(opcao == "0")
            {
                System.Console.WriteLine("Encerrando...");
                
                break;
                
            }
            else if(opcao == "1")
            {
                var resultado = from aluno in alunos
                                join curso in cursos
                                on aluno.idAluno equals  curso.idAluno into dadosAluno
                                from dados in dadosAluno.DefaultIfEmpty()
                                select new
                                {
                                    Nome = aluno.nomeAluno,
                                    Curso = dados?.nomeCurso ?? "Sem Registro"
                                };
                System.Console.WriteLine();
                System.Console.WriteLine("=== DADOS LISTADOS ===");
                foreach (var item in resultado)
                {
                    
                    System.Console.WriteLine($"Nome: {item.Nome} Curso: {item.Curso}");
                }
            }
            else if(opcao == "2")
            {
                var semCurso = alunos.Where(aluno => !cursos.Any(curso => curso.idAluno == aluno.idAluno));
                System.Console.WriteLine();
                foreach(var res in semCurso)
                {
                   
                    System.Console.WriteLine($"Nome: {res.nomeAluno}");
                }
            }
            else if (opcao == "3")
            {
                System.Console.WriteLine("Digete o nome...");
                string busca = Console.ReadLine();
                
                var encontrados = alunos.Where(aluno => aluno.nomeAluno.ToLower().Contains(busca.ToLower()));
                if (!encontrados.Any())
                {
                    System.Console.WriteLine("Não Emcontrado!");
                }
                else
                {
                    foreach(var x in encontrados)
                    {
                        System.Console.WriteLine($"Nome: {x.nomeAluno} Idade: {x.idadeAluno} anos");
                    }
                }
            }
            else if(opcao == "4")
            {
                System.Console.WriteLine($"Total de Alunos: {alunos.Count()}");
                System.Console.WriteLine($"Com curso: {cursos.Count()}");
                System.Console.WriteLine($"Sem Curso: {alunos.Count() - cursos.Count()}");
                System.Console.WriteLine($"Idade Média: {alunos.Average(a => a.idadeAluno):F1} anos");
                var masVelho = alunos.OrderByDescending(x => x.idadeAluno).First();
                System.Console.WriteLine($"Aluno mas Velho - Nome: {masVelho.nomeAluno} Idade: {masVelho.idadeAluno} anos");
            }
            else if(opcao == "5")
            {
                System.Console.WriteLine("Digete o nome");
                string nome = Console.ReadLine();
                System.Console.WriteLine("Digete seu E-mail");
                string email = Console.ReadLine();
                System.Console.WriteLine($"{nome} digete a sua idade por favor ");
                int idade = int.Parse(Console.ReadLine());

                int novoIdaluno = alunos.Max(a => a.idAluno) + 1;
                alunos.Add(new Aluno(novoIdaluno,nome,idade,email));
                

                System.Console.WriteLine("Digete o curso ou aperte Enter");
                string curso = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(curso))
                {
                    int novoIdcurso = cursos.Max(c => c.idCurso) +1;
                    cursos.Add(new Curso(novoIdcurso ,curso,novoIdaluno));
                }

                System.Console.WriteLine($"Aluno: {nome} Cadastrado com Sucesso! ID: {novoIdaluno}");
            }
            else
            {
                System.Console.WriteLine("Opção Inválida");
                
            }
        }
    }
}
public class Aluno
{
    public int idAluno {get; set;}
    public string nomeAluno {get;set;}
    public int idadeAluno {get;set;}
    public string nomeEmail {get;set;}

    public Aluno(int id, string nome, int idade, string email)
    {
        this.idAluno = id;
        this.nomeAluno = nome;
        this.idadeAluno = idade;
        this.nomeEmail = email;
    }
}
public class Curso
{
    public int idCurso {get;set;}
    public string nomeCurso {get;set;}
    public int idAluno {get;set;}

    public Curso(int id, string nome, int idAluno)
    {
        this.idCurso = id;
        this.nomeCurso = nome;
        this.idAluno = idAluno;
        
    }
}