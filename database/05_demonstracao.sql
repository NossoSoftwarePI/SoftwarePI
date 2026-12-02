-- roteiro de consultas para a apresentação; não altera nada

-- criptografia: rode depois de cadastrar um funcionário pela tela "Novo Funcionário"
--    senha_hash é o pbkdf2 usado no login e não pode ser revertido
--    senha_cifrada é o aes-256-gcm, que a ferramenta ExpediteCripto decifra com a chave
select * from expedite.funcionarios;

select id, email, senha_cifrada
from expedite.funcionarios
where senha_cifrada is not null
order by id desc;

-- o cadastro fica no log, com o e-mail e sem senha
select id, funcionario_id, acao, descricao, data_hora
from expedite.logs_auditoria
order by id desc
limit 10;
