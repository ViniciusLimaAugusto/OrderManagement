# Development and Learning Progress — OMS

Última atualização: 14/12/2026.

## Estado atual

| Informação | Estado |
|---|---|
| Fase atual | Modelagem de domínio |
| Entidades concluídas | Product, Customer e OrderItem |
| Entidade atual | Order (em desenvolvimento) |
| Casos de teste | 215 |
| Última execução local | 215 aprovados, 0 falhas, 0 ignorados |
| Próxima atividade | Testes e revisão de ChangeItemQuantity |

A execução local de 14/12/2026 confirmou 215 testes aprovados em Ubuntu com .NET 10. Build bem-sucedido com um aviso xUnit2000; a ordem dos argumentos do Assert.Equal indicado está corrigida no GitHub, mas uma nova execução sem avisos ainda não foi registrada.

## Ambiente de desenvolvimento

- Sistemas operacionais: Windows e Ubuntu 24.04.
- IDEs: Visual Studio (Windows) e JetBrains Rider (Ubuntu).
- SDK validado no Ubuntu: .NET 10.0.116; runtime 10.0.16.
- SDK recomendado em ambos os sistemas: .NET 10 LTS, com global.json a versionar.
- Target Framework: .NET 10 LTS.
- Terminal: PowerShell (Windows) e Bash (Ubuntu).
- Banco de dados disponível: PostgreSQL local.
- Framework de testes: xUnit.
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

As camadas Application, Infrastructure e Api ainda não foram implementadas.

## Roadmap imediato

- [x] Modelagem de Product.
- [x] Testes unitários de Product.
- [x] Modelagem de Customer.
- [x] Testes unitários de Customer.
- [x] Modelagem de OrderItem.
- [x] Testes unitários de OrderItem.
- [x] Modelagem inicial de Order.
- [ ] Testes unitários de Order (criação, adição e remoção já testadas; ChangeItemQuantity e demais comportamentos pendentes).
- [ ] Relacionamentos e composição no agregado Order.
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

## Etapa 03 — OrderItem

Status: Concluído em 09/12/2026.

### Responsabilidade

Representar um item dentro de um pedido, preservando a identidade do produto associado, o nome histórico, o preço unitário praticado e a quantidade comprada.

### Propriedades

| Propriedade | Tipo |
|---|---|
| Id | Guid |
| ProductId | Guid |
| ProductName | string |
| UnitPrice | decimal |
| Quantity | int |
| Subtotal | decimal |
| CreatedAt | DateTime |
| UpdatedAt | DateTime? |

Todas as propriedades armazenadas possuem private set. Subtotal é uma propriedade calculada sem setter.

### Construtor

```csharp
public OrderItem(
    Guid productId,
    string productName,
    decimal unitPrice,
    int quantity)
```

### Métodos públicos

- ChangeQuantity(int quantity)

### Métodos auxiliares

- ValidateProductId(Guid productId)
- ValidateQuantity(int quantity)
- ValidateUnitPrice(decimal unitPrice)
- ValidateAndNormalizeProductName(string productName)
- UpdateTimestamp()

### Decisões de modelagem

- Identidade própria, independente de Product.
- Associação com Product através de ProductId, sem armazenar referência ao objeto Product.
- Snapshot de nome e preço unitário para preservar informações históricas.
- O preço recebido pode ser diferente do preço de catálogo.
- Quantidade do tipo int para manter compatibilidade com Product.StockQuantity; unidades fracionárias não fazem parte do escopo atual.
- Subtotal calculado dinamicamente a partir de UnitPrice e Quantity.
- Id, ProductId, ProductName, UnitPrice e CreatedAt não são alterados pelos comportamentos públicos após a criação.
- Controle de estoque, confirmação e cancelamento de pedidos não são responsabilidades de OrderItem.
- Timestamps seguem o padrão de Product e Customer; não constituem auditoria completa.
- OrderId, Navigation Properties, impostos, descontos e alteração de preço foram adiados.

### Regras de negócio

