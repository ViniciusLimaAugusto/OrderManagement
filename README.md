# Order Management System (OMS)

![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet)
![C%23](https://img.shields.io/badge/Language-C%23-239120)
![xUnit](https://img.shields.io/badge/Testing-xUnit-blue)
![Status](https://img.shields.io/badge/Status-In%20Development-yellow)
![Tests](https://img.shields.io/badge/Tests-215%20Passed-brightgreen)

## Sobre o projeto

Order Management System (OMS) é um projeto educacional desenvolvido em C# e .NET, com o objetivo de aprofundar conhecimentos em desenvolvimento backend, arquitetura de software, modelagem de domínio e testes automatizados.

O projeto simula um sistema de gerenciamento de pedidos, incluindo cadastro de produtos, clientes, controle de estoque e processamento de pedidos.

O foco não está apenas na entrega de funcionalidades, mas na compreensão dos fundamentos, das decisões técnicas e das boas práticas utilizadas no desenvolvimento profissional de software.

## Objetivos

- Aprofundar conhecimentos em C# e .NET.
- Evoluir tecnicamente de desenvolvedor júnior para backend pleno.
- Desenvolver habilidades de modelagem de domínio.
- Aplicar princípios de orientação a objetos.
- Compreender e implementar Clean Architecture progressivamente.
- Desenvolver APIs REST utilizando ASP.NET Core.
- Trabalhar com persistência utilizando Entity Framework Core e PostgreSQL.
- Aplicar testes unitários e testes de integração.
- Desenvolver autonomia na tomada de decisões técnicas.
- Praticar Code Reviews e refatorações conscientes.

## Metodologia de desenvolvimento

O projeto é desenvolvido incrementalmente, seguindo um ciclo de aprendizado:

1. Estudo dos conceitos necessários.
2. Definição dos requisitos e regras de negócio.
3. Modelagem da solução.
4. Implementação manual.
5. Code Review.
6. Correção dos problemas identificados.
7. Implementação de testes automatizados.
8. Validação dos comportamentos.
9. Registro do aprendizado e atualização do progresso.

As decisões arquiteturais são introduzidas conforme a necessidade do projeto, evitando abstrações prematuras e overengineering.

## Tecnologias

### Atualmente utilizadas

- C#
- .NET 10 LTS
- xUnit
- Git
- GitHub
- Visual Studio (Windows) e JetBrains Rider (Ubuntu)

A tentativa de migração para .NET 11 foi revertida devido a mudanças na conversão de double para decimal que afetaram testes parametrizados. O projeto permanece em .NET 10 LTS, priorizando estabilidade e aprendizado.

### Planejadas

- ASP.NET Core Web API
- Entity Framework Core
- PostgreSQL
- LINQ
- Dependency Injection
- OpenAPI
- Testes de integração
- Autenticação e autorização
- Logging

## Arquitetura

O projeto está sendo desenvolvido progressivamente com base nos princípios da Clean Architecture.

| Camada | Responsabilidade | Status |
|---|---|---|
| Domain | Entidades, comportamentos e regras de negócio | Em desenvolvimento |
| Application | Casos de uso e abstrações da aplicação | Planejado |
| Infrastructure | Persistência e implementações externas | Planejado |
| Api | Exposição das funcionalidades via HTTP | Planejado |
| Domain.Tests | Testes unitários das regras de domínio | Em desenvolvimento |

As camadas serão implementadas somente quando houver necessidade, permitindo compreender a responsabilidade de cada uma.

## Estrutura atual

```text
OrderManagement/
├── OrderManagement.Domain/
│   ├── Entities/
│   │   ├── Product.cs
│   │   ├── Customer.cs
│   │   ├── OrderItem.cs
│   │   └── Order.cs
│   ├── Enums/
│   │   └── OrderStatus.cs
│   └── OrderManagement.Domain.csproj
├── OrderManagement.Domain.Tests/
│   ├── Entities/
│   │   ├── ProductTests.cs
│   │   ├── CustomerTests.cs
│   │   ├── OrderItemTests.cs
│   │   └── OrderTests.cs
│   └── OrderManagement.Domain.Tests.csproj
├── docs/
│   ├── LEARNING_ROADMAP.md
│   └── PROGRESS.md
├── OrderManagement.slnx
└── README.md
```

## Funcionalidades

### Produtos

- [x] Criação de produtos.
- [x] Alteração de informações cadastrais.
- [x] Alteração de preço.
- [x] Adição de estoque.
- [x] Remoção de estoque.
- [x] Validação de estoque disponível.
- [x] Ativação e desativação.
- [x] Testes unitários.

### Clientes

- [x] Criação de clientes.
- [x] Validação de dados cadastrais.
- [x] Validação e normalização de e-mail.
- [x] Normalização de nome e telefone.
- [x] Alterações cadastrais.
- [x] Ativação e desativação.
- [x] Testes unitários.

### Itens de pedido

- [x] Modelagem de OrderItem.
- [x] Associação com Product por identificador.
- [x] Preservação histórica de nome e preço unitário.
- [x] Validação e alteração de quantidade.
- [x] Cálculo de subtotal.
- [x] Proteção contra overflow monetário.
- [x] Exception Safety e idempotência.
- [x] Testes unitários.

### Pedidos

- [x] Modelagem inicial de Order.
- [x] Adição e remoção de itens.
- [ ] Alteração de quantidades através do pedido (implementada; testes e revisão pendentes).
- [x] Cálculo do valor total.
- [ ] Controle de status.
- [ ] Validação das transições de estado.
- [ ] Integração com produtos e clientes.
- [ ] Controle de estoque associado aos pedidos.
- [ ] Testes unitários.

## Testes automatizados

O projeto utiliza xUnit para validar os comportamentos e as invariantes das entidades.

Última execução local registrada: 14/12/2026, Ubuntu 24.04, SDK 10.0.116, runtime 10.0.16: 215 testes aprovados, zero falhas e zero ignorados; build com um aviso xUnit2000. A ordem do Assert.Equal apontado foi corrigida no código publicado, mas ainda não há nova saída de build registrada.

| Entidade | Casos de teste | Status |
|---|---:|---|
| Product | 45 | Aprovado |
| Customer | 72 | Aprovado |
| OrderItem | 46 | Aprovado |
| Order | 52 | Aprovado |
| Total | 215 | Aprovado |

Os testes contemplam:

- Criação de entidades.
- Validação de entradas.
- Normalização de dados.
- Regras de negócio.
- Casos de borda e overflow.
- Idempotência.
- Exception Safety.
- Preservação do estado e de dados históricos.
- Controle de timestamps.
- Ativação e desativação.
- Cálculo de subtotais e alteração de quantidades.

O número de casos não representa uma porcentagem de cobertura de código.

## Como executar

### Pré-requisitos

- SDK compatível com .NET 10.
- Git.
- Visual Studio (Windows), JetBrains Rider (Ubuntu) ou outro editor compatível.
- Manter o SDK .NET 10 LTS em ambos os ambientes; recomenda-se versionar global.json para evitar migrações involuntárias.

### Clonar o repositório

```bash
git clone https://github.com/ViniciusLimaAugusto/OrderManagement.git
cd OrderManagement
```

### Restaurar dependências

```bash
dotnet restore
```

### Compilar

```bash
dotnet build
```

### Executar testes

```bash
dotnet test
```

## Documentação

- [Roadmap de aprendizado](docs/LEARNING_ROADMAP.md)
- [Acompanhamento do progresso](docs/PROGRESS.md)

## Status do projeto

Atualmente, o projeto está na fase de desenvolvimento da camada Domain.

As entidades Product, Customer e OrderItem estão concluídas, incluindo suas respectivas suítes de testes unitários e Code Reviews.

Order está em desenvolvimento: criação, adição e remoção de itens, total calculado e status Draft implementados. ChangeItemQuantity está implementado e aguarda testes e revisão. Depois serão trabalhadas as transições de estado e a revisão do agregado.

## Escopo

Este projeto possui finalidade exclusivamente educacional.

Não existe, neste momento, a intenção de realizar deploy, hospedagem ou disponibilização em ambiente de produção.

O desenvolvimento prioriza aprendizado, qualidade de código, fundamentos de engenharia de software e evolução profissional.

## Autor

Vinicius Lima Augusto

[GitHub](https://github.com/ViniciusLimaAugusto)
