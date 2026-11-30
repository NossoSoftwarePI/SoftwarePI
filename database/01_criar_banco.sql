    -- expedite: criação do banco e dados de teste
-- executar com um usuário administrador (mysql 8.0.16 ou superior)
-- o script para se o banco já existir, para não sobrescrever dados
-- para recriar o banco, descomente a linha abaixo: ela apaga todos os dados de expedite

-- drop database if exists expedite;

set names utf8mb4;

create database expedite
    character set utf8mb4
    collate utf8mb4_0900_ai_ci;

use expedite;

create table setores (
    id   int unsigned not null auto_increment,
    nome varchar(80)  not null,
    constraint pk_setores primary key (id),
    constraint uq_setores_nome unique (nome)
) engine = innodb;

create table funcionarios (
    id                int unsigned     not null auto_increment,
    setor_id          int unsigned     not null,
    nome              varchar(120)     not null,
    email             varchar(150)     not null,
    -- login: pbkdf2-hmac-sha512 da senha com o salt, em hexadecimal (não pode ser revertido)
    senha_hash        char(64)         not null,
    senha_salt        char(32)         not null,
    senha_iteracoes   int unsigned     not null default 210000,
    -- demonstração: aes-256-gcm da senha, no formato v1.base64(nonce + cifra + tag) (reversível com a chave)
    senha_cifrada     varchar(512)     null,
    cargo             varchar(80)      not null,
    is_admin          boolean          not null default false,
    ativo             boolean          not null default true,
    tentativas_falhas tinyint unsigned not null default 0,
    bloqueado_ate     datetime         null,
    -- administrador que fez o cadastro (null nos dados de teste)
    criado_por        int unsigned     null,
    constraint pk_funcionarios primary key (id),
    constraint uq_funcionarios_email unique (email),
    constraint fk_funcionarios_setor foreign key (setor_id) references setores (id),
    constraint fk_funcionarios_criado_por foreign key (criado_por) references funcionarios (id)
) engine = innodb;

create table demandas (
    id               int unsigned   not null auto_increment,
    setor_id         int unsigned   not null,
    titulo           varchar(150)   not null,
    descricao        text           null,
    cliente          varchar(120)   not null,
    email_cliente    varchar(150)   not null,
    telefone_cliente varchar(20)    not null,
    orcamento        decimal(12, 2) not null,
    prazo            date           not null,
    status           enum('Na Fila', 'Em Progresso', 'Concluída') not null default 'Na Fila',
    -- quem criou e quem alterou por último: usados pelas triggers de setor e de histórico
    criado_por       int unsigned   not null,
    alterado_por     int unsigned   not null,
    criado_em        datetime       not null default (utc_timestamp()),
    atualizado_em    datetime       not null default (utc_timestamp()),
    excluido_em      datetime       null,
    constraint pk_demandas primary key (id),
    constraint fk_demandas_setor foreign key (setor_id) references setores (id),
    constraint fk_demandas_criado_por foreign key (criado_por) references funcionarios (id),
    constraint fk_demandas_alterado_por foreign key (alterado_por) references funcionarios (id),
    constraint ck_demandas_titulo check (char_length(trim(titulo)) > 0),
    constraint ck_demandas_cliente check (char_length(trim(cliente)) > 0),
    constraint ck_demandas_orcamento check (orcamento >= 0),
    index ix_demandas_setor (setor_id, excluido_em)
) engine = innodb;

-- rastreabilidade: falhas de segurança e alterações de dados sensíveis, sem nunca guardar senha
create table logs_auditoria (
    id             bigint unsigned not null auto_increment,
    funcionario_id int unsigned    null,
    demanda_id     int unsigned    null,
    acao           enum('login_ok', 'login_falha', 'criar_demanda', 'editar_demanda', 'alterar_status',
                        'excluir_demanda', 'alterar_senha', 'alterar_privilegios', 'criar_funcionario') not null,
    descricao      varchar(255)    not null,
    usuario_banco  varchar(100)    null,
    data_hora      datetime(3)     not null default (utc_timestamp(3)),
    constraint pk_logs_auditoria primary key (id),
    constraint fk_logs_funcionario foreign key (funcionario_id) references funcionarios (id),
    constraint fk_logs_demanda foreign key (demanda_id) references demandas (id),
    index ix_logs_data_hora (data_hora)
) engine = innodb;