- Id gerado automaticamente com Guid.NewGuid().
- ProductId não aceita Guid.Empty; ArgumentException com ParamName productId.
- ProductName não aceita null, vazio ou apenas espaços; ArgumentException com ParamName productName.
- ProductName normalizado com Trim().
- UnitPrice deve ser positivo; ArgumentOutOfRangeException com ParamName unitPrice.
- Quantity deve ser positiva; ArgumentOutOfRangeException com ParamName quantity.
- int.MaxValue e decimal.MaxValue são aceitos quando o subtotal pode ser calculado.
- Subtotal deve permanecer representável por decimal; OverflowException caso a multiplicação ultrapasse seu intervalo.
- Proteção contra overflow no construtor e antes de alterar Quantity.
- CreatedAt inicializado com DateTime.UtcNow.
- UpdatedAt inicialmente nulo; atualizado somente após alteração efetiva.
- ChangeQuantity para a mesma quantidade não modifica o estado.
- Operações inválidas preservam quantidade, subtotal e timestamps.

### Fluxo de ChangeQuantity

1. Validar a quantidade recebida.
2. Retornar sem alterações se a quantidade for igual à atual.
3. Executar a multiplicação do preço unitário pela nova quantidade para detectar overflow, descartando o resultado.
4. Alterar Quantity.
5. Atualizar UpdatedAt.

### Testes unitários

Arquivo: OrderManagement.Domain.Tests/Entities/OrderItemTests.cs

Resultado: 46 casos executáveis, aprovados por Code Review e execução local informada pelo desenvolvedor.

| Grupo | Casos |
|---|---:|
| 01 — Inicialização | 7 |
| 02 — Validações do construtor | 12 |
| 03 — Normalização | 4 |
| 04 — Limites numéricos | 4 |
| 05 — Preservação histórica | 3 |
| 06 — ChangeQuantity | 6 |
| 07 — Exception Safety | 8 |
| 08 — Idempotência | 2 |
| Total | 46 |

A meta original de 50 casos de OrderItem foi reduzida para 46 ao combinar duas Theories complementares de quantidade inválida e preservação de estado. A cobertura comportamental prevista foi mantida.

#### Comportamentos testados

- Inicialização de todas as propriedades e identidade própria.
- Dois itens com mesmo ProductId possuem identificadores distintos.
- Cálculo de subtotal com preços inteiros e fracionários.
- Identificador vazio, nome inválido, preço inválido e quantidade inválida.
- ParamName das exceções de validação.
- Normalização de espaços no nome.
- Aceitação de decimal.MaxValue, int.MaxValue e menor decimal positivo (1e-28).
- Rejeição de overflow durante criação.
- Preservação de nome e preço após alteração do produto original.
- Ausência de movimentação de estoque na criação do item.
- Aumento e redução de quantidade, recálculo do subtotal e timestamps em UTC.
- Preservação das demais propriedades durante alteração válida.
- Alteração para int.MaxValue quando o subtotal é representável.
- Rejeição de quantidade inválida sem modificar o estado.
- Rejeição de overflow em ChangeQuantity e preservação do subtotal.
- Preservação de timestamps após operações inválidas, inclusive após atualização anterior.
- Idempotência após criação e após alteração anterior.

### Test Factories

A suíte utiliza duas factories privadas e locais. Ainda não existe uma camada compartilhada de factories.

```csharp
private static OrderItem CreateOrderItem(
    Guid? productId = null,
    string? productName = "Mechanical Keyboard",
    decimal unitPrice = 150m,
    int quantity = 2)
{
    return new OrderItem(
        productId ?? Guid.NewGuid(),
        productName!,
        unitPrice,
        quantity);
}
```

```csharp
private static Product CreateProduct(
    string name = "Mechanical Keyboard",
    string description = "Mechanical Keyboard Description",
    decimal price = 150m,
    int stockQuantity = 10)
{
    return new Product(name, description, price, stockQuantity);
}
```

A factory deve permitir entradas inválidas intencionais. Guid.Empty não é null e não deve ser substituído. Um nome explicitamente nulo deve chegar ao construtor sem normalização pela factory. O operador null-forgiving não altera o valor em runtime.

### Principais aprendizados

#### Identidade e associação

Um OrderItem tem um produto, mas não é um produto. Itens distintos podem referenciar o mesmo ProductId. A referência por identidade reduz a dependência do estado atual do cadastro.

#### Preservação histórica

Alterações em Product não devem modificar as informações históricas de OrderItem. Nome e preço unitário são armazenados de forma independente e não precisam ser consultados continuamente no catálogo.

