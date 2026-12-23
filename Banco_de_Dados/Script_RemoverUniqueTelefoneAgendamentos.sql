USE AgendaDB;

-- A coluna TELEFONE_CLIENTE da tabela AGENDAMENTOS foi criada com UNIQUE.
-- Isso impede que o mesmo cliente tenha mais de um agendamento (inclusive na remarcação,
-- que cria um novo registro com o mesmo telefone). Este script remove essa restrição.
-- O nome da constraint foi gerado automaticamente pelo SQL Server, por isso é buscado dinamicamente.

DECLARE @NomeConstraint SYSNAME;

SELECT @NomeConstraint = kc.name
FROM sys.key_constraints kc
JOIN sys.index_columns ic ON ic.object_id = kc.parent_object_id AND ic.index_id = kc.unique_index_id
JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
WHERE kc.type = 'UQ'
  AND kc.parent_object_id = OBJECT_ID('AGENDAMENTOS')
  AND c.name = 'TELEFONE_CLIENTE';

IF @NomeConstraint IS NOT NULL
BEGIN
    EXEC('ALTER TABLE AGENDAMENTOS DROP CONSTRAINT ' + @NomeConstraint);
    PRINT 'Constraint ' + @NomeConstraint + ' removida.';
END
ELSE
    PRINT 'Nenhuma constraint UNIQUE encontrada em AGENDAMENTOS.TELEFONE_CLIENTE.';
