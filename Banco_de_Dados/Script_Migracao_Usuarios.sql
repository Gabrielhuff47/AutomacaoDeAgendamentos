USE AgendaDB;

/*
  MIGRAÇÃO: criação da tabela USUARIOS (login único para profissionais e clientes).
  Rode UMA vez no banco que já existe. Para um banco novo, use o Script_CriandoTabelaDoSistema.sql.

  O que este script faz:
    1. Cria a tabela USUARIOS.
    2. PROFISSIONAIS: move USUARIO/SENHA para USUARIOS e liga pelo ID_USUARIO.
    3. CLIENTES: move USUARIO/SENHA (se houver dados) para USUARIOS; ID_USUARIO, CPF e EMAIL ficam opcionais.

  Senhas antigas estavam em texto puro. Elas são copiadas como estão e a API troca cada uma
  por um hash BCrypt no primeiro login bem-sucedido do usuário.

  Tudo roda numa transação: se algo der erro, nada é alterado.
  Os comandos que usam colunas novas ficam em EXEC(), porque o SQL Server valida
  as colunas do lote inteiro antes de executar.
*/

SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRAN;

    ---------------------------------------------------------------------------
    -- 1. USUARIOS
    ---------------------------------------------------------------------------
    IF OBJECT_ID('USUARIOS') IS NULL
        EXEC('
        CREATE TABLE USUARIOS (
            ID_USUARIO INT IDENTITY(1,1) PRIMARY KEY,
            [LOGIN] VARCHAR(50) NOT NULL,
            SENHA_HASH VARCHAR(255) NOT NULL,
            PERFIL VARCHAR(20) NOT NULL,
            ATIVO BIT NOT NULL DEFAULT 1,
            USUARIO_ATUALIZACAO VARCHAR(20),
            DATA_ATUALIZACAO DATETIME DEFAULT GETDATE(),
            CONSTRAINT UQ_USUARIOS_LOGIN UNIQUE ([LOGIN]),
            CONSTRAINT CK_USUARIOS_PERFIL CHECK (PERFIL IN (''PROFISSIONAL'', ''CLIENTE''))
        );');

    ---------------------------------------------------------------------------
    -- 2. PROFISSIONAIS
    ---------------------------------------------------------------------------
    IF COL_LENGTH('PROFISSIONAIS', 'ID_USUARIO') IS NULL
        EXEC('ALTER TABLE PROFISSIONAIS ADD ID_USUARIO INT NULL;');

    IF COL_LENGTH('PROFISSIONAIS', 'USUARIO') IS NOT NULL
    BEGIN
        EXEC('
        INSERT INTO USUARIOS ([LOGIN], SENHA_HASH, PERFIL, ATIVO, USUARIO_ATUALIZACAO)
        SELECT P.USUARIO, P.SENHA, ''PROFISSIONAL'', 1, ''MIGRACAO''
        FROM PROFISSIONAIS P
        WHERE P.ID_USUARIO IS NULL;

        UPDATE P
        SET P.ID_USUARIO = U.ID_USUARIO
        FROM PROFISSIONAIS P
        JOIN USUARIOS U ON U.[LOGIN] = P.USUARIO
        WHERE P.ID_USUARIO IS NULL;');

        EXEC('ALTER TABLE PROFISSIONAIS DROP COLUMN USUARIO, SENHA;');
    END

    IF COLUMNPROPERTY(OBJECT_ID('PROFISSIONAIS'), 'ID_USUARIO', 'AllowsNull') = 1
        EXEC('ALTER TABLE PROFISSIONAIS ALTER COLUMN ID_USUARIO INT NOT NULL;');

    IF OBJECT_ID('FK_PROFISSIONAIS_USUARIOS') IS NULL
        EXEC('ALTER TABLE PROFISSIONAIS ADD CONSTRAINT FK_PROFISSIONAIS_USUARIOS
              FOREIGN KEY (ID_USUARIO) REFERENCES USUARIOS(ID_USUARIO) ON DELETE NO ACTION;');

    IF OBJECT_ID('UQ_PROFISSIONAIS_ID_USUARIO') IS NULL
        EXEC('ALTER TABLE PROFISSIONAIS ADD CONSTRAINT UQ_PROFISSIONAIS_ID_USUARIO UNIQUE (ID_USUARIO);');

    ---------------------------------------------------------------------------
    -- 3. CLIENTES
    ---------------------------------------------------------------------------
    IF COL_LENGTH('CLIENTES', 'ID_USUARIO') IS NULL
        EXEC('ALTER TABLE CLIENTES ADD ID_USUARIO INT NULL;');

    IF COL_LENGTH('CLIENTES', 'EMAIL') IS NULL
        EXEC('ALTER TABLE CLIENTES ADD EMAIL VARCHAR(150) NULL;');

    IF COL_LENGTH('CLIENTES', 'USUARIO') IS NOT NULL
    BEGIN
        EXEC('
        INSERT INTO USUARIOS ([LOGIN], SENHA_HASH, PERFIL, ATIVO, USUARIO_ATUALIZACAO)
        SELECT C.USUARIO, C.SENHA, ''CLIENTE'', 1, ''MIGRACAO''
        FROM CLIENTES C
        WHERE C.ID_USUARIO IS NULL;

        UPDATE C
        SET C.ID_USUARIO = U.ID_USUARIO
        FROM CLIENTES C
        JOIN USUARIOS U ON U.[LOGIN] = C.USUARIO AND U.PERFIL = ''CLIENTE''
        WHERE C.ID_USUARIO IS NULL;');

        -- As UNIQUE antigas de USUARIO e CPF têm nome gerado pelo SQL Server; busca e remove.
        DECLARE @sql NVARCHAR(MAX) = N'';

        SELECT @sql += N'ALTER TABLE CLIENTES DROP CONSTRAINT ' + QUOTENAME(kc.name) + N';'
        FROM sys.key_constraints kc
        JOIN sys.index_columns ic ON ic.object_id = kc.parent_object_id AND ic.index_id = kc.unique_index_id
        JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
        WHERE kc.type = 'UQ'
          AND kc.parent_object_id = OBJECT_ID('CLIENTES')
          AND c.name IN ('USUARIO', 'CPF');

        IF @sql <> N''
            EXEC sp_executesql @sql;

        EXEC('ALTER TABLE CLIENTES DROP COLUMN USUARIO, SENHA;');
    END

    IF COLUMNPROPERTY(OBJECT_ID('CLIENTES'), 'CPF', 'AllowsNull') = 0
        EXEC('ALTER TABLE CLIENTES ALTER COLUMN CPF VARCHAR(11) NULL;');

    IF OBJECT_ID('FK_CLIENTES_USUARIOS') IS NULL
        EXEC('ALTER TABLE CLIENTES ADD CONSTRAINT FK_CLIENTES_USUARIOS
              FOREIGN KEY (ID_USUARIO) REFERENCES USUARIOS(ID_USUARIO) ON DELETE NO ACTION;');

    IF OBJECT_ID('UQ_CLIENTES_TELEFONE') IS NULL
        EXEC('ALTER TABLE CLIENTES ADD CONSTRAINT UQ_CLIENTES_TELEFONE UNIQUE (TELEFONE);');

    -- Únicos apenas quando preenchidos (UNIQUE comum no SQL Server só aceita um NULL).
    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_CLIENTES_CPF' AND object_id = OBJECT_ID('CLIENTES'))
        EXEC('CREATE UNIQUE INDEX UX_CLIENTES_CPF ON CLIENTES(CPF) WHERE CPF IS NOT NULL;');

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_CLIENTES_ID_USUARIO' AND object_id = OBJECT_ID('CLIENTES'))
        EXEC('CREATE UNIQUE INDEX UX_CLIENTES_ID_USUARIO ON CLIENTES(ID_USUARIO) WHERE ID_USUARIO IS NOT NULL;');

    COMMIT;
    PRINT 'Migração concluída.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    PRINT 'Migração desfeita. Erro: ' + ERROR_MESSAGE();
    THROW;
END CATCH;

-- Conferência
SELECT U.ID_USUARIO, U.[LOGIN], U.PERFIL, P.ID_PROFISSIONAL, P.NOME
FROM USUARIOS U
LEFT JOIN PROFISSIONAIS P ON P.ID_USUARIO = U.ID_USUARIO;
