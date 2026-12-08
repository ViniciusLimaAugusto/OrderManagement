# Development and Learning Progress — OMS

Última atualização: 08/12/2026.

## Estado atual

| Informação | Estado |
|---|---|
| Fase atual | Modelagem de domínio |
| Entidades concluídas | Product e Customer |
| Entidade atual | OrderItem |
| Testes aprovados | 117/117 |
| Testes reprovados | 0 |
| Próxima atividade | Modelagem de OrderItem |

Os resultados dos testes foram confirmados por execução local.

A quantidade de warnings da última execução não foi registrada.

## Ambiente de desenvolvimento

- Sistema operacional: Windows.
- IDE: Visual Studio.
- SDK instalado: .NET 11.0.100.
- Target Framework: .NET 10 LTS.
- Terminal: PowerShell.
- Banco de dados disponível: PostgreSQL local.
- Framework de testes: xUnit.
- Diretório local: D:\Projetos\OrderManagement.
- Branch principal: master.
- Repositório: https://github.com/ViniciusLimaAugusto/OrderManagement

## Objetivo do projeto

Projeto exclusivamente educacional destinado à evolução técnica em C# e .NET, com foco na atuação como desenvolvedor backend pleno.

O desenvolvimento deve priorizar:

- Compreensão dos fundamentos.
- Implementação manual.
- Modelagem de domínio.
- Autonomia técnica.
- Boas práticas.
- Testes automatizados.
- Decisões arquiteturais conscientes.

Não haverá deploy, hospedagem ou infraestrutura de produção.

## Estrutura atual

```text
OrderManagement/
├── OrderManagement.Domain/
│   ├── Entities/
│   │   ├── Product.cs
│   │   └── Customer.cs
│   └── OrderManagement.Domain.csproj
├── OrderManagement.Domain.Tests/
│   ├── Entities/
│   │   ├── ProductTests.cs
│   │   └── CustomerTests.cs
│   └── OrderManagement.Domain.Tests.csproj
└── OrderManagement.slnx
```

As camadas Application, Infrastructure e Api ainda não foram implementadas.

## Roadmap imediato

- [x] Modelagem de Product.
- [x] Testes unitários de Product.
- [x] Modelagem de Customer.
- [x] Testes unitários de Customer.
- [ ] Modelagem de OrderItem.
- [ ] Testes unitários de OrderItem.
- [ ] Modelagem de Order.
- [ ] Testes unitários de Order.
- [ ] Relacionamentos e composição.
- [ ] Revisão arquitetural da camada Domain.

O planejamento completo está disponível em [LEARNING_ROADMAP.md](LEARNING_ROADMAP.md).

---

## Etapa 01 — Product

Status: Concluído.

### Responsabilidade

Representar um produto comercializado pelo sistema, mantendo seus dados cadastrais, preço, quantidade disponível em estoque e situação cadastral.

### Propriedades

| Propriedade | Tipo |
|---|---|
| Id | Guid |
| Name | string |
| Description | string |
| Price | decimal |
| StockQuantity | int |
| IsActive | bool |
| CreatedAt | DateTime |
| UpdatedAt | DateTime? |

Todas as propriedades possuem private set.

### Métodos públicos

- ChangeName(string name)
- ChangeDescription(string description)
- ChangePrice(decimal price)
- AddStock(int quantity)
- RemoveStock(int quantity)
- Activate()
- Deactivate()

### Regras de negócio

- Nome obrigatório.
- Descrição obrigatória.
- Preço maior que zero.
- Estoque inicial maior ou igual a zero.
- Movimentações de estoque obrigatoriamente positivas.
- Impossibilidade de remover quantidade superior ao estoque disponível.
- Proteção contra integer overflow utilizando checked.
- Identificador gerado automaticamente.
- Produto inicialmente ativo.
- CreatedAt inicializado em UTC.
- UpdatedAt inicialmente nulo.
- UpdatedAt atualizado somente quando existe alteração efetiva.
- Ativação e desativação idempotentes.
- Preservação do estado após operações inválidas.

### Testes unitários

Arquivo: OrderManagement.Domain.Tests/Entities/ProductTests.cs

Resultado: 45 casos executáveis aprovados.

Comportamentos testados:

