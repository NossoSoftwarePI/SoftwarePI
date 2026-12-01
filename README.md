# SoftwarePI

Repositório do grupo de Andrey, Luca, Adrian e Lucas para o Projeto do Projeto Integrador 4.

Central de demandas da Expedite: funcionários registram e acompanham demandas de clientes, separadas por setor, com login seguro, senhas criptografadas e auditoria. Feito em C# (.NET Framework 4.7.2, Windows Forms), Guna UI2 e MySQL.

## Como executar

Este guia leva do zero até o programa aberto, mesmo para quem nunca usou o projeto. Leva cerca de 30 minutos, quase tudo em instalações.

### 1. Instale o que é necessário

Você precisa de um computador com **Windows 10 ou 11** e de três programas gratuitos:

| Programa | Onde baixar | O que escolher na instalação |
|---|---|---|
| **Visual Studio Community** (2022 ou mais recente) | https://visualstudio.microsoft.com/pt-br/ | Marque a carga de trabalho **Desenvolvimento para desktop com .NET**. Em **Componentes individuais**, confira se o **Pacote de destino do .NET Framework 4.7.2** está marcado. |
| **MySQL Server 8** (8.0.16 ou superior) | https://dev.mysql.com/downloads/installer/ | Instale o **MySQL Server** e, se quiser uma tela gráfica, o **MySQL Workbench**. Mantenha a porta **3306**, defina uma senha para o usuário **root** e anote-a. Deixe o MySQL rodando como serviço do Windows. |
| **Git** (opcional) | https://git-scm.com/download/win | Pode manter as opções padrão. Sem o Git, baixe o código em ZIP (passo 2). |

O MySQL 8 já vem com conexão criptografada (TLS) ativada, que o aplicativo exige. Não é preciso configurar nada a mais.

### 2. Baixe o código

Escolha uma das formas:
- **Com Git:** no PowerShell, na pasta onde quer guardar o projeto:

  ```
  git clone https://github.com/NossoSoftwarePI/SoftwarePI.git
  ```

- **Sem Git:** na página do repositório no GitHub, clique em **Code > Download ZIP** e extraia o arquivo.

A pasta `SoftwarePI` criada é a **raiz do projeto**. Para abrir o PowerShell já nela, entre na pasta pelo Explorador de Arquivos, clique com o botão direito num espaço vazio e escolha **Abrir no Terminal**. Todos os comandos a seguir são executados nessa pasta.

### 3. Escolha a senha do aplicativo no banco

O programa não usa o `root`: ele entra no MySQL com um usuário próprio, `expedite_app`, que só tem as permissões necessárias.

Abra `database/02_usuario_app.sql` no Bloco de Notas e troque `troque_esta_senha` por uma senha forte, criada por você. Salve o arquivo e anote a senha. Ela será usada no passo 5. Não envie essa senha para o GitHub.

### 4. Crie o banco de dados

Rode os três scripts da pasta `database`, **nesta ordem**. Cada comando pede a senha do `root`, definida na instalação do MySQL:

```
& "C:\Program Files\MySQL\MySQL Server 8.0\bin\mysql.exe" -u root -p -e "source database/01_criar_banco.sql"
& "C:\Program Files\MySQL\MySQL Server 8.0\bin\mysql.exe" -u root -p -e "source database/02_usuario_app.sql"
& "C:\Program Files\MySQL\MySQL Server 8.0\bin\mysql.exe" -u root -p -e "source database/03_triggers.sql"
```

Se a sua versão do MySQL for outra, troque `MySQL Server 8.0` no caminho pela pasta que existe em `C:\Program Files\MySQL`.

| Script | O que faz |
|---|---|
| `01_criar_banco.sql` | Cria o banco `expedite`, as tabelas, os setores e os usuários de teste. Se o banco já existir, para sem apagar nada. |
| `02_usuario_app.sql` | Cria o usuário `expedite_app`, com permissões mínimas e conexão obrigatória em TLS. |
| `03_triggers.sql` | Cria as regras do banco: auditoria, isolamento de setores e ordem dos status. |

**Pelo MySQL Workbench:** conecte com o `root`, abra cada arquivo em **File > Open SQL Script** e execute tudo com o ícone do raio, na mesma ordem.

### 5. Guarde a senha do aplicativo no Windows