-- preenchida só por trigger: a aplicação não tem nenhuma permissão nesta tabela
create table historico_status (
    id              bigint unsigned not null auto_increment,
    demanda_id      int unsigned    not null,
    status_anterior enum('Na Fila', 'Em Progresso', 'Concluída') null,
    status_novo     enum('Na Fila', 'Em Progresso', 'Concluída') not null,
    funcionario_id  int unsigned    not null,
    data_hora       datetime(3)     not null default (utc_timestamp(3)),
    constraint pk_historico_status primary key (id),
    constraint fk_historico_demanda foreign key (demanda_id) references demandas (id),
    constraint fk_historico_funcionario foreign key (funcionario_id) references funcionarios (id)
) engine = innodb;

-- dados de teste: a senha de todos é Teste1234, e os clientes são fictícios
-- as contas de teste não têm senha_cifrada: ela depende da chave de cada instalação e é
-- gravada pelo aplicativo quando um administrador cadastra um funcionário

insert into setores (id, nome) values
    (1, 'TI'),
    (2, 'Comercial');

insert into funcionarios (id, setor_id, nome, email, senha_hash, senha_salt, cargo, is_admin) values
    (1, 1, 'Mateus Orsoni',     'mateus.orsoni@expedite.local',     '24fcbcfae0e2fe06ac6fc5d7ebcf87d4b37dfc61a204b3ddd4aff5bf97cfad15', '2ef7d0e947bbb9bd691c5141fee1d2f1', 'Sócio e Desenvolvedor',     true),
    (2, 2, 'Rafael Fazzi',      'rafael.fazzi@expedite.local',      '1abae5fbad0346bc524fe236e3821d9277fd8704ef33d2d82458dd1aab822c84', '425be137b250b852d8238717ed18f9ad', 'Sócio e Piloto',            true),
    (3, 1, 'Andrews Matsubara', 'andrews.matsubara@expedite.local', '43af2c282ba1a393977a5d650b51e306062ec1a1f8a3e5cdd0cbd5348b2a9388', '31d39646abf8fc347f62b0f8529fa675', 'Desenvolvedor de Sistemas', false),
    (4, 2, 'João Vitor Santos', 'joao.santos@expedite.local',       '929d337482d46409ae59a658e85f61d005445fe33f928deb14bc71f44ee953de', 'c3c4e9a1533ddc8ecfa5fb0e7d2036bf', 'Atendimento ao Público',    false);

insert into demandas
    (setor_id, titulo, descricao, cliente, email_cliente, telefone_cliente, orcamento, prazo, status, criado_por, alterado_por)
values
    (1, 'Processar arquivos do cliente', 'Processar o lote recebido no sistema web interno.', 'Cliente Exemplo Alfa',  'alfa@example.com',  '11900000001', 1500.00, date_add(utc_date(), interval 5 day), 'Em Progresso', 1, 1),
    (1, 'Corrigir relatório do sistema', 'O total do relatório aparece incorreto.',           'Cliente Exemplo Beta',  'beta@example.com',  '11900000002',  800.00, date_add(utc_date(), interval 9 day), 'Na Fila',      3, 3),
    (2, 'Enviar proposta comercial',     'Cliente pediu o orçamento detalhado.',              'Cliente Exemplo Delta', 'delta@example.com', '11900000004', 4200.00, date_add(utc_date(), interval 3 day), 'Em Progresso', 2, 2),
    (2, 'Retornar contato do site',      'Contato recebido pelo formulário.',                 'Cliente Exemplo Gama',  'gama@example.com',  '11900000005',  650.00, date_add(utc_date(), interval 2 day), 'Na Fila',      4, 4);

insert into historico_status (demanda_id, status_novo, funcionario_id)
select id, status, criado_por
from demandas;
