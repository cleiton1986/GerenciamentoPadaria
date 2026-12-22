# GerenciamentoPadaria

API .NET para gerenciamento de padaria, organizada em arquitetura em camadas e com testes automatizados.

## Sobre o projeto

Aplicação de CRUD para o gerenciamento de uma padaria, separando responsabilidades entre apresentação, aplicação, domínio e acesso a dados.

## Arquitetura

- `GerenciadorPadaria.AppService` — serviços de aplicação
- `GerenciadorPadaria.Repository` — repositórios e acesso a dados
- `GerenciadorPadaria.Teste` e `GerenciadorPadaria.Tests` — testes automatizados

## Tecnologias

- C# e .NET

## Como executar

```bash
git clone https://github.com/cleiton1986/GerenciamentoPadaria.git
```

Abra a solução `GerenciamentoPadaria.sln` no Visual Studio e execute o projeto da API.