- Criação válida.
- Criação inválida.
- Validação das propriedades.
- Alterações cadastrais.
- Adição de estoque.
- Remoção de estoque.
- Estoque insuficiente.
- Integer overflow.
- Exception Safety.
- Idempotência.
- Ativação.
- Desativação.
- Timestamps.

### Conceitos praticados

- Encapsulamento.
- Invariantes de domínio.
- Rich Domain Model.
- Exceptions.
- Integer Overflow.
- Checked.
- Early Return.
- Fail Fast.
- Exception Safety.
- Idempotência.
- Test Factory.
- Testes unitários com xUnit.

### Resultado

Implementação e testes aprovados em Code Review.

---

## Etapa 02 — Customer

Status: Concluído.

### Responsabilidade

Representar um cliente responsável pela realização de pedidos, mantendo seus dados cadastrais e sua situação no sistema.

### Propriedades

| Propriedade | Tipo |
|---|---|
| Id | Guid |
| Name | string |
| Email | string |
| Phone | string? |
| IsActive | bool |
| CreatedAt | DateTime |
| UpdatedAt | DateTime? |

Todas as propriedades possuem private set.

### Construtor

```csharp
public Customer(
    string name,
    string email,
    string? phone = null)
```

### Métodos públicos

- ChangeName(string name)
- ChangeEmail(string email)
- ChangePhone(string? phone)
- Activate()
- Deactivate()

### Métodos auxiliares

- ValidateAndNormalizeName(string name)
- ValidateAndNormalizeEmail(string email)
- NormalizePhone(string? phone)
- UpdateTimestamp()

### Regras de negócio

#### Nome

- Obrigatório.
- Não aceita null, string vazia ou apenas espaços.
- Remove espaços externos utilizando Trim().

#### E-mail

- Obrigatório.
- Não aceita null, string vazia ou apenas espaços.
- Validação de formato utilizando System.Net.Mail.MailAddress.
- Normalização utilizando Trim().
- Conversão para minúsculas utilizando ToLowerInvariant().
- Rejeição de nomes de exibição e informações adicionais.
- ArgumentException para entradas inválidas.
- Identificação do parâmetro utilizando nameof.

A normalização para minúsculas é uma decisão de negócio deste projeto.

A validação não garante que uma caixa de e-mail realmente exista.

#### Telefone

- Opcional.
- Aceita null.
- Valores vazios ou em branco são normalizados para null.
- Espaços externos são removidos.
- Não possui validação específica de formato.
- Pode ser removido através de ChangePhone(null).

#### Situação cadastral

- Cliente inicialmente ativo.
- Ativação e desativação idempotentes.
- Clientes inativos podem ter seus dados cadastrais alterados.
- Alterações cadastrais não devem reativar clientes inativos.

Futuramente, clientes inativos não poderão realizar novos pedidos.

#### Timestamps

- CreatedAt inicializado em UTC.
- UpdatedAt inicialmente nulo.
- UpdatedAt atualizado somente quando existe alteração efetiva.
- Comparações realizadas após a normalização.
- Operações inválidas preservam o timestamp.
- Operações idempotentes preservam o timestamp.

#### Validação externa

A unicidade de e-mail não é responsabilidade exclusiva da entidade.

Será tratada futuramente através da camada Application e de constraints no banco de dados.

### Testes unitários

Arquivo: OrderManagement.Domain.Tests/Entities/CustomerTests.cs

Resultado: 72 casos executáveis aprovados.

#### Atividades concluídas

- [x] Inicialização da entidade.
- [x] Validação e normalização no construtor.
- [x] Alterações cadastrais.
- [x] Validação e Exception Safety.
- [x] Idempotência.
- [x] Ativação e desativação.
- [x] Revisão final da suíte.

#### Comportamentos testados

- Inicialização das propriedades.
- Identificadores distintos.
- Omissão do parâmetro opcional do telefone.
- Nome inválido.
- E-mail inválido.
- Valores nulos, vazios e em branco.
- Normalização de nome.
- Normalização de e-mail.
- Normalização de telefone.
- E-mails contendo nomes de exibição.
- Alteração de nome.
- Alteração de e-mail.
- Alteração de telefone.
- Remoção de telefone.
- Preservação das propriedades após exceções.
- Preservação de timestamps após exceções.
- Idempotência após normalização.
- Idempotência com telefone ausente.
- Idempotência após alterações anteriores.
- Ativação de clientes inativos.
- Desativação de clientes ativos.
- Alterações cadastrais em clientes inativos.
- Preservação da situação cadastral.
- Timestamps dentro do intervalo da operação.
- DateTimeKind.Utc.

