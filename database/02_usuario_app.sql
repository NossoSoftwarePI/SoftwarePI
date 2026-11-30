-- usuário da aplicação com privilégios mínimos
-- executar depois de 01_criar_banco.sql, com um usuário administrador
-- no primeiro uso, troque troque_esta_senha por uma senha forte e exclusiva
-- se o usuário já existir, a senha dele não muda e só as permissões são refeitas
-- em rede, troque 'localhost' pela faixa das estações, por exemplo 'expedite_app'@'192.168.0.%'

create user if not exists 'expedite_app'@'localhost'
    identified by 'troque_esta_senha'
    require ssl;

-- o create acima não muda um usuário que já existe: isto garante o tls também nesse caso
alter user 'expedite_app'@'localhost' require ssl;

revoke all privileges, grant option from 'expedite_app'@'localhost';

grant select on expedite.setores to 'expedite_app'@'localhost';

-- a aplicação só atualiza o controle de bloqueio: não muda setor, perfil, e-mail nem senha
grant select on expedite.funcionarios to 'expedite_app'@'localhost';
grant update (tentativas_falhas, bloqueado_ate) on expedite.funcionarios to 'expedite_app'@'localhost';

-- cadastro de funcionário: só estas colunas; a trigger trg_funcionarios_valida_insercao exige um administrador
grant insert (setor_id, nome, email, senha_hash, senha_salt, senha_iteracoes, senha_cifrada, cargo, is_admin, criado_por)
    on expedite.funcionarios to 'expedite_app'@'localhost';

-- sem delete: a exclusão apenas preenche excluido_em
grant select, insert on expedite.demandas to 'expedite_app'@'localhost';
grant update (setor_id, titulo, descricao, cliente, email_cliente, telefone_cliente, orcamento, prazo,
              status, alterado_por, atualizado_em, excluido_em)
    on expedite.demandas to 'expedite_app'@'localhost';

-- o log só recebe inserções: a aplicação não lê, não altera e não apaga
grant insert on expedite.logs_auditoria to 'expedite_app'@'localhost';

-- historico_status: nenhuma permissão, a tabela é preenchida só pelas triggers