#### Propriedades calculadas

Subtotal é calculado a partir dos valores armazenados. Isso evita manter uma terceira informação sincronizada.

```csharp
public decimal Subtotal => UnitPrice * Quantity;
```

#### Overflow e invariantes

Operações com decimal lançam OverflowException quando o resultado ultrapassa a capacidade do tipo, independentemente de checked. O limite representável não deve ser confundido com limite de negócio.

O discard executa a expressão sem armazenar seu resultado. A validação deve calcular o novo subtotal, não a diferença entre quantidades.

```csharp
_ = UnitPrice * quantity;
```

#### Strong Exception Guarantee

Uma operação inválida não deve desativar, cancelar ou modificar uma entidade previamente válida. Todas as validações capazes de falhar precisam ocorrer antes da alteração de estado.

#### Testes de regressão e limites

Os testes protegem contra bugs identificados durante os Code Reviews: nome não normalizado, rejeição indevida dos valores máximos, ausência de validação do subtotal em ChangeQuantity e falhas de Exception Safety.

#### Precondições, efeitos colaterais e falsos positivos

Um teste de alteração precisa utilizar uma quantidade diferente da inicial. Antes de verificar a preservação de um timestamp após uma alteração anterior, é necessário comprovar que o timestamp foi preenchido. Deve-se conferir tanto as propriedades alteradas quanto as preservadas, utilizando valores esperados explícitos sempre que possível.

#### DRY e YAGNI

A duplicação pequena entre factories privadas foi mantida conscientemente. Não tornar métodos de uma classe de teste públicos apenas para reutilizá-los em outra. Avaliar uma estrutura compartilhada quando houver necessidade concreta em OrderTests.

#### Aggregate e Aggregate Root

Conceitos introduzidos teoricamente. A aplicação prática ocorrerá na etapa Order. Ainda será necessário definir como impedir que alterações diretas de OrderItem ignorem as regras do pedido.

### Conceitos praticados

- Entity Identity e associação por identidade.
- Snapshot e imutabilidade parcial.
- Computed Properties e expression-bodied properties.
- Decimal Overflow e Discard.
- Null-Coalescing, parâmetros opcionais e Null-forgiving.
- Test Factories locais.
- Regression Testing e Boundary Value Analysis.
- Side Effects, Strong Exception Guarantee e idempotência.
- Validação de precondições e identificação de falsos positivos.
- DRY e YAGNI.

### Resultado

Implementação e suíte de testes aprovadas em Code Review. Todas as correções obrigatórias identificadas foram realizadas manualmente pelo desenvolvedor.

Próxima etapa: Order.

---

## Histórico de resultados

| Marco | Product | Customer | OrderItem | Total |
|---|---:|---:|---:|---:|
| Conclusão de Product | 45 | 0 | 0 | 45 |
| Conclusão de Customer | 45 | 72 | 0 | 117 |
| Conclusão de OrderItem | 45 | 72 | 46 | 163 |

Última execução: 14/12/2026 — 215/215 testes aprovados no .NET 10, conforme saída local fornecida pelo desenvolvedor. O resultado de 163 casos acima permanece como marco histórico.

---

## Conhecimentos consolidados

### C# e .NET

- Classes e objetos.
- Construtores.
- Propriedades.
- Computed Properties.
- Expression-bodied properties.
- Modificadores de acesso.
- Private set.
- Métodos estáticos e de instância.
- Guid.
- Decimal.
- Nullable Reference Types.
- Nullable Value Types.
- Null-forgiving operator.
- Null-Coalescing operator.
- Discard operator.
- DateTime.
- DateTimeKind.
- UTC.
- Exceptions.
- Try/catch.
- Nameof.
- Checked.
- Integer e Decimal Overflow.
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
- YAGNI.
- Early Return.
- Fail Fast.
- Exception Safety e Strong Exception Guarantee.
- Idempotência.
- Separação de responsabilidades.
- Normalização de dados.
- Validação local versus externa.
- Introdução à Clean Architecture.
- Entity Identity.
- Associação entre entidades por identidade.
- Snapshot de informações históricas.
- Imutabilidade parcial.
- Controle de efeitos colaterais.

