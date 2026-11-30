
# PayFlow Store

Aplicação Full Stack de e-commerce com integração de pagamentos em ambiente Sandbox.

Projeto desenvolvido como parte de um desafio técnico para a vaga de Desenvolvedor Full Stack Júnior.

O sistema permite consultar produtos, realizar pedidos e simular pagamentos, utilizando uma API desenvolvida em ASP.NET Core e um banco de dados SQL Server.

**Importante:** Este é um projeto demonstrativo. Nenhuma transação financeira real é realizada.

---

## 1. Tecnologias utilizadas

### Back-end
- C#
- .NET 10
- ASP.NET Core Web API
- Entity Framework Core 10
- SQL Server LocalDB

### Front-end
- HTML5
- CSS3
- JavaScript
- Fetch API

### Ferramentas
- Visual Studio 2026
- Git e GitHub
- PowerShell para testes manuais

### Gateway de pagamento
- Juntos Se Faz
- Ambiente Staging (Sandbox)
- Pagamentos Pix simulados

---

## 2. Funcionalidades

O PayFlow Store possui as seguintes funcionalidades:

- Listagem de produtos disponíveis.
- Cadastro e consulta de produtos por API.
- Interface responsiva com tema preto e branco.
- Checkout com nome, e-mail, produto e quantidade.
- Criação e armazenamento de pedidos.
- Validação de dados recebidos pela API.
- Cálculo do valor total do pedido no servidor.
- Integração com gateway externo de pagamentos.
- Criação de transações Pix simuladas.
- Armazenamento de pagamentos no SQL Server.
- Consulta do status dos pagamentos.
- Exibição do identificador interno e externo da transação.
- Simulação de aprovação e recusa de pagamentos.
- Atualização do status do pedido conforme o pagamento.

---

## 3. Organização do projeto

O back-end foi organizado em pastas com responsabilidades específicas:

- **Controllers:** recebem e processam as requisições HTTP.
- **Models:** representam as entidades do sistema.
- **DTOs:** definem os dados de entrada e saída da API.
- **Services:** realizam a comunicação com serviços externos.
- **Data:** contém o contexto de acesso ao banco de dados.
- **Migrations:** armazenam as alterações da estrutura do banco.
- **wwwroot:** contém a interface web em HTML, CSS e JavaScript.

O banco de dados possui três entidades principais:

- **Products:** produtos cadastrados.
- **Orders:** pedidos realizados.
- **Payments:** pagamentos associados aos pedidos.

O projeto utiliza Entity Framework Core para realizar a persistência dos dados.

---

## 4. Pré-requisitos

Para executar a aplicação localmente, é necessário ter:

- .NET 10 SDK.
- Visual Studio 2026 ou ambiente compatível com .NET 10.
- SQL Server LocalDB.
- Acesso ao ambiente Staging do gateway Juntos Se Faz.

A aplicação foi desenvolvida e testada no Windows.

---

## 5. Como executar o projeto

### 5.1. Clonar o repositório

Execute o seguinte comando no terminal:

```bash
git clone https://github.com/SeneGu1406/PayFlowStore.git
```

Depois, abra a solução do projeto no Visual Studio.

### 5.2. Configurar o banco de dados

A aplicação utiliza SQL Server LocalDB.

A connection string deve ser configurada utilizando a chave `DefaultConnection`.

Exemplo:

```text
Server=(localdb)\MSSQLLocalDB;Database=PayFlowStore;Trusted_Connection=True;TrustServerCertificate=True;
```

No Visual Studio, abra o Console do Gerenciador de Pacotes NuGet:

**Ferramentas > Gerenciador de Pacotes NuGet > Console do Gerenciador de Pacotes**

Execute:

```powershell
Update-Database
```

Esse comando aplica as migrações do Entity Framework Core e cria a estrutura necessária no banco de dados.

### 5.3. Configurar o token do gateway

O token de acesso ao gateway é armazenado utilizando os Segredos do Usuário (User Secrets) do ASP.NET Core.

No Visual Studio:

1. Clique com o botão direito no projeto PayFlowStore.Api.
2. Selecione "Gerenciar Segredos do Usuário".
3. Configure o arquivo secrets.json com o seguinte conteúdo:

```json
{
  "JuntosSeFaz": {
    "Token": "SEU_TOKEN_SANDBOX_AQUI"
  }
}
```