### Test Factory

```csharp
private static Customer CreateCustomer(
    string? name = "John Doe",
    string? email = "john.doe@example.com",
    string? phone = null)
{
    return new Customer(name!, email!, phone);
}
```

### Principais aprendizados

#### Normalização antes da comparação

A validação e a normalização devem ocorrer antes de comparar um valor recebido com o estado atual da entidade.

Fluxo esperado:

1. Receber o valor.
2. Validar.
3. Normalizar.
4. Comparar com o valor armazenado.
5. Retornar sem alterações caso seja equivalente.
6. Alterar a propriedade caso seja diferente.
7. Atualizar o timestamp.

Isso evita alterações desnecessárias e preserva a idempotência.

#### Nullable Reference Types

Foi praticada a diferença entre:

- Parâmetros não anuláveis.
- Parâmetros anuláveis.
- Parâmetros opcionais.
- Nullable Value Types.
- Null-forgiving operator.

Também foi estudado que um parâmetro anulável não é necessariamente opcional.

#### Test Factory

Uma Test Factory deve facilitar a preparação dos testes, mas não deve esconder o comportamento que está sendo testado.

Para verificar a omissão do telefone no construtor, foi utilizada a instanciação direta de Customer.

#### Exception Safety

Operações inválidas devem preservar o estado anterior da entidade.

Os testes verificam tanto o lançamento da exceção quanto a preservação das propriedades e timestamps.

#### Validação de precondições

Os testes devem garantir que o cenário necessário foi estabelecido antes da execução da operação principal.

Exemplo: verificar se um timestamp foi preenchido antes de testar sua preservação.

#### Cobertura comportamental

Ter todos os testes passando não significa que todos os comportamentos relevantes foram testados.

Foi estudada a diferença entre cobertura de código e cobertura comportamental.

Também foi introduzido o conceito de falsos positivos e testes de mutação.

### Resultado

Implementação e testes aprovados em Code Review.

---

## Histórico de resultados

| Marco | Product | Customer | Total |
|---|---:|---:|---:|
| Conclusão de Product | 45 | 0 | 45 |
| Conclusão de Customer | 45 | 72 | 117 |

Última execução confirmada: 117/117 testes aprovados.

---

## Conhecimentos consolidados

### C# e .NET

- Classes e objetos.
- Construtores.
- Propriedades.
- Modificadores de acesso.
- Private set.
- Métodos estáticos e de instância.
- Guid.
- Decimal.
- Nullable Reference Types.
- Nullable Value Types.
- Null-forgiving operator.
- DateTime.
- DateTimeKind.
- UTC.
- Exceptions.
- Try/catch.
- Nameof.
- Checked.
- Expressões lambda.
- Delegates.
- Parâmetros opcionais.
- Argumentos nomeados.
- Imutabilidade de strings.
- Trim().
- ToLowerInvariant().
- MailAddress.

### Modelagem e boas práticas

- Encapsulamento.
- Abstração.
- Invariantes de domínio.
- Rich Domain Model.
- Anemic Domain Model.
- DRY.
- Early Return.
- Fail Fast.
- Exception Safety.
- Idempotência.
- Separação de responsabilidades.
- Normalização de dados.
- Validação local versus externa.
- Introdução à Clean Architecture.

### Testes automatizados

- xUnit.
- Fact.
- Theory.
- InlineData.
- Assert.Equal.
- Assert.NotEqual.
- Assert.True.
- Assert.False.
- Assert.Null.
- Assert.NotNull.
- Assert.Throws.
- Assert.InRange.
- Arrange, Act, Assert.
- Test Factory.
- Isolamento de testes.
- Princípio FIRST.
- Boundary Value Analysis.
- Verificação de ParamName.
- Validação de precondições.
- Preservação do estado.
- Cobertura comportamental.
- Identificação de falsos positivos.

---

## Melhorias futuras conhecidas

As melhorias abaixo foram identificadas, mas não devem ser implementadas neste momento.

### Controle determinístico do relógio

Atualmente, as entidades utilizam DateTime.UtcNow diretamente.

Os testes verificam os timestamps através de intervalos capturados antes e depois das operações.