Aggregate e Aggregate Root foram introduzidos, mas sua aplicação prática permanece pendente.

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
- Regression Testing.
- Testes de preservação histórica.
- Testes de efeitos colaterais.
- Combinação consciente de testes complementares.

---

## Melhorias futuras conhecidas

As melhorias abaixo foram identificadas, mas não devem ser implementadas prematuramente.

### Controle determinístico do relógio

Atualmente, as entidades utilizam DateTime.UtcNow diretamente.

Os testes verificam os timestamps através de intervalos capturados antes e depois das operações.

Existe uma limitação: duas operações consecutivas podem receber exatamente o mesmo timestamp devido à resolução do relógio do sistema.

Futuramente, será avaliado o uso de TimeProvider ou outra abstração apropriada para tornar os testes determinísticos.

Não utilizar Thread.Sleep() para resolver esse problema.

### Classes base para entidades

Product, Customer e OrderItem possuem propriedades e comportamentos semelhantes.

Ainda não foi criada uma classe base, pois devemos avaliar a necessidade dessa abstração após a modelagem das demais entidades.

### Value Objects

Ainda não foram implementados Value Objects para e-mail, telefone, valores monetários ou outros atributos.

O conceito será introduzido posteriormente.

### Exceptions personalizadas

Atualmente são utilizadas exceções padrão do .NET.

A necessidade de exceções específicas de domínio será avaliada posteriormente.

### Helpers e Test Factories compartilhadas

Existem verificações semelhantes de timestamps em vários testes.

A extração para métodos auxiliares será avaliada somente quando agregar valor à legibilidade e manutenção.

ProductTests e OrderItemTests possuem factories locais para Product. Avaliar a extração para uma estrutura compartilhada durante OrderTests, sem acoplar classes de teste entre si e sem normalizar entradas inválidas intencionais.

### Cobertura de código

Ainda não existe uma medição automatizada da cobertura de código.

O número de testes aprovados não representa uma porcentagem de cobertura.

### Mutation Testing

O conceito foi introduzido durante os estudos, mas ainda não foram utilizadas ferramentas automatizadas de testes de mutação.

### Unicidade de e-mail

Será implementada posteriormente, envolvendo a camada Application e o banco de dados.

### Precisão monetária e unidades de medida

O domínio atual aceita preços positivos representáveis por decimal, sem uma regra específica de casas decimais. Quantidades e estoque são inteiros. Avaliar regras de arredondamento, precisão e unidades fracionárias apenas quando houver necessidade de negócio.

### Proteção do agregado Order

OrderItem.ChangeQuantity atualmente é público. Uma coleção somente leitura não impede que seus elementos mutáveis sejam alterados diretamente. Durante a modelagem de Order, avaliar como proteger as invariantes do agregado sem permitir contornar o status do pedido, o cálculo do total e o controle dos timestamps.

---

## Atividade atual — Etapa 04: Order

Status: Em desenvolvimento.

### Progresso confirmado

- Criação de Order com cliente ativo e snapshot de nome.
- Coleção de itens exposta como IReadOnlyCollection com AsReadOnly.
- Total calculado por LINQ e status inicial Draft.
- AddItem e RemoveItem implementados e testados.
- ChangeItemQuantity implementado, com validação de ID, quantidade, status, idempotência e verificação de overflow antes de modificar o item; testes e Code Review pendentes.
- Próxima atividade: implementar e revisar testes de ChangeItemQuantity, incluindo preservação de estado, timestamps, limites e ausência de efeitos colaterais.
- Transições de estado e proteção contra mutação direta dos elementos do agregado permanecem pendentes.

### Registro de ambiente — 14/12/2026

A migração experimental para .NET 11 foi revertida após divergências de precisão na conversão double/decimal e incompatibilidade xUnit1010 ao tentar usar strings com parâmetros decimal no InlineData. Decisão: manter .NET 10 LTS e InlineData simples; usar decimal e literais com sufixo m no corpo dos métodos. Não alterar regras de negócio para mascarar falhas de testes. A configuração pessoal de Git foi isolada localmente e o push foi confirmado, sem alterar credenciais profissionais. global.json e exclusão de .idea/ devem ser verificados antes de considerar a padronização concluída.

### Objetivo

