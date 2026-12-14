# Learning Roadmap — C#/.NET Backend Developer

## Objetivo

Desenvolver as competências técnicas necessárias para atuar como desenvolvedor backend pleno utilizando C# e .NET.

O aprendizado será realizado por meio da construção incremental do projeto Order Management System (OMS).

O roadmap combina fundamentos da linguagem, orientação a objetos, arquitetura de software, modelagem de domínio, desenvolvimento de APIs, persistência e testes automatizados.

## Diretrizes de aprendizado

- Priorizar a compreensão dos conceitos.
- Implementar o código manualmente.
- Trabalhar em pequenas etapas.
- Desenvolver autonomia na resolução de problemas.
- Realizar Code Reviews incrementais.
- Introduzir novos conceitos conforme a necessidade.
- Evitar abstrações prematuras.
- Não avançar sem validar a atividade atual.
- Priorizar qualidade em vez de velocidade de implementação.
- Relacionar os conceitos estudados com situações profissionais.
- Não utilizar inteligência artificial para implementar integralmente as funcionalidades.

## Fase 01 — Fundamentos de C# e .NET

Status: Fundamentos iniciais concluídos e em consolidação contínua.

### Plataforma .NET

- [x] SDK e Runtime.
- [x] Compatibilidade entre SDK, runtime e Target Framework.
- [x] Diagnóstico de breaking changes e retorno ao .NET 10 LTS.
- [x] Configuração de ambiente Ubuntu e Rider.
- [ ] Versionar global.json para selecionar o SDK .NET 10.
- [x] Solution e Project.
- [x] Class Library.
- [x] Arquivos csproj.
- [x] Referências entre projetos.
- [x] Namespaces.
- [x] NuGet.

### Fundamentos da linguagem

- [x] Tipos primitivos.
- [x] Classes e objetos.
- [x] Construtores.
- [x] Propriedades.
- [x] Modificadores de acesso.
- [x] Métodos estáticos e de instância.
- [x] Parâmetros opcionais.
- [x] Argumentos nomeados.
- [x] Escopo de variáveis.
- [x] Guid.
- [x] Decimal.
- [x] DateTime e UTC.
- [x] Nullable Reference Types.
- [x] Nullable Value Types.
- [x] Null-forgiving operator.
- [x] Null-Coalescing operator.
- [x] Discard operator.
- [x] Computed Properties.
- [x] Exceptions.
- [x] Try/catch.
- [x] Nameof.
- [x] Integer Overflow.
- [x] Decimal Overflow.
- [x] Checked.
- [x] Imutabilidade de strings.
- [x] Expressões lambda.
- [x] Delegates, Action e Func.
- [x] Introdução à herança e interfaces.
- [x] Introdução a Generics.
- [ ] Aplicação prática avançada de Generics.
- [x] Collections (aplicação inicial em Order).
- [x] Enums aplicados ao domínio.
- [x] LINQ aplicado ao projeto.
- [ ] Async/Await.
- [ ] CancellationToken.

## Fase 02 — Modelagem de domínio

Status: Em desenvolvimento. Product, Customer e OrderItem concluídos. Order em desenvolvimento.

### Product

- [x] Definição das responsabilidades.
- [x] Modelagem das propriedades.
- [x] Definição das invariantes.
- [x] Validação de dados.
- [x] Alterações cadastrais.
- [x] Controle de estoque.
- [x] Ativação e desativação.
- [x] Exception Safety.
- [x] Code Review.
- [x] Testes unitários.

### Customer

- [x] Definição das responsabilidades.
- [x] Modelagem das propriedades.
- [x] Validação de dados.
- [x] Normalização de nome.
- [x] Validação e normalização de e-mail.
- [x] Normalização de telefone.
- [x] Alterações cadastrais.
- [x] Exception Safety.
- [x] Idempotência.
- [x] Ativação e desativação.
- [x] Code Review.
- [x] Testes unitários.

### OrderItem

Status: Concluído — 46 casos de teste.

- [x] Definição da responsabilidade da entidade.
- [x] Relacionamento com Product.
- [x] Representação da identidade do produto.
- [x] Preservação do preço histórico.
- [x] Preservação do nome histórico.
- [x] Modelagem da quantidade.
- [x] Propriedades calculadas.
- [x] Cálculo de subtotal.
- [x] Definição das invariantes.
- [x] Implementação dos comportamentos.
- [x] Exception Safety.
- [x] Idempotência.
- [x] Proteção contra overflow de decimal.
- [x] Code Review.
- [x] Testes unitários.

### Order

Atividade atual — Etapa 04. Próximo passo: testes e revisão de ChangeItemQuantity.

