USE AgendaDB;

-- Agenda recorrente | Profissional 1 | Seg-Sex | 08:00-12:00 e 13:00-18:00
INSERT INTO AGENDA (ID_PROFISSIONAL, DIAS_SEMANA, HORA_INICIO, HORA_FIM, USUARIO_ATUALIZACAO)
VALUES
    (2, 1, '08:00:00', '12:00:00', 'sistema'),  -- Segunda manhã
    (2, 1, '13:00:00', '18:00:00', 'sistema'),  -- Segunda tarde
    (2, 2, '08:00:00', '12:00:00', 'sistema'),  -- Terça manhã
    (2, 2, '13:00:00', '18:00:00', 'sistema'),  -- Terça tarde
    (2, 3, '08:00:00', '12:00:00', 'sistema'),  -- Quarta manhã
    (2, 3, '13:00:00', '18:00:00', 'sistema'),  -- Quarta tarde
    (2, 4, '08:00:00', '12:00:00', 'sistema'),  -- Quinta manhã
    (2, 4, '13:00:00', '18:00:00', 'sistema'),  -- Quinta tarde
    (2, 5, '08:00:00', '12:00:00', 'sistema'),  -- Sexta manhã
    (2, 5, '13:00:00', '18:00:00', 'sistema');  -- Sexta tarde