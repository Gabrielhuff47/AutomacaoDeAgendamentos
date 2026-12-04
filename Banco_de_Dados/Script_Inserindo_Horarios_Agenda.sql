USE AgendaDB;

-- Agenda recorrente | Profissional 1 | Seg-Sex | 08:00-12:00 e 13:00-18:00
INSERT INTO AGENDA (ID_PROFISSIONAL, DIAS_SEMANA, HORA_INICIO, HORA_FIM, USUARIO_ATUALIZACAO)
VALUES
    (1, 1, '08:00:00', '12:00:00', 'sistema'),  -- Segunda manhã
    (1, 1, '13:00:00', '18:00:00', 'sistema'),  -- Segunda tarde
    (1, 2, '08:00:00', '12:00:00', 'sistema'),  -- Terça manhã
    (1, 2, '13:00:00', '18:00:00', 'sistema'),  -- Terça tarde
    (1, 3, '08:00:00', '12:00:00', 'sistema'),  -- Quarta manhã
    (1, 3, '13:00:00', '18:00:00', 'sistema'),  -- Quarta tarde
    (1, 4, '08:00:00', '12:00:00', 'sistema'),  -- Quinta manhã
    (1, 4, '13:00:00', '18:00:00', 'sistema'),  -- Quinta tarde
    (1, 5, '08:00:00', '12:00:00', 'sistema'),  -- Sexta manhã
    (1, 5, '13:00:00', '18:00:00', 'sistema');  -- Sexta tarde