Existe uma limitação: duas operações consecutivas podem receber exatamente o mesmo timestamp devido à resolução do relógio do sistema.

Futuramente, será avaliado o uso de TimeProvider ou outra abstração apropriada para tornar os testes determinísticos.

Não utilizar Thread.Sleep() para resolver esse problema.

### Classes base para entidades

Product e Customer possuem propriedades e comportamentos semelhantes.

Ainda não foi criada uma classe base, pois devemos avaliar a necessidade dessa abstração após a modelagem das demais entidades.

### Value Objects

Ainda não foram implementados Value Objects para e-mail, telefone, valores monetários ou outros atributos.

O conceito será introduzido posteriormente.

### Exceptions personalizadas

Atualmente são utilizadas exceções padrão do .NET.

A necessidade de exceções específicas de domínio será avaliada posteriormente.

### Helpers de testes

Existem verificações semelhantes de timestamps em vários testes.

A extração para métodos auxiliares será avaliada somente quando agregar valor à legibilidade e manutenção.

### Cobertura de código

Ainda não existe uma medição automatizada da cobertura de código.

O número de testes aprovados não representa uma porcentagem de cobertura.

### Mutation Testing

O conceito foi introduzido durante os estudos, mas ainda não foram utilizadas ferramentas automatizadas de testes de mutação.

### Unicidade de e-mail

Será implementada posteriormente, envolvendo a camada Application e o banco de dados.

---

## Próxima atividade — OrderItem

Status: A iniciar.

### Objetivo

Modelar uma entidade responsável por representar um item dentro de um pedido.

A implementação deverá introduzir novos conceitos de modelagem de domínio, associação entre entidades e cálculos monetários.

### Conceitos a estudar

- Diferença entre Product e OrderItem.
- Associação entre entidades.
- Identidade de entidades.
- Referência a produtos através de identificadores ou objetos.
- Preservação de informações históricas.
- Preço unitário histórico.
- Quantidade comprada.
- Propriedades calculadas.
- Cálculo de subtotal utilizando decimal.
- Distribuição de responsabilidades.
- Introdução aos conceitos de Aggregate e Aggregate Root.

### Decisões de modelagem pendentes

- OrderItem deverá possuir identidade própria?
- OrderItem deverá armazenar ProductId ou uma referência para Product?
- Quais informações do produto precisam ser preservadas historicamente?
- Como preservar o preço unitário utilizado na compra?
- O subtotal deverá ser armazenado ou calculado?
- Como validar a quantidade comprada?
- Quem deverá controlar o estoque?
- Quais comportamentos pertencem a OrderItem?
- Quais comportamentos deverão pertencer futuramente a Order?
- OrderItem deverá possuir timestamps?
- Como evitar responsabilidades desnecessárias?

Essas decisões ainda não estão definidas e deverão ser discutidas antes da implementação.

### Atividades

- [ ] Compreender a responsabilidade de OrderItem.
- [ ] Analisar exemplos reais de pedidos.
- [ ] Definir os atributos necessários.
- [ ] Definir as regras de negócio.
- [ ] Definir os comportamentos esperados.
- [ ] Implementar manualmente OrderItem.cs.
- [ ] Realizar Code Review.
- [ ] Corrigir problemas identificados.
- [ ] Implementar OrderItemTests.cs.
- [ ] Executar todos os testes da solution.
- [ ] Atualizar este documento.

Não iniciar a implementação de Order antes de concluir OrderItem.

---

## Orientações para continuidade com o mentor técnico

Ao iniciar uma nova conversa:

1. Consultar este documento.
2. Consultar LEARNING_ROADMAP.md.
3. Consultar os arquivos relevantes diretamente no GitHub.
4. Identificar a atividade atual.
5. Evitar repetir conceitos já consolidados.
6. Apresentar os próximos requisitos.
7. Permitir que o desenvolvedor implemente manualmente.
8. Realizar Code Review.
9. Diferenciar correções obrigatórias de sugestões opcionais.
10. Atualizar o progresso após a conclusão da atividade.

O código presente no repositório é a fonte oficial da implementação.

Alterações locais ainda não enviadas ao GitHub deverão ser informadas pelo desenvolvedor.

Nenhum arquivo de código, commit ou pull request deverá ser criado ou alterado pelo mentor sem autorização explícita.

O objetivo é desenvolver autonomia técnica, e não automatizar a implementação do projeto.
