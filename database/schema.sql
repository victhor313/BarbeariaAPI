-- =====================================================================
-- Barbearia Tech - estrutura do banco de dados
-- SGBD: MySQL 8.0
-- Autor da modelagem: Victhor Saymon (@victhor313)
--
-- Uso:  mysql -u SEU_USUARIO -p < database/schema.sql
--       mysql -u SEU_USUARIO -p < database/seed.sql
-- =====================================================================

CREATE DATABASE IF NOT EXISTS barbeariatechh
    DEFAULT CHARACTER SET utf8mb4
    COLLATE utf8mb4_0900_ai_ci;

USE barbeariatechh;

-- Remove na ordem inversa das dependências (filhas antes das mães)
DROP TABLE IF EXISTS pagamentos;
DROP TABLE IF EXISTS agendamentos;
DROP TABLE IF EXISTS servicos;
DROP TABLE IF EXISTS barbeiros;
DROP TABLE IF EXISTS clientes;

-- ---------------------------------------------------------------------
-- Clientes
-- senha_hash guarda o hash BCrypt da senha (60 caracteres), nunca a senha.
-- ---------------------------------------------------------------------
CREATE TABLE clientes (
    id_cliente      INT          NOT NULL AUTO_INCREMENT,
    nome            VARCHAR(100) NOT NULL,
    telefone        VARCHAR(20)  NOT NULL,
    email           VARCHAR(100) DEFAULT NULL,
    senha_hash      CHAR(60)     DEFAULT NULL,
    data_nascimento DATE         DEFAULT NULL,
    data_cadastro   TIMESTAMP    NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id_cliente),
    UNIQUE KEY uk_clientes_telefone (telefone),
    UNIQUE KEY uk_clientes_email (email)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- Barbeiros
-- ---------------------------------------------------------------------
CREATE TABLE barbeiros (
    id_barbeiro   INT          NOT NULL AUTO_INCREMENT,
    nome          VARCHAR(100) NOT NULL,
    especialidade VARCHAR(100) DEFAULT NULL,
    telefone      VARCHAR(20)  DEFAULT NULL,
    email         VARCHAR(100) DEFAULT NULL,
    status        ENUM('ATIVO','INATIVO') DEFAULT 'ATIVO',
    PRIMARY KEY (id_barbeiro)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- Serviços oferecidos
-- ---------------------------------------------------------------------
CREATE TABLE servicos (
    id_servico      INT           NOT NULL AUTO_INCREMENT,
    nome_servico    VARCHAR(100)  NOT NULL,
    descricao       TEXT,
    preco           DECIMAL(10,2) NOT NULL,
    duracao_minutos INT           NOT NULL,
    PRIMARY KEY (id_servico)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- Agendamentos (cliente + barbeiro + serviço em data/hora)
-- ---------------------------------------------------------------------
CREATE TABLE agendamentos (
    id_agendamento     INT  NOT NULL AUTO_INCREMENT,
    id_cliente         INT  NOT NULL,
    id_barbeiro        INT  NOT NULL,
    id_servico         INT  NOT NULL,
    data_agendamento   DATE NOT NULL,
    hora_agendamento   TIME NOT NULL,
    status_agendamento ENUM('AGENDADO','CONFIRMADO','CONCLUIDO','CANCELADO') DEFAULT 'AGENDADO',
    observacoes        TEXT,
    data_criacao       TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id_agendamento),
    KEY idx_agendamentos_cliente (id_cliente),
    KEY idx_agendamentos_barbeiro_data (id_barbeiro, data_agendamento),
    KEY idx_agendamentos_servico (id_servico),
    CONSTRAINT fk_agendamentos_cliente  FOREIGN KEY (id_cliente)  REFERENCES clientes  (id_cliente),
    CONSTRAINT fk_agendamentos_barbeiro FOREIGN KEY (id_barbeiro) REFERENCES barbeiros (id_barbeiro),
    CONSTRAINT fk_agendamentos_servico  FOREIGN KEY (id_servico)  REFERENCES servicos  (id_servico)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- Pagamentos (cada pagamento pertence a um agendamento)
-- ---------------------------------------------------------------------
CREATE TABLE pagamentos (
    id_pagamento     INT           NOT NULL AUTO_INCREMENT,
    id_agendamento   INT           NOT NULL,
    valor            DECIMAL(10,2) NOT NULL,
    forma_pagamento  ENUM('DINHEIRO','PIX','CARTAO_CREDITO','CARTAO_DEBITO') NOT NULL,
    status_pagamento ENUM('PENDENTE','PAGO') DEFAULT 'PENDENTE',
    data_pagamento   TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id_pagamento),
    KEY idx_pagamentos_agendamento (id_agendamento),
    CONSTRAINT fk_pagamentos_agendamento FOREIGN KEY (id_agendamento) REFERENCES agendamentos (id_agendamento)
) ENGINE=InnoDB;
