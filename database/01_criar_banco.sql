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
    -- sha-256 de salt + senha, em hexadecimal
    senha_hash        char(64)         not null,
    senha_salt        char(32)         not null,
    cargo             varchar(80)      not null,
    is_admin          boolean          not null default false,
    ativo             boolean          not null default true,
    tentativas_falhas tinyint unsigned not null default 0,
    bloqueado_ate     datetime         null,
    constraint pk_funcionarios primary key (id),
    constraint uq_funcionarios_email unique (email),
    constraint fk_funcionarios_setor foreign key (setor_id) references setores (id)
) engine = innodb;
