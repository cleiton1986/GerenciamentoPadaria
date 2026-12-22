# GerenciamentoPadaria

API .NET para gerenciamento de padaria, organizada em arquitetura em camadas e com testes automatizados.

## Sobre o projeto

Aplicação de CRUD para o gerenciamento de uma padaria, separando responsabilidades entre apresentação, aplicação, domínio e acesso a dados.

## Arquitetura

- `WebApplication1` — camada de apresentação (API)
- `Application` — serviços e regras de aplicação
- `Domain` — entidades e regras de domínio
- `DataACess` — acesso a dados
- `Testes` — testes automatizados

## Tecnologias

- C# e .NET

## Como executar

```bash
git clone https://github.com/cleiton1986/GerenciamentoPadaria.git
```

Abra a solução `Padaria.sln` no Visual Studio, defina o projeto da API como projeto de inicialização e execute. Os testes ficam no projeto `Testes`.
