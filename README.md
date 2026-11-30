# SoftwarePI

Repositório do grupo de Andrey, Luca, Adrian e Lucas para o Projeto do Projeto Integrador 4.

O sistema é a central de demandas da Expedite, em C#, Guna UI2 e MySQL.

## Como executar

Requisitos: Windows, Visual Studio com .NET Framework 4.7.2 e MySQL 8.0.16 ou superior.

1. Com um usuário administrador do MySQL, execute `database/01_criar_banco.sql`.
2. Em `database/02_usuario_app.sql`, troque `troque_esta_senha` por uma senha forte e execute o script. Não faça commit do arquivo com a senha real.
3. Execute `database/03_triggers.sql`. O script usa `delimiter`; se o seu programa de SQL não aceitar esse comando, use o cliente `mysql` em linha de comando.
4. Defina a senha do banco em uma variável de ambiente e abra o Visual Studio depois disso:

```bash
setx EXPEDITE_DB_SENHA "a-senha-do-passo-2"
```

5. Abra `WindowsFormsApp1/WindowsFormsApp1.slnx` e compile a solução. Os pacotes NuGet são restaurados na compilação.
6. Gere a chave de criptografia e guarde-a na raiz do repositório, em um arquivo `.env`, a partir do modelo `.env.example`:

```bash
ExpediteCripto/bin/Debug/net472/ExpediteCripto.exe gerar-chave
```

   Cole a linha `EXPEDITE_CHAVE_CRIPTO=...` no `.env`. Como alternativa, use `setx EXPEDITE_CHAVE_CRIPTO "..."`, que tem prioridade sobre o `.env`. O `.env` está no `.gitignore` e nunca deve ir para o Git. Sem a chave, o login funciona, mas o cadastro de funcionários fica bloqueado.
7. Execute o `WindowsFormsApp1`.

O servidor, a porta, o banco e o usuário ficam em `WindowsFormsApp1/App.config`.

## Usuários de teste

A senha de todos é `Teste1234`, que segue a regra do sistema (8 a 64 caracteres, com letras e números). Eles existem só para testes.

| E-mail | Setor | Perfil |
|---|---|---|
| `mateus.orsoni@expedite.local` | TI | Administrador |
| `rafael.fazzi@expedite.local` | Comercial | Administrador |
| `andrews.matsubara@expedite.local` | TI | Funcionário |
| `joao.santos@expedite.local` | Comercial | Funcionário |

## Estrutura

| Pasta | Conteúdo |
|---|---|
| `database/` | Criação do banco, usuário de privilégios mínimos, triggers e roteiro da demonstração (`05_demonstracao.sql`) |
| `WindowsFormsApp1/Forms/` | `LoginForm`, `MainPageForm`, `DemandaModalForm` e `CadastroFuncionarioForm`, com o SQL em ADO.NET direto, além do tema e das mensagens |
| `WindowsFormsApp1/Models/` | `Funcionario` (e `Administrador`), `Setor`, `Demanda` e `LogAuditoria` |
| `WindowsFormsApp1/Database/` | `ConnectionManager`: conexão com TLS e gravação de logs |
| `WindowsFormsApp1/Security/` | `CryptoService` (AES-256-GCM), `ChaveCripto`, `CryptoHelper` (PBKDF2), `ValidadorEntrada`, `SessionManager` e `LoginBlocker` |
| `ExpediteCripto/` | Ferramenta de linha de comando que gera a chave e decifra a senha na demonstração |

## Criptografia de senhas

Ao cadastrar um funcionário, a senha vai para o banco de duas formas, e nunca em texto puro:

| Coluna | Algoritmo | Reversível? | Uso |
|---|---|---|---|
| `senha_hash` | PBKDF2-HMAC-SHA512, 210.000 iterações, salt aleatório | Não | Login do dia a dia |
| `senha_cifrada` | AES-256-GCM, chave de 256 bits, nonce aleatório | Sim, com a chave | Demonstração da criptografia |

**Onde acontece cada etapa:**
- **Criptografia:** `CadastroFuncionarioForm.InserirFuncionario` chama `CryptoService.Cifrar` antes do `insert`. O valor já sai do aplicativo cifrado.
- **Descriptografia:** só em `ExpediteCripto` (`decifrar`), que chama `CryptoService.Decifrar`. O aplicativo nunca decifra senhas.
- **Login:** `LoginForm.Autenticar` calcula o PBKDF2 da senha digitada e compara com `senha_hash`. Não usa a chave.
- **Chave:** `ChaveCripto.Carregar` lê `EXPEDITE_CHAVE_CRIPTO` da variável de ambiente ou do `.env`. Ela nunca aparece no código, no `App.config`, em logs ou em mensagens de erro.