O programa lê a senha do banco de uma variável de ambiente, para que ela nunca fique no código. No PowerShell, use a senha do passo 3:

```
setx EXPEDITE_DB_SENHA "a-senha-do-passo-3"
```

Outra forma: pesquise **"variáveis de ambiente"** no menu Iniciar, abra **Editar as variáveis de ambiente para sua conta** e crie a variável `EXPEDITE_DB_SENHA` com a senha.

A variável só vale para programas abertos depois dela. Feche o PowerShell e o Visual Studio, se estiverem abertos, e abra de novo.

### 6. Compile o projeto

1. Abra o Visual Studio e escolha **Abrir um projeto ou uma solução**.
2. Selecione `WindowsFormsApp1/WindowsFormsApp1.slnx`.
3. Use **Compilar > Compilar Solução** (Ctrl+Shift+B).

Na primeira vez, o Visual Studio baixa sozinho as bibliotecas do projeto (Guna UI2, MySql.Data e BouncyCastle), então é preciso estar conectado à internet. A compilação gera dois programas: o aplicativo `WindowsFormsApp1` e a ferramenta `ExpediteCripto`.

### 7. Gere a chave de criptografia

As senhas dos funcionários cadastrados pelo programa são cifradas com uma chave que fica só no seu computador. Na raiz do projeto, gere uma chave nova:

```
.\ExpediteCripto\bin\Debug\net472\ExpediteCripto.exe gerar-chave
```

O comando mostra uma linha começando com `EXPEDITE_CHAVE_CRIPTO=`. Depois:
1. Faça uma cópia do arquivo `.env.example` e renomeie a cópia para `.env`, na mesma pasta.
2. Abra o `.env` no Bloco de Notas e troque a linha `EXPEDITE_CHAVE_CRIPTO=` pela linha completa que o comando mostrou.
3. Salve.

Guarde o `.env`: sem a mesma chave, as senhas cifradas já gravadas não podem ser decifradas. Ele nunca deve ir para o GitHub (já está no `.gitignore`).

### 8. Confira a conexão

O arquivo `WindowsFormsApp1/App.config` vem pronto para um MySQL no mesmo computador: servidor `localhost`, porta `3306`, banco `expedite` e usuário `expedite_app`. Só altere se o seu MySQL estiver em outro computador ou em outra porta.

### 9. Execute

1. No Visual Studio, no **Gerenciador de Soluções**, clique com o botão direito em `WindowsFormsApp1` e escolha **Definir como Projeto de Inicialização**.
2. Aperte **F5**.
3. Na tela de login, entre com `mateus.orsoni@expedite.local` e a senha `Teste1234`. Esse usuário é administrador e vê todas as telas.

Pronto: a tela principal mostra as demandas de exemplo. A seção [Como usar](#como-usar) explica cada botão.

### Problemas comuns

| O que aparece | O que fazer |
|---|---|
| "Defina a variável de ambiente EXPEDITE_DB_SENHA..." | Faça o passo 5. Se já fez, feche e abra o Visual Studio de novo. |
| "Não foi possível acessar o banco de dados" | Confira se o serviço do MySQL está rodando (pesquise **Serviços** no menu Iniciar e procure **MySQL80**), se o `App.config` está certo e se a senha do passo 5 é a mesma do passo 3. |
| "A chave de criptografia não está configurada" | Falta o arquivo `.env` na raiz do projeto (passo 7). O login funciona sem ele, mas o cadastro de funcionários não. |
| "E-mail ou senha inválidos, ou conta bloqueada" | Confira o e-mail e a senha `Teste1234`. Depois de 5 erros seguidos, espere 1 minuto. |
| O PowerShell diz que não encontrou o `mysql.exe` | O caminho do passo 4 é diferente no seu computador. Procure a pasta `bin` dentro de `C:\Program Files\MySQL`. |
| "Can't create database 'expedite'; database exists" | O banco já foi criado antes. Para recriar do zero, apague o `--` da linha `drop database` no início do `01_criar_banco.sql` e rode os três scripts de novo. Isso apaga todos os dados. |
| O Visual Studio não encontra o .NET Framework 4.7.2 | Abra o **Visual Studio Installer**, clique em **Modificar** e marque o **Pacote de destino do .NET Framework 4.7.2**. |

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
