# SoftwarePI

Repositório do grupo de Andrey, Luca, Adrian e Lucas para o Projeto do Projeto Integrador 4.

Central de demandas da Expedite: funcionários registram e acompanham demandas de clientes, separadas por setor, com login seguro, senhas criptografadas e auditoria. Feito em C# (.NET Framework 4.7.2, Windows Forms), Guna UI2 e MySQL.

## Como executar

### Requisitos

- Windows 10 ou 11.
- Visual Studio 2022 ou mais recente, com a carga de trabalho **Desenvolvimento para desktop com .NET** e o pacote de destino do **.NET Framework 4.7.2**.
- MySQL Server 8.0.16 ou superior, com acesso a um usuário administrador (por exemplo, `root`). O MySQL 8 já vem com TLS ativado, que o aplicativo exige.
- Acesso a este repositório no GitHub.

### Passo a passo

1. **Baixe o código.** No PowerShell, na pasta onde quer guardar o projeto:

   ```
   git clone https://github.com/NossoSoftwarePI/SoftwarePI.git
   cd SoftwarePI
   ```

   Todos os comandos a seguir são executados nessa pasta, a raiz do repositório.

2. **Escolha a senha do usuário do aplicativo.** Abra `database/02_usuario_app.sql` e troque `troque_esta_senha` por uma senha forte. Não faça commit do arquivo com a senha real.

3. **Crie o banco.** Rode os três scripts, nesta ordem, com o usuário administrador do MySQL. Cada comando pede a senha do administrador:

   ```
   & "C:\Program Files\MySQL\MySQL Server 8.0\bin\mysql.exe" -u root -p -e "source database/01_criar_banco.sql"
   & "C:\Program Files\MySQL\MySQL Server 8.0\bin\mysql.exe" -u root -p -e "source database/02_usuario_app.sql"
   & "C:\Program Files\MySQL\MySQL Server 8.0\bin\mysql.exe" -u root -p -e "source database/03_triggers.sql"
   ```

   - `01_criar_banco.sql` cria o banco `expedite`, as tabelas, os setores e os usuários de teste. Se o banco já existir, o script para sem apagar nada.
   - `02_usuario_app.sql` cria o usuário `expedite_app`, com permissões mínimas e conexão obrigatória em TLS.
   - `03_triggers.sql` cria as triggers de auditoria, de setor e de status.

   Também dá para rodar pelo MySQL Workbench, abrindo cada arquivo e executando tudo (ícone do raio). Se o `03_triggers.sql` der erro de `delimiter` em outro programa, use a linha de comando acima.

4. **Guarde a senha do banco.** Grave a senha escolhida no passo 2 numa variável de ambiente do Windows:

   ```
   setx EXPEDITE_DB_SENHA "a-senha-do-passo-2"
   ```

   O `setx` só vale para programas abertos depois dele. Feche o PowerShell e o Visual Studio, se estiverem abertos, e abra de novo.

5. **Compile.** Abra `WindowsFormsApp1/WindowsFormsApp1.slnx` no Visual Studio e use **Compilar > Compilar Solução** (Ctrl+Shift+B). Os pacotes NuGet (Guna UI2, MySql.Data e BouncyCastle) são baixados sozinhos, e os dois projetos, `WindowsFormsApp1` e `ExpediteCripto`, são compilados.

6. **Gere a chave de criptografia.** Na raiz do repositório:

   ```
   .\ExpediteCripto\bin\Debug\net472\ExpediteCripto.exe gerar-chave
   ```

   Copie o `.env.example` para um arquivo `.env`, também na raiz, e substitua a linha `EXPEDITE_CHAVE_CRIPTO=` pela linha completa que o comando mostrou. O `.env` está no `.gitignore` e nunca deve ir para o Git. Guarde esse arquivo: sem a mesma chave, as senhas cifradas já gravadas não podem ser decifradas. Sem chave nenhuma, o login funciona, mas o cadastro de funcionários mostra "A chave de criptografia não está configurada".

7. **Confira a conexão.** O `WindowsFormsApp1/App.config` vem configurado para `localhost`, porta `3306`, banco `expedite` e usuário `expedite_app`. Se o seu MySQL usa outro servidor ou outra porta, ajuste ali.

8. **Execute.** No Visual Studio, clique com o botão direito em `WindowsFormsApp1`, escolha **Definir como Projeto de Inicialização** e aperte F5. Entre com `mateus.orsoni@expedite.local` e a senha `Teste1234`.

### Problemas comuns

| Mensagem | Causa e solução |
|---|---|
| "Defina a variável de ambiente EXPEDITE_DB_SENHA..." | O passo 4 não foi feito, ou o Visual Studio foi aberto antes do `setx`. Feche e abra de novo. |
| "Não foi possível acessar o banco de dados" | Confira se o serviço do MySQL está rodando, se o servidor e a porta do `App.config` estão certos e se a senha do `setx` é a mesma do `02_usuario_app.sql`. |
| "A chave de criptografia não está configurada" | Falta o `.env` na raiz do repositório (passo 6). |
| "Can't create database 'expedite'; database exists" | O banco já foi criado antes. Para recriar do zero, descomente a linha `drop database` no início do `01_criar_banco.sql`. Isso apaga todos os dados. |

## Como usar