**Detalhes do AES-GCM:**
- O valor gravado é `v1.` + Base64(nonce + texto cifrado + tag).
- O nonce é aleatório, então a mesma senha gera um valor diferente a cada cadastro.
- A tag de autenticação recusa qualquer valor alterado no banco.
- O e-mail do funcionário entra como dado associado. Por isso, o valor cifrado de um funcionário copiado para outro não decifra.
- O .NET Framework 4.7.2 não tem AES-GCM nativo, então a implementação é a da biblioteca BouncyCastle.

### Roteiro da demonstração

1. Entre como administrador (`mateus.orsoni@expedite.local`) e clique em **Novo Funcionário**.
2. Cadastre alguém ao vivo, por exemplo `aluno@expedite.local` com a senha `Demo2026!`.
3. No MySQL, rode `select * from expedite.funcionarios;` (está em `database/05_demonstracao.sql`). As colunas `senha_hash` e `senha_cifrada` mostram valores ilegíveis.
4. Copie o valor de `senha_cifrada` e decifre:

```bash
ExpediteCripto/bin/Debug/net472/ExpediteCripto.exe decifrar "v1.cole-o-valor-aqui" aluno@expedite.local
```

5. A senha original aparece. Para mostrar a autenticação do GCM, troque um caractere do valor ou use outro e-mail: a decifragem é recusada.
6. Em `logs_auditoria`, o cadastro aparece com o e-mail (`aluno@expedite.local`) e sem a senha.

### Senha reversível em produção: por que não fazer

Guardar uma senha de forma reversível só se justifica aqui, para a demonstração. Em um sistema real, o certo é guardar apenas o hash lento (`bcrypt`, `Argon2` ou PBKDF2), como este projeto já faz no login.
- **A chave vira um ponto único de falha:** quem obtiver a chave e o banco lê a senha de todos, de uma vez. Com hash, cada senha precisa ser quebrada por força bruta, uma a uma.
- **Senhas reutilizadas:** muitas pessoas usam a mesma senha em outros serviços, então o vazamento afeta também e-mail, banco e redes sociais.
- **Ninguém precisa ler a senha:** o sistema só precisa saber se a senha digitada está certa, e o hash responde isso. Recuperação de conta se faz com redefinição, nunca enviando a senha antiga.
- **Neste projeto:** a chave fica em `.env` ou em variável de ambiente, sem criptografia, nos computadores que fazem cadastro. Em produção, ela deveria ficar em um cofre de chaves (Azure Key Vault, AWS KMS ou um HSM), com rotação e acesso auditado.

## Isolamento de setores

Funcionários só veem e alteram demandas do próprio setor. Administradores acessam todos os setores. A regra é conferida em três pontos:

1. **C#:** `SessionManager.GarantirAcessoAoSetor`, com o setor atual lido do banco, nunca o enviado pela tela.
2. **SQL:** o filtro `(setor_id = @setor_id or @is_admin = true)` no `where`.
3. **Triggers:** `trg_demandas_valida_*` confere o setor de quem altera.

## Proteção de login

Depois de 5 falhas consecutivas, os campos e o botão de login ficam desabilitados por 1 minuto, com contagem regressiva na tela (`LoginBlocker`). O banco mantém um bloqueio igual por conta (`bloqueado_ate`), para fechar e abrir o programa não burlar a regra de uma conta existente.

## Proteção de sessão

- **Inatividade:** depois de 15 minutos sem tecla, clique ou movimento do mouse no programa, a sessão é encerrada. As janelas abertas fecham, os dados não salvos são descartados e o login aparece com um aviso. Mexer no mouse depois disso não reabre a sessão: só um novo login.
- **Tempo configurável:** o limite fica em `SessaoMinutosInatividade`, no `App.config` (de 1 a 60 minutos). Para demonstrar na apresentação, use `1`.
- **Relógio:** a contagem usa um relógio que não depende da hora do Windows, então mudar a hora do computador não prolonga a sessão.
- **Campos de senha:** o campo do login é limpo depois de cada tentativa, inclusive quando ela falha por erro de conexão. No cadastro, os campos são limpos ao salvar ou cancelar.

## Auditoria

`logs_auditoria` registra falhas e sucessos de login, cadastro de funcionários, além de criação, edição, mudança de status e exclusão de demandas, com quem fez, quando e em qual registro. O log das demandas e do cadastro é gravado na mesma transação da alteração.

Os logs nunca recebem senhas nem chaves. O e-mail é gravado por extenso, sem máscara.

## Banco de dados

O banco tem 5 tabelas (`setores`, `funcionarios`, `demandas`, `logs_auditoria` e `historico_status`) e 10 triggers.