Substitua o valor de exemplo por um token válido do ambiente Staging.

**Nunca adicione tokens reais ao repositório GitHub.**

Também é possível configurar o token por meio da variável de ambiente:

```text
JuntosSeFaz__Token
```

O arquivo `.env.example` contém exemplos das configurações utilizadas no projeto.

Observação: o ASP.NET Core não carrega arquivos `.env` automaticamente. As configurações devem ser fornecidas por mecanismos compatíveis com o .NET, como User Secrets, variáveis de ambiente ou arquivos de configuração.

### 5.4. Executar a aplicação

Após configurar o banco de dados e as credenciais:

1. Abra o projeto no Visual Studio.
2. Restaure os pacotes NuGet, se necessário.
3. Selecione o perfil HTTPS.
4. Execute a aplicação pressionando F5.

No ambiente utilizado durante o desenvolvimento, o endereço foi:

```text
https://localhost:7179
```

A porta poderá variar conforme a configuração local.

---

## 6. Cadastrando o primeiro produto

Após criar o banco de dados, o catálogo poderá estar vazio.

Para realizar os primeiros testes, é necessário cadastrar um produto.

Com a aplicação executando, abra o PowerShell e utilize:

```powershell
$produto = @{
    name = "Mouse Sem Fio"
    description = "Produto demonstrativo"
    price = 59.90
} | ConvertTo-Json

Invoke-RestMethod `
    -Uri "https://localhost:7179/api/products" `
    -Method Post `
    -ContentType "application/json" `
    -Body $produto
```

Se o cadastro for realizado com sucesso, abra a página inicial da aplicação.

O produto deverá aparecer no catálogo.

A partir dele, será possível testar o checkout e a criação de pagamentos simulados.

---

## 7. Fluxo de funcionamento

O fluxo principal da aplicação funciona da seguinte maneira:

1. O usuário acessa o catálogo de produtos.
2. Seleciona um produto.
3. Informa nome, e-mail e quantidade no checkout.
4. O back-end valida os dados e calcula o valor total.
5. O pedido é registrado no SQL Server com status PENDING.
6. O usuário acessa a tela de pagamento.
7. A API envia uma solicitação ao gateway Juntos Se Faz.
8. O gateway retorna os dados da transação simulada.
9. O pagamento é armazenado no banco de dados.
10. O usuário consegue consultar o status da transação.

O valor do pedido é calculado no servidor a partir do preço cadastrado no banco de dados.

Dessa forma, a aplicação não utiliza um valor enviado diretamente pelo navegador como fonte de verdade.

---

## 8. Endpoints principais

### Produtos

- `GET /api/products` — Lista os produtos.
- `GET /api/products/{id}` — Consulta um produto.
- `POST /api/products` — Cadastra um produto.

### Pedidos

- `POST /api/orders` — Cria um pedido.
- `GET /api/orders/{id}` — Consulta um pedido.

### Pagamentos

- `POST /api/payments` — Cria um pagamento no gateway.
- `GET /api/payments/{id}` — Consulta um pagamento.

### Simulação de pagamentos

- `POST /api/payments/{id}/simulate` — Simula aprovação ou recusa.

O endpoint de simulação possui restrições para execução apenas no ambiente de desenvolvimento local.

Ele não deve ser utilizado como mecanismo de confirmação de pagamentos reais.

---

## 9. Integração com o Juntos Se Faz

O gateway selecionado foi o Juntos Se Faz, utilizando exclusivamente o ambiente Staging.

A comunicação é realizada pelo back-end, por meio de requisições HTTP autenticadas com Bearer Token.

Na criação de um pagamento, a aplicação envia os dados necessários para a transação e recebe informações como:

- Identificador externo do pagamento.
- Status da transação.
- Código Pix simulado.
- Informações sobre o ambiente de execução.

O código Pix retornado é fictício e não pode ser utilizado para realizar pagamentos reais.

### Simulação de aprovação e recusa

O ambiente de desenvolvimento permite testar dois resultados:

**Aprovação:**
- Pagamento: APPROVED.
- Pedido: PAID.

**Recusa:**
- Pagamento: DECLINED.
- Pedido: PAYMENT_DECLINED.

Os resultados são persistidos no banco de dados para permitir a consulta posterior.

### Observação sobre a disponibilidade do gateway

