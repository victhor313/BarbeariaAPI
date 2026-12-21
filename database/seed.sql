-- =====================================================================
-- Barbearia Tech - dados FICTÍCIOS para teste (MySQL 8.0)
-- Rode depois do schema.sql. Nenhum dado aqui pertence a pessoa real.
-- Os clientes de teste não têm senha: cadastre um pela rota /api/cadastrar
-- para testar o login (a API grava a senha com hash BCrypt).
-- =====================================================================

USE barbeariatechh;

INSERT INTO clientes (id_cliente, nome, telefone, email, data_nascimento) VALUES
    (1, 'Ana Teste',    '11900000001', 'ana.teste@exemplo.com',    '2000-01-15'),
    (2, 'Carlos Souza', '11900000002', 'carlos.souza@exemplo.com', '1998-11-20');

INSERT INTO barbeiros (id_barbeiro, nome, especialidade, telefone, email, status) VALUES
    (1, 'Marcos Barber', 'Degradê e Navalhado', '11900000101', 'marcos@barbearia.exemplo.com', 'ATIVO'),
    (2, 'Lucas Fade',    'Corte Social',        '11900000102', 'lucas@barbearia.exemplo.com',  'ATIVO');

INSERT INTO servicos (id_servico, nome_servico, descricao, preco, duracao_minutos) VALUES
    (1, 'Corte Masculino', 'Corte tradicional masculino', 35.00, 40),
    (2, 'Barba',           'Modelagem completa da barba', 25.00, 30),
    (3, 'Corte + Barba',   'Pacote completo',             55.00, 60);

INSERT INTO agendamentos (id_agendamento, id_cliente, id_barbeiro, id_servico, data_agendamento, hora_agendamento, status_agendamento) VALUES
    (1, 1, 1, 3, '2026-05-10', '14:00:00', 'AGENDADO'),
    (2, 2, 2, 1, '2026-05-11', '16:30:00', 'CONFIRMADO');

INSERT INTO pagamentos (id_pagamento, id_agendamento, valor, forma_pagamento, status_pagamento) VALUES
    (1, 1, 55.00, 'PIX',            'PAGO'),
    (2, 2, 35.00, 'CARTAO_CREDITO', 'PENDENTE');