| Trigger | Função |
|---|---|
| `trg_logs_bloqueia_update`, `trg_logs_bloqueia_delete` | Impedem alterar ou apagar o log |
| `trg_historico_bloqueia_update`, `trg_historico_bloqueia_delete` | Impedem alterar ou apagar o histórico |
| `trg_demandas_valida_insercao`, `trg_demandas_valida_alteracao` | Conferem setor e fluxo de status |
| `trg_demandas_historico_insercao`, `trg_demandas_historico_status` | Gravam o histórico de status |
| `trg_funcionarios_auditoria` | Registra mudanças de privilégio e de senha, sem gravar o hash |
| `trg_funcionarios_valida_insercao` | Só aceita cadastro de funcionário feito por um administrador ativo |

## Segurança

| Ameaça | Proteção |
|---|---|
| SQL Injection | Todas as queries usam parâmetros |
| Senhas vazadas | PBKDF2-HMAC-SHA512 com salt, comparado em tempo constante, e cópia em AES-256-GCM só para a demonstração |
| Força bruta no login | Bloqueio de 1 minuto após 5 falhas, na tela e no banco |
| Computador esquecido aberto | Sessão encerrada após 15 minutos sem uso |
| Acesso indevido | Regra de setor em C#, no SQL e nas triggers; cadastro só para administrador, em C# e por trigger |
| Entradas inválidas | Formato e tamanho de e-mail, regra de senha (8 a 64 caracteres, com letras e números) e limites iguais aos das colunas |
| Vazamento em logs | Sem senha nem chave |
| Interceptação na rede | TLS obrigatório na conexão e no usuário do banco (`require ssl`) |
| Segredos no código | Senha do banco e chave de criptografia em variável de ambiente ou `.env`, fora do Git |
| Exposição de detalhes internos | Erros mostrados sem stack trace |
| Perda de dados | Exclusão lógica de demandas e log imutável |

Cabeçalhos HTTP de segurança, proteção contra XSS e rate limiting de API são proteções de aplicações web. Este é um aplicativo desktop: ele não interpreta HTML nem recebe requisições HTTP. Os equivalentes aqui são o bloqueio de login e as validações de entrada.

## Riscos conhecidos

- **Senha reversível:** quem tiver a chave e acesso ao banco decifra a senha de todos os funcionários cadastrados pelo aplicativo. Veja "Senha reversível em produção".
- **Chave em texto puro:** o `.env` e a variável de ambiente não são criptografados, e qualquer programa da mesma conta do Windows pode lê-los.
- **Acesso direto ao banco:** o aplicativo conecta ao MySQL com um único usuário, e a senha fica na conta do Windows de cada funcionário. Ler a variável de ambiente é trivial, então qualquer funcionário pode usar essa credencial fora do aplicativo. Com ela, é possível:
  - consultar demandas de todos os setores, dados de clientes e hashes de senha, já que a autenticação acontece no cliente;
  - alterar demandas de qualquer setor informando em `alterado_por` o id de um administrador, sem que o verdadeiro autor seja registrado;
  - inserir entradas falsas em `logs_auditoria`, com qualquer `funcionario_id`;
  - zerar `tentativas_falhas` e `bloqueado_ate`;
  - restaurar demandas excluídas, limpando `excluido_em`;
  - cadastrar funcionários, inclusive administradores, informando em `criado_por` o id de um administrador.

  A credencial do banco não permite ler `senha_cifrada` em texto puro, porque decifrar exige também a chave.

  Assim, o isolamento de setores e a integridade do log só valem para quem usa o aplicativo. A correção exigiria um servidor de aplicação entre os clientes e o banco, ou procedimentos armazenados com autenticação própria.
- **Bloqueio de login:** o contador da tela recomeça ao reabrir o programa. O bloqueio no banco só vale para e-mails que existem.
- **Variável de ambiente:** ela não é criptografada, e qualquer programa da mesma conta do Windows pode lê-la.
- **Certificado do servidor:** `SslMode=Required` criptografa a conexão, mas não valida o certificado.
- **Campo de senha:** em testes, ele ficou legível por ferramentas de automação de interface do Windows, mesmo aparecendo mascarado na tela.
- **Funções ausentes:** não há troca de senha, edição nem desativação de funcionários pela tela.
- **Contas de teste:** as 4 contas do script de criação não têm `senha_cifrada`, porque o valor depende da chave de cada instalação.
- **Edição simultânea:** vale a última gravação.
- **Limite das triggers:** um administrador do MySQL pode removê-las, e `truncate` e `drop` não as disparam.
- **LGPD:** nome, e-mail e telefone de clientes são dados pessoais.
