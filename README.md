# Sistema de Alunos e Cursos com LINQ

Sistema de console em C# para gerenciar alunos e cursos, feito para praticar LINQ.

## Funcionalidades

- Listar todos os alunos com seus cursos (Left Join com `GroupJoin` e `DefaultIfEmpty`)
- Listar alunos sem curso (`Where` + `Any`)
- Buscar aluno por nome (`Contains` + `ToLower`)
- Estatísticas: total, média de idade e aluno mais velho (`Count`, `Average`, `OrderByDescending`)
- Cadastrar novo aluno com nome, idade, email e curso opcional (`Max` + `Add`)

## Como rodar

```bash
dotnet run
