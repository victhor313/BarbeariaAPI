# Barbearia Tech

Sistema acadêmico de agendamento para barbearia, desenvolvido em equipe no curso de Análise e Desenvolvimento de Sistemas (UNIP). O projeto cobre o levantamento de requisitos, a modelagem de um banco de dados relacional em MySQL, uma API em ASP.NET Core (.NET 10) e uma página web de apresentação e agendamento.

> **Status:** em desenvolvimento (projeto acadêmico). A página web ainda não está integrada à API.

## Minha participação

Victhor Saymon ([@victhor313](https://github.com/victhor313)):

- Levantamento e especificação de requisitos (base IEEE 830 e atributos de qualidade da ISO/IEC 25010). O documento será publicado em `docs/`.
- Modelagem do banco de dados relacional em MySQL: tabelas, chaves primárias e estrangeiras, restrições de unicidade, domínios com `ENUM` e dados de teste.
- Rotas da API de cadastro e login de clientes, com consultas parametrizadas e senha armazenada com hash BCrypt.
- Versionamento e integração do trabalho da equipe com Git/GitHub (branches e pull requests).

Demais integrantes: Jordan Silvério (página web: HTML, CSS e JavaScript), iagonagao-arch (rotas de barbeiros na API) e Victor Flohr.

## Tecnologias

| Camada | Tecnologia |
|---|---|
| Banco de dados | MySQL 8.0 |
| API | C# / ASP.NET Core Minimal API (.NET 10), MySql.Data, BCrypt.Net-Next |
| Front-end | HTML, CSS, JavaScript |
| Testes manuais da API | Postman |

## Modelo de dados

```mermaid
erDiagram
    CLIENTES ||--o{ AGENDAMENTOS : "faz"
    BARBEIROS ||--o{ AGENDAMENTOS : "atende"
    SERVICOS ||--o{ AGENDAMENTOS : "compõe"
    AGENDAMENTOS ||--o{ PAGAMENTOS : "gera"

    CLIENTES {
        int id_cliente PK
        varchar nome
        varchar telefone UK
        varchar email UK
        char senha_hash
        date data_nascimento
        timestamp data_cadastro
    }
    BARBEIROS {
        int id_barbeiro PK
        varchar nome
        varchar especialidade
        varchar telefone
        varchar email
        enum status "ATIVO | INATIVO"
    }
    SERVICOS {
        int id_servico PK
        varchar nome_servico
        text descricao
        decimal preco
        int duracao_minutos
    }
    AGENDAMENTOS {
        int id_agendamento PK
        int id_cliente FK
        int id_barbeiro FK
        int id_servico FK
        date data_agendamento
        time hora_agendamento
        enum status_agendamento "AGENDADO | CONFIRMADO | CONCLUIDO | CANCELADO"
        text observacoes
    }
    PAGAMENTOS {
        int id_pagamento PK
        int id_agendamento FK
        decimal valor
        enum forma_pagamento "DINHEIRO | PIX | CARTAO_CREDITO | CARTAO_DEBITO"
        enum status_pagamento "PENDENTE | PAGO"
        timestamp data_pagamento
    }
```

Decisões de modelagem:

- **Integridade referencial:** todo agendamento aponta para um cliente, um barbeiro e um serviço existentes; todo pagamento aponta para um agendamento.
- **Domínios fechados com `ENUM`:** status do agendamento, status do pagamento e forma de pagamento (incluindo PIX) só aceitam valores previstos.
- **Unicidade:** telefone e e-mail identificam o cliente e não podem se repetir.
- **Senha nunca em texto puro:** a tabela guarda só o hash BCrypt (`senha_hash`), gerado pela API no cadastro e conferido no login.
- **Valores monetários em `DECIMAL(10,2)`**, nunca em ponto flutuante.

### Consultas de exemplo

```sql
-- Agenda do dia com cliente, barbeiro e serviço
SELECT a.hora_agendamento, c.nome AS cliente, b.nome AS barbeiro,
       s.nome_servico, a.status_agendamento
FROM agendamentos a
JOIN clientes  c ON c.id_cliente  = a.id_cliente
JOIN barbeiros b ON b.id_barbeiro = a.id_barbeiro
JOIN servicos  s ON s.id_servico  = a.id_servico
WHERE a.data_agendamento = CURDATE()
ORDER BY a.hora_agendamento;

-- Faturamento recebido por forma de pagamento
SELECT forma_pagamento, COUNT(*) AS qtd, SUM(valor) AS total
FROM pagamentos
WHERE status_pagamento = 'PAGO'
GROUP BY forma_pagamento;
```

## Estrutura do repositório

```
├── database/
│   ├── schema.sql        # criação do banco e das tabelas (MySQL 8.0)
│   └── seed.sql          # dados fictícios para teste
├── web/                  # página web (HTML, CSS, JS)
├── Program.cs            # API (ASP.NET Core Minimal API)
├── BarbeariaAPI.csproj
└── appsettings.json
```

## Como executar

Pré-requisitos: MySQL 8.0 e .NET SDK 10.

1. Crie o banco e carregue os dados de teste:
   ```bash
   mysql -u root -p < database/schema.sql
   mysql -u root -p < database/seed.sql
   ```
2. Informe a string de conexão sem gravá-la no código (user-secrets do .NET):
   ```bash
   dotnet user-secrets init
   dotnet user-secrets set "ConnectionStrings:Barbearia" "Server=127.0.0.1;Database=barbeariatechh;Uid=SEU_USUARIO;Pwd=SUA_SENHA;Port=3306;"
   ```
   Alternativa: variável de ambiente `ConnectionStrings__Barbearia` com o mesmo valor. Sem ela, a API não sobe e avisa qual configuração falta.
3. Rode a API:
   ```bash
   dotnet run
   ```
   A API sobe em `http://localhost:5151`.

## Endpoints

| Método | Rota | Descrição |
|---|---|---|
| GET | `/` | Verifica se a API está no ar |
| POST | `/api/cadastrar` | Cadastra cliente (bloqueia telefone ou e-mail duplicado) |
| POST | `/api/login` | Autentica cliente por e-mail ou telefone |
| GET | `/api/barbeiros` | Lista barbeiros |
| POST | `/api/barbeiros` | Cadastra barbeiro |

Exemplo de cadastro:

```json
POST /api/cadastrar
{
  "nome": "Cliente Teste",
  "telefone": "11900000000",
  "email": "cliente@exemplo.com",
  "senha": "trocar123"
}
```

## Próximos passos

- [ ] Integrar a página de agendamento à API.
- [ ] Rotas de agendamento com bloqueio de horário duplicado para o mesmo barbeiro.
- [ ] Testes automatizados das rotas.
- [ ] Publicar o documento de requisitos em `docs/`.

## Licença

Projeto acadêmico, sem fins comerciais.