Durante os testes finais, o serviço externo Juntos Se Faz apresentou instabilidade, retornando HTTP 500 (Internal Server Error).

O próprio site do fornecedor também apresentou erro de execução durante essa ocorrência.

Antes da instabilidade, a integração havia sido testada com sucesso, incluindo:

- Criação de pagamentos simulados.
- Recebimento do identificador da transação.
- Armazenamento dos pagamentos.
- Simulação de aprovação.
- Simulação de recusa.
- Atualização dos pedidos no banco de dados.

A criação de novas transações depende da disponibilidade do serviço externo.

---

## 10. Testes realizados

Durante o desenvolvimento, foram realizados testes manuais envolvendo:

- Cadastro e consulta de produtos.
- Criação e consulta de pedidos.
- Validação de quantidades inválidas.
- Tratamento de requisições com dados incorretos.
- Criação de pagamentos no Sandbox.
- Consulta dos pagamentos armazenados.
- Simulação de aprovação.
- Simulação de recusa.
- Atualização dos status no SQL Server.
- Verificação de conflitos em operações já finalizadas.
- Navegação entre catálogo, checkout e pagamento.
- Exibição dos identificadores das transações.

Entre os resultados verificados:

- HTTP 400 para entradas inválidas.
- HTTP 409 para determinadas operações conflitantes.
- Atualização de pedidos para PAID após aprovação simulada.
- Atualização de pedidos para PAYMENT_DECLINED após recusa simulada.

Os testes automatizados ainda não foram implementados.

---

## 11. Segurança e limitações

O projeto foi desenvolvido para fins de demonstração técnica.

Foram adotados alguns cuidados, como:

- Validação de dados no back-end.
- Cálculo dos valores de pedidos no servidor.
- Utilização de User Secrets para credenciais locais.
- Restrição do endpoint de simulação ao ambiente de desenvolvimento local.
- Separação da comunicação com o gateway em uma camada de serviço.

Entretanto, existem limitações importantes:

- A aplicação não possui um sistema completo de autenticação e autorização.
- Os endpoints de consulta de pedidos e pagamentos ainda precisam de controles de acesso.
- Não foram implementados testes automatizados.
- Não há integração com pagamentos reais.
- Não existe deploy público da aplicação.

**Esta versão não deve ser utilizada em produção ou publicada como serviço financeiro operacional sem melhorias adicionais de segurança.**

A publicação do código-fonte no GitHub não significa que a aplicação esteja hospedada ou disponível para uso público.

---

## 12. Utilização de inteligência artificial

**Ferramenta utilizada:** ChatGPT, da OpenAI.

A inteligência artificial foi utilizada como ferramenta de apoio durante o desenvolvimento do projeto.

As principais aplicações foram:

- Planejamento da arquitetura da aplicação.
- Explicação de conceitos de C#, .NET e ASP.NET Core.
- Apoio na criação de Controllers, Models, DTOs e Services.
- Orientação na configuração do Entity Framework Core.
- Apoio na integração com o gateway de pagamento.
- Auxílio na implementação do front-end.
- Sugestões para validações e tratamento de erros.
- Investigação de problemas encontrados durante os testes.
- Apoio na organização da documentação técnica.
- Orientação sobre versionamento utilizando Git e GitHub.

A ferramenta também auxiliou na elaboração e adaptação de trechos de código.

As implementações foram integradas ao projeto e testadas no ambiente local, incluindo verificações de banco de dados, requisições HTTP e simulações de pagamentos.

A IA foi utilizada como suporte técnico e educacional ao longo do desenvolvimento.

---

## 13. Execução e hospedagem

O PayFlow Store foi desenvolvido e testado localmente utilizando Visual Studio e SQL Server LocalDB.

O código-fonte está disponível neste repositório.

Não foi realizado deploy público da aplicação.

Para executar o sistema, siga as instruções apresentadas na seção "Como executar o projeto".

---

## 14. Considerações finais

O PayFlow Store foi desenvolvido com o objetivo de demonstrar conhecimentos de desenvolvimento Full Stack, integração com APIs externas, persistência de dados, validações e organização de código.

O projeto reúne uma interface web responsiva, uma API REST desenvolvida em ASP.NET Core, banco de dados SQL Server e integração com um gateway de pagamentos em ambiente de testes.

**Projeto desenvolvido para avaliação técnica.**