- [x] Definição da responsabilidade da entidade.
- [x] Relacionamento com Customer.
- [x] Composição de OrderItem.
- [x] Collections e Generics.
- [ ] Encapsulamento de coleções e proteção contra alteração direta dos itens.
- [x] Adição de itens.
- [x] Remoção de itens.
- [ ] Alteração de quantidades (implementada; testes e revisão pendentes).
- [x] Cálculo do valor total e proteção contra overflow nas operações já testadas.
- [x] LINQ.
- [x] Modelagem de status utilizando Enums.
- [ ] Transições de estado.
- [ ] Regras para cancelamento.
- [ ] Validação de clientes ativos.
- [ ] Distribuição das responsabilidades de estoque.
- [ ] Exception Safety e idempotência das operações aplicáveis.
- [ ] Code Review.
- [ ] Testes unitários.

### Conceitos de domínio

- [x] Encapsulamento.
- [x] Abstração.
- [x] Invariantes de domínio.
- [x] Rich Domain Model.
- [x] Anemic Domain Model.
- [x] Separação de responsabilidades.
- [x] Fail Fast.
- [x] Early Return.
- [x] DRY.
- [x] YAGNI.
- [x] Exception Safety.
- [x] Idempotência.
- [x] Normalização de dados.
- [x] Validação local e externa.
- [x] Associação entre entidades.
- [ ] Composição entre entidades.
- [x] Entity Identity.
- [x] Snapshot de informações históricas.
- [x] Imutabilidade parcial.
- [x] Controle de efeitos colaterais.
- [ ] Value Objects.
- [ ] Aggregate.
- [ ] Aggregate Root.
- [ ] Avaliação da necessidade de classes base.
- [ ] Revisão arquitetural da camada Domain.

Aggregate e Aggregate Root foram introduzidos conceitualmente, mas sua aplicação prática permanece pendente.

## Fase 03 — SOLID e arquitetura

Status: Planejado.

### Princípios SOLID

- [ ] Single Responsibility Principle.
- [ ] Open/Closed Principle.
- [ ] Liskov Substitution Principle.
- [ ] Interface Segregation Principle.
- [ ] Dependency Inversion Principle.

### Arquitetura de software

- [x] Introdução à Clean Architecture.
- [ ] Direção das dependências.
- [ ] Separação entre domínio e aplicação.
- [ ] Separação entre aplicação e infraestrutura.
- [ ] Interfaces e abstrações aplicadas.
- [ ] Dependency Injection.
- [ ] Inversion of Control.
- [ ] Avaliação de Design Patterns.
- [ ] Avaliação de acoplamento e coesão.

## Fase 04 — Camada Application

Status: Planejado.

- [ ] Criação do projeto OrderManagement.Application.
- [ ] Definição das responsabilidades.
- [ ] Casos de uso.
- [ ] DTOs.
- [ ] Mapeamento entre DTOs e entidades.
- [ ] Validações da aplicação.
- [ ] Interfaces de persistência.
- [ ] Repository Pattern.
- [ ] Avaliação da necessidade de repositórios genéricos.
- [ ] Dependency Injection.
- [ ] Async/Await.
- [ ] CancellationToken.
- [ ] Tratamento de resultados e exceções.
- [ ] Testes da camada Application.

### Casos de uso previstos

- [ ] Criar produto.
- [ ] Alterar produto.
- [ ] Consultar produto.
- [ ] Listar produtos.
- [ ] Criar cliente.
- [ ] Alterar cliente.
- [ ] Consultar cliente.
- [ ] Listar clientes.
- [ ] Criar pedido.
- [ ] Adicionar item ao pedido.
- [ ] Remover item do pedido.
- [ ] Confirmar pedido.
- [ ] Cancelar pedido.
- [ ] Consultar pedido.
- [ ] Listar pedidos.

Os casos de uso poderão ser ajustados conforme as regras de negócio forem definidas.

## Fase 05 — ASP.NET Core Web API

Status: Planejado.

- [ ] Criação do projeto OrderManagement.Api.
- [ ] Fundamentos do ASP.NET Core.
- [ ] Pipeline HTTP.
- [ ] Controllers.
- [ ] Rotas.
- [ ] Model Binding.
- [ ] Métodos HTTP.
- [ ] HTTP Status Codes.
- [ ] REST.
- [ ] Request e Response.
- [ ] Dependency Injection no ASP.NET Core.
- [ ] Configuração da aplicação.
- [ ] Middlewares.
- [ ] Tratamento global de exceções.
- [ ] Problem Details.
- [ ] Validação de requisições.
- [ ] OpenAPI.
- [ ] Paginação.
- [ ] Filtros e ordenação.

## Fase 06 — Persistência e infraestrutura

Status: Planejado.