Modelar a entidade responsável por representar um pedido realizado por um cliente, coordenar seus itens, manter o valor total consistente e controlar seu ciclo de vida.

Esta etapa deve introduzir a aplicação prática de coleções, composição e Aggregate Root.

### Conceitos a estudar

- Collections e Generics.
- List<T>, IEnumerable<T>, IReadOnlyCollection<T> e IReadOnlyList<T>.
- Encapsulamento de coleções e diferença entre coleção somente leitura e elementos imutáveis.
- Composição de entidades.
- LINQ: consultas, filtros, localização de itens e agregações.
- Enums e transições de estado.
- Aggregate e Aggregate Root.
- Invariantes que envolvem múltiplos objetos.
- Exception Safety em operações sobre coleções.
- Overflow no cálculo do total.
- Controle de efeitos colaterais.
- Separação entre domínio e orquestração de casos de uso.

### Questões de modelagem para revisão (algumas já implementadas)

- Quais propriedades e comportamentos pertencem a Order?
- Como representar o relacionamento com Customer e validar que o cliente está ativo?
- Um pedido pode ser criado sem itens? Em quais estados pode permanecer vazio?
- Como encapsular a coleção de OrderItem sem expor sua mutabilidade indevidamente?
- Como adicionar, localizar, alterar e remover itens?
- O mesmo produto pode aparecer em várias linhas? Como tratar preços unitários diferentes?
- O valor total deve ser armazenado ou calculado? Como impedir overflow no total antes de modificar o agregado?
- Quais status e transições serão permitidos? Quais operações serão permitidas em cada estado?
- Como impedir mudanças diretas em OrderItem que contornem as regras de Order?
- Quando atualizar os timestamps de Order e OrderItem?
- Como tratar operações idempotentes e preservar o estado após exceções?
- Quando validar disponibilidade de estoque? Quem coordena movimentação, reserva ou devolução de estoque?
- Como lidar com produtos inativos sem comprometer pedidos históricos?
- Há necessidade concreta de compartilhar Test Factories ou introduzir abstrações?

Essas decisões devem ser discutidas antes da implementação. Não representam requisitos definitivos já aprovados.

### Atividades

- [ ] Estudar Collections, Generics e encapsulamento de coleções.
- [ ] Estudar LINQ e Enums aplicados ao domínio.
- [ ] Aprofundar Aggregate, Aggregate Root e composição.
- [ ] Realizar exercício discursivo de modelagem.
- [ ] Validar as decisões e definir os requisitos.
- [ ] Implementar manualmente Order.cs e os tipos auxiliares necessários.
- [ ] Avaliar os ajustes necessários em OrderItem para proteger o agregado.
- [ ] Realizar Code Reviews incrementais.
- [ ] Corrigir problemas identificados.
- [ ] Implementar OrderTests.cs em grupos de comportamento.
- [ ] Validar criação, itens, total, transições, limites e preservação de estado.
- [ ] Executar todos os testes da solution.
- [ ] Atualizar README.md, LEARNING_ROADMAP.md e este documento.
- [ ] Realizar revisão arquitetural do Domain após a conclusão de Order.

Retomar a implementação a partir dos testes de ChangeItemQuantity; revisar as decisões restantes antes de avançar. Não introduzir Application, Infrastructure, Api, persistência ou deploy nesta etapa.

---

## Orientações para continuidade com o mentor técnico

Ao iniciar uma nova conversa:

1. Consultar este documento.
2. Consultar LEARNING_ROADMAP.md.
3. Consultar os arquivos relevantes diretamente no GitHub.
4. Identificar a atividade atual.
5. Evitar repetir conceitos já consolidados.
6. Apresentar teoria e exercícios necessários antes dos próximos requisitos.
7. Permitir que o desenvolvedor implemente manualmente.
8. Realizar Code Reviews incrementais.
9. Diferenciar correções obrigatórias de sugestões opcionais.
10. Atualizar o progresso após a conclusão da atividade.

O código presente no repositório é a fonte oficial da implementação.

Alterações locais ainda não enviadas ao GitHub deverão ser informadas pelo desenvolvedor.

Nenhum arquivo de código, commit ou pull request deverá ser criado ou alterado pelo mentor sem autorização explícita.

O objetivo é desenvolver autonomia técnica, e não automatizar a implementação do projeto.