**Entrar.** Informe e-mail e senha de um dos usuários de teste abaixo. Depois de 5 senhas erradas seguidas, a conta fica bloqueada por 1 minuto.

**Tela principal.** Mostra as demandas do seu setor. Um administrador vê as demandas de todos os setores, com a coluna Setor.
- **Nova Demanda:** abre o formulário com assunto, descrição, dados do cliente (nome, e-mail, telefone com DDD), orçamento e prazo. Toda demanda nova entra como **Na Fila**, e o prazo não pode estar no passado.
- **Editar Demanda:** selecione uma linha da tabela e clique no botão. Na edição dá para mudar os dados, o status ou excluir a demanda.
- **Atualizar:** recarrega a tabela com o que está no banco.
- **Novo Funcionário:** só aparece para administradores. Cadastra nome, e-mail, cargo, setor, perfil e senha.
- **Sair:** encerra a sessão e volta para o login.

**Status das demandas.** O caminho é Na Fila → Em Progresso → Concluída. Não dá para pular de Na Fila direto para Concluída nem voltar de Concluída para Na Fila sem passar por Em Progresso. Cada mudança fica gravada no histórico de status.

**Regras de acesso.**
- Funcionários só criam, editam e excluem demandas do próprio setor; só administradores mudam uma demanda de setor.
- Demandas excluídas somem da tabela, mas continuam no banco, marcadas como excluídas.
- Depois de 15 minutos sem uso, o programa fecha as janelas abertas e volta para o login. Para demonstrar, mude `SessaoMinutosInatividade` para `1` no `App.config`.

## Usuários de teste

Senha padrão de todos: `Teste1234`.

| E-mail | Setor | Perfil |
|---|---|---|
| `mateus.orsoni@expedite.local` | TI | Administrador |
| `rafael.fazzi@expedite.local` | Comercial | Administrador |
| `andrews.matsubara@expedite.local` | TI | Funcionário |
| `joao.santos@expedite.local` | Comercial | Funcionário |

## Estrutura

| Pasta | Conteúdo |
|---|---|
| `database/` | Criação do banco, usuário de privilégios mínimos, triggers e roteiro da demonstração |
| `WindowsFormsApp1/Forms/` | Telas de login, principal, demanda e cadastro de funcionário |
| `WindowsFormsApp1/Models/` | `Funcionario`, `Setor`, `Demanda` e `LogAuditoria` |
| `WindowsFormsApp1/Database/` | Conexão com TLS e gravação de logs |
| `WindowsFormsApp1/Security/` | Criptografia, hash de senha, validações, sessão e bloqueio de login |
| `ExpediteCripto/` | Ferramenta que gera a chave e decifra a senha na demonstração |

## Criptografia de senhas

Ao cadastrar um funcionário, o aplicativo transforma a senha **antes** de enviá-la ao banco. Ela nunca é gravada em texto puro:

| Coluna | Algoritmo | Reversível? | Uso |
|---|---|---|---|
| `senha_hash` | PBKDF2-HMAC-SHA512, 210.000 iterações, salt aleatório | Não | Login |
| `senha_cifrada` | AES-256-GCM (BouncyCastle), nonce aleatório | Sim, com a chave | Demonstração |

- A mesma senha gera um valor cifrado diferente a cada cadastro.
- O GCM recusa qualquer valor alterado, e o e-mail do funcionário entra como dado associado: a cifra copiada para outro funcionário não decifra.
- A chave fica fora do código, em variável de ambiente ou `.env`.

**Demonstração:**
1. Entre como `mateus.orsoni@expedite.local` e cadastre um funcionário em **Novo Funcionário**.
2. No MySQL, rode `select * from expedite.funcionarios;` e mostre que `senha_hash` e `senha_cifrada` estão ilegíveis.
3. Copie o valor de `senha_cifrada` e decifre, na raiz do repositório:

   ```
   .\ExpediteCripto\bin\Debug\net472\ExpediteCripto.exe decifrar "v1.valor-da-senha_cifrada" email@do.funcionario
   ```

   A senha original aparece. Trocando um caractere do valor ou usando outro e-mail, a decifragem é recusada.

Em um sistema real, só o hash seria guardado: a cifra reversível existe aqui apenas para demonstrar o AES.

## Segurança

| Ameaça | Proteção |
|---|---|
| SQL Injection | Todas as queries usam parâmetros |
| Senhas vazadas | Hash PBKDF2 com salt e comparação em tempo constante |
| Força bruta no login | Bloqueio de 1 minuto após 5 falhas, na tela e no banco |
| Computador esquecido aberto | Sessão encerrada após 15 minutos sem uso |
| Acesso a outro setor | Funcionário só vê o próprio setor; regra conferida em C#, no SQL e por trigger |
| Cadastro indevido | Só administradores cadastram funcionários |
| Entradas inválidas | Validação de e-mail, senha (8 a 64 caracteres, com letras e números) e tamanhos |
| Interceptação na rede | Conexão com o banco obrigatoriamente em TLS |
| Segredos no código | Senha do banco e chave fora do Git |
| Alteração de histórico | Log de auditoria e histórico de status não podem ser alterados nem apagados (triggers) |
| Perda de dados | Demandas excluídas só são marcadas, nunca apagadas |