- [ ] Criação do projeto OrderManagement.Infrastructure.
- [ ] Entity Framework Core.
- [ ] Configuração de DbContext.
- [ ] DbSet.
- [ ] Mapeamento de entidades.
- [ ] Fluent API.
- [ ] PostgreSQL.
- [ ] Connection Strings.
- [ ] Migrations.
- [ ] Relacionamentos entre entidades.
- [ ] Constraints.
- [ ] Índices.
- [ ] Unicidade de e-mail.
- [ ] Implementação dos repositórios.
- [ ] Change Tracking.
- [ ] AsNoTracking.
- [ ] Loading de relacionamentos.
- [ ] Consultas eficientes.
- [ ] Transações.
- [ ] Concorrência.
- [ ] Consistência de estoque.
- [ ] Identificação de problemas de performance.

## Fase 07 — Segurança e observabilidade

Status: Planejado.

- [ ] Autenticação.
- [ ] Autorização.
- [ ] JWT.
- [ ] Claims.
- [ ] Policies.
- [ ] Password Hashing.
- [ ] Proteção de informações sensíveis.
- [ ] Configurações seguras.
- [ ] ILogger.
- [ ] Structured Logging.
- [ ] Níveis de log.
- [ ] Correlation ID.
- [ ] Diagnóstico de erros.

## Fase 08 — Testes automatizados

Status: Em desenvolvimento contínuo.

### Fundamentos

- [x] xUnit.
- [x] Fact.
- [x] Theory.
- [x] InlineData.
- [x] Diagnóstico de perda de precisão na conversão double para decimal em testes parametrizados.
- [x] Diagnóstico de incompatibilidade do analisador xUnit1010 com strings em parâmetros decimal.
- [x] Ordem expected/actual em Assert.Equal (xUnit2000).
- [x] Arrange, Act, Assert.
- [x] Test Factory.
- [x] Isolamento de testes.
- [x] Princípio FIRST.
- [x] Boundary Value Analysis.
- [x] Validação de precondições.
- [x] Assert.Throws.
- [x] Verificação de ParamName.
- [x] Assert.InRange.
- [x] Testes de idempotência.
- [x] Testes de Exception Safety.
- [x] Cobertura comportamental.
- [x] Identificação de falsos positivos.
- [x] Introdução conceitual a Mutation Testing.
- [x] Regression Testing.
- [x] Testes de preservação histórica e efeitos colaterais.
- [ ] MemberData e TheoryData (somente quando houver necessidade concreta).
- [ ] Avaliação de Test Factories compartilhadas.

### Testes avançados

- [ ] Test Doubles.
- [ ] Mocks, Stubs e Fakes.
- [ ] Testes de casos de uso.
- [ ] Testes de integração.
- [ ] Testes de persistência.
- [ ] Testes de API.
- [ ] WebApplicationFactory.
- [ ] Controle determinístico do relógio.
- [ ] Cobertura automatizada de código.
- [ ] Branch Coverage.
- [ ] Mutation Testing com ferramentas.
- [ ] Revisão da qualidade da suíte de testes.

## Fase 09 — Consolidação profissional

Status: Planejado.

- [ ] Revisão completa da arquitetura.
- [ ] Revisão das regras de negócio.
- [ ] Revisão das dependências entre projetos.
- [ ] Identificação de code smells.
- [ ] Refatorações justificadas.
- [ ] Avaliação de performance.
- [ ] Revisão de segurança.
- [ ] Revisão dos testes automatizados.
- [ ] Documentação das decisões arquiteturais.
- [ ] Simulação de entrevistas técnicas.
- [ ] Explicação das decisões tomadas no projeto.
- [ ] Avaliação das competências adquiridas.
- [ ] Identificação de lacunas para atuação como backend pleno.

## Critérios para conclusão de uma atividade

Uma atividade será considerada concluída quando:

1. Os requisitos estiverem compreendidos.
2. A implementação atender às regras de negócio.
3. O desenvolvedor conseguir explicar suas decisões.
4. O código passar por Code Review.
5. Os problemas obrigatórios forem corrigidos.
6. Os testes necessários estiverem implementados.
7. Todos os testes existentes continuarem passando.
8. O projeto compilar sem novos warnings relevantes.
9. O progresso estiver documentado.

## Observações

Este roadmap não representa um cronograma fixo.

A ordem das atividades pode ser ajustada conforme a evolução do projeto e a necessidade de novos conceitos.

O projeto é exclusivamente educacional e não contempla deploy ou infraestrutura de produção. Manter .NET 10 LTS durante o roadmap, priorizar InlineData para cenários simples e não migrar frameworks ou dependências sem justificativa técnica e aprovação do desenvolvedor.

O estado atualizado das atividades está registrado em [PROGRESS.md](PROGRESS.md).
