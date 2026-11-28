# PayFlow Store

**Aplicação Full Stack de e-commerce com integração de pagamentos em ambiente Sandbox.**

O PayFlow Store é uma aplicação demonstrativa desenvolvida em C# e ASP.NET Core, com banco de dados SQL Server e interface web responsiva.

O projeto foi desenvolvido como parte de um desafio técnico para a posição de Desenvolvedor Full Stack Júnior.

## Objetivo

Demonstrar o desenvolvimento de uma aplicação Full Stack funcional, incluindo integração com API externa, persistência de dados, validações, tratamento de erros e implementação de regras de negócio.

A aplicação simula o processo de compra de produtos e o acompanhamento de pagamentos, sem movimentação financeira real.

## Tecnologias utilizadas

**Back-end**
- C# e .NET 10
- ASP.NET Core Web API
- Entity Framework Core 10
- SQL Server LocalDB

**Front-end**
- HTML5
- CSS3
- JavaScript
- Fetch API

**Ferramentas**
- Visual Studio 2026
- Git e GitHub
- PowerShell para testes manuais

**Gateway**
- Juntos Se Faz — Ambiente Staging

## Funcionalidades

- Listagem e consulta de produtos disponíveis.
- Cadastro de produtos por API.
- Checkout responsivo com identidade visual preta e branca.
- Criação de pedidos com validação dos dados.
- Cálculo do valor total no back-end.
- Persistência de produtos, pedidos e pagamentos.
- Integração com gateway externo utilizando autenticação Bearer Token.
- Criação de pagamentos Pix simulados.
- Consulta do status das transações.
- Simulação local de aprovação e recusa de pagamentos.
- Atualização dos status de pedidos e pagamentos.

## Arquitetura

O back-end está organizado em camadas:

- **Controllers:** recebem as requisições HTTP e retornam respostas.
- **Models:** representam as entidades utilizadas pela aplicação.
- **DTOs:** definem os dados de entrada e saída da API.
- **Services:** concentram a comunicação com o gateway externo.
- **Data:** contém o DbContext responsável pela persistência com Entity Framework Core.
- **wwwroot:** contém os arquivos estáticos do front-end.

O banco de dados possui três entidades principais: Products, Orders e Payments.

## Como executar localmente

### Pré-requisitos

- .NET 10 SDK
- Visual Studio 2026 ou ambiente compatível
- SQL Server LocalDB
- Acesso ao ambiente Staging do Juntos Se Faz

### Configuração

1. Clone o repositório e abra a solução no Visual Studio.
2. Restaure os pacotes NuGet.
3. Configure uma instância SQL Server LocalDB.
4. Configure a connection string `DefaultConnection`, apontando para o banco `PayFlowStore`.
5. Configure o token do gateway utilizando os Segredos do Usuário do ASP.NET Core.
6. Abra o Console do Gerenciador de Pacotes NuGet e execute `Update-Database` para aplicar as migrações.
7. Execute o projeto utilizando o perfil HTTPS do Visual Studio.

Com a aplicação iniciada, acesse o endereço HTTPS local informado pelo Visual Studio.

### Configuração das credenciais

O token do gateway deve ser configurado utilizando a chave:

`JuntosSeFaz:Token`

O projeto utiliza User Secrets para manter o token fora do código-fonte durante o desenvolvimento local.

Também é possível utilizar a variável de ambiente `JuntosSeFaz__Token`.

O arquivo `.env.example` documenta as configurações necessárias, mas o ASP.NET Core não carrega arquivos `.env` automaticamente.

**Nunca publique credenciais reais no repositório.**

## Integração com o gateway

O gateway selecionado foi o **Juntos Se Faz**, utilizando exclusivamente o ambiente Staging.

Fluxo implementado:

1. O cliente seleciona um produto e cria um pedido.
2. O back-end consulta o preço armazenado no SQL Server e calcula o total.
3. O usuário inicia um pagamento de teste.
4. O serviço de integração envia uma requisição autenticada ao gateway.
5. O gateway retorna o identificador e o status da transação simulada.
6. A aplicação armazena as informações no banco de dados.
7. O usuário pode consultar a situação do pagamento.

O ambiente de testes permite simular aprovação e recusa de transações.

Essas operações são disponibilizadas por um endpoint de desenvolvimento local, não pela interface pública da loja.

Como o Staging utilizado é um simulador sem histórico persistente de transações, a aplicação mantém os resultados dos testes em seu próprio banco de dados.

**Nenhum pagamento real é realizado.**

## Testes realizados

Foram executados testes manuais envolvendo:

- Criação e consulta de produtos.
- Criação e consulta de pedidos.
- Validação de quantidades inválidas, com resposta HTTP 400.
- Criação de pagamentos no Sandbox.
- Consulta de pagamentos persistidos no SQL Server.
- Simulação de aprovação e atualização do pedido para PAID.
- Simulação de recusa e atualização do pedido para PAYMENT_DECLINED.
- Tentativa de reaprová-los após a finalização, com resposta HTTP 409.
- Navegação entre catálogo, checkout e tela de pagamento.

Os testes automatizados ainda não foram implementados.

## Segurança e limitações

- O valor de cada pedido é calculado no servidor.
- Os dados recebidos são validados pelo back-end.
- As credenciais do gateway são mantidas fora do repositório.
- Operações de simulação são restritas ao ambiente de desenvolvimento local.
- A aplicação não armazena dados bancários ou cartões.
- O Pix apresentado é fictício e não pode ser pago.

Esta é uma aplicação demonstrativa, não preparada para processamento financeiro real.

A versão atual ainda não possui autenticação e autorização completas nos endpoints de consulta de pedidos e pagamentos. Por esse motivo, o projeto não deve ser disponibilizado publicamente como serviço operacional sem ajustes adicionais de segurança.

## Utilização de inteligência artificial

**Ferramenta utilizada:** ChatGPT (OpenAI).

A inteligência artificial foi utilizada como ferramenta de apoio durante o desenvolvimento, principalmente nas seguintes atividades:

- Planejamento da arquitetura da aplicação.
- Explicação de conceitos relacionados a ASP.NET Core, C# e Entity Framework Core.
- Apoio na elaboração de Controllers, DTOs, Models e Services.
- Auxílio na implementação da comunicação com o gateway de pagamento.
- Apoio na construção da interface HTML, CSS e JavaScript.
- Investigação de erros e revisão de validações.
- Apoio na organização da documentação técnica.

A IA também auxiliou na geração e adaptação de trechos de código utilizados no projeto.

O código foi integrado e testado no ambiente local, incluindo verificações de persistência de dados, chamadas HTTP, criação de pagamentos, simulações de aprovação e recusa e tratamento de respostas de erro.

As respostas da IA foram utilizadas como suporte ao aprendizado e à implementação, não como substitutas da execução e validação da aplicação.

## Execução e hospedagem

O projeto foi desenvolvido e testado localmente.

Não há deploy público disponível nesta versão.

## Observações finais

O PayFlow Store foi desenvolvido com foco em simplicidade, organização de código, integração entre sistemas e experiência do usuário, atendendo aos requisitos principais do desafio técnico Full Stack.