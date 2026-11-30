-- triggers de auditoria, integridade e isolamento de setores
-- executar depois de 01_criar_banco.sql, com um usuário administrador
-- o script pode ser executado de novo: ele remove e recria cada trigger

-- garante os acentos das regras e mensagens, seja qual for o charset do cliente
set names utf8mb4;

use expedite;

drop trigger if exists trg_logs_bloqueia_update;
drop trigger if exists trg_logs_bloqueia_delete;
drop trigger if exists trg_historico_bloqueia_update;
drop trigger if exists trg_historico_bloqueia_delete;
drop trigger if exists trg_demandas_valida_insercao;
drop trigger if exists trg_demandas_valida_alteracao;
drop trigger if exists trg_demandas_historico_insercao;
drop trigger if exists trg_demandas_historico_status;
drop trigger if exists trg_funcionarios_auditoria;
drop trigger if exists trg_funcionarios_valida_insercao;

delimiter $$

-- segurança: log e histórico só aceitam inserção

create trigger trg_logs_bloqueia_update
before update on logs_auditoria
for each row
begin
    signal sqlstate '45000' set message_text = 'O log de auditoria não pode ser alterado.';
end$$

create trigger trg_logs_bloqueia_delete
before delete on logs_auditoria
for each row
begin
    signal sqlstate '45000' set message_text = 'O log de auditoria não pode ser apagado.';
end$$

create trigger trg_historico_bloqueia_update
before update on historico_status
for each row
begin
    signal sqlstate '45000' set message_text = 'O histórico de status não pode ser alterado.';
end$$

create trigger trg_historico_bloqueia_delete
before delete on historico_status
for each row
begin
    signal sqlstate '45000' set message_text = 'O histórico de status não pode ser apagado.';
end$$

-- isolamento e integridade das demandas

create trigger trg_demandas_valida_insercao
before insert on demandas
for each row
begin
    if new.status <> 'Na Fila' then
        signal sqlstate '45000' set message_text = 'Toda demanda nova precisa entrar como Na Fila.';
    end if;

    if not exists (
        select 1 from funcionarios f
        where f.id = new.criado_por and f.ativo = true and (f.is_admin = true or f.setor_id = new.setor_id)) then
        signal sqlstate '45000' set message_text = 'Acesso negado: você não pode criar demandas para outro setor.';
    end if;
end$$

create trigger trg_demandas_valida_alteracao
before update on demandas
for each row
begin
    if not exists (
        select 1 from funcionarios f
        where f.id = new.alterado_por and f.ativo = true and (f.is_admin = true or f.setor_id = old.setor_id)) then
        signal sqlstate '45000' set message_text = 'Acesso negado: você não pode alterar dados de outro setor.';
    end if;

    if new.setor_id <> old.setor_id and not exists (
        select 1 from funcionarios f where f.id = new.alterado_por and f.is_admin = true) then
        signal sqlstate '45000' set message_text = 'Acesso negado: só um administrador muda o setor de uma demanda.';
    end if;

    if (old.status = 'Na Fila' and new.status = 'Concluída')
        or (old.status = 'Concluída' and new.status = 'Na Fila') then
        signal sqlstate '45000' set message_text = 'A demanda precisa passar por Em Progresso.';
    end if;
end$$

-- auditoria: cada mudança de status vai para o histórico, sem depender do código c#

create trigger trg_demandas_historico_insercao
after insert on demandas
for each row
begin
    insert into historico_status (demanda_id, status_novo, funcionario_id)
    values (new.id, new.status, new.criado_por);
end$$

create trigger trg_demandas_historico_status
after update on demandas
for each row
begin
    if new.status <> old.status then
        insert into historico_status (demanda_id, status_anterior, status_novo, funcionario_id)
        values (new.id, old.status, new.status, new.alterado_por);
    end if;
end$$

-- auditoria: mudanças de privilégio e de senha, mesmo se feitas direto no banco
-- o hash da senha nunca entra no log

create trigger trg_funcionarios_auditoria
after update on funcionarios
for each row
begin
    if new.setor_id <> old.setor_id or new.cargo <> old.cargo
        or new.is_admin <> old.is_admin or new.ativo <> old.ativo then
        insert into logs_auditoria (acao, descricao, usuario_banco)
        values ('alterar_privilegios', left(concat('Privilégios alterados para: ', new.email), 255), left(user(), 100));
    end if;

    if new.senha_hash <> old.senha_hash or not (new.senha_cifrada <=> old.senha_cifrada) then
        insert into logs_auditoria (acao, descricao, usuario_banco)
        values ('alterar_senha', left(concat('Senha alterada para: ', new.email), 255), left(user(), 100));
    end if;
end$$

-- segurança: só um administrador ativo cadastra funcionários. A trigger confere o criado_por
-- informado, que vem do aplicativo: quem usar a credencial do banco fora dele pode informar o id
-- de um administrador (veja "Acesso direto ao banco" em Riscos conhecidos, no README)

create trigger trg_funcionarios_valida_insercao
before insert on funcionarios
for each row
begin
    if not exists (
        select 1 from funcionarios f
        where f.id = new.criado_por and f.ativo = true and f.is_admin = true) then
        signal sqlstate '45000' set message_text = 'Acesso negado: só um administrador cadastra funcionários.';
    end if;
end$$

delimiter ;
