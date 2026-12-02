# SoftwarePI

Repositório do grupo de Andrey, Luca, Adrian e Lucas para o Projeto do Projeto Integrador 4.

Central de demandas da Expedite: funcionários registram e acompanham demandas de clientes, separadas por setor, com login seguro, senhas criptografadas e auditoria. Feito em C# (.NET Framework 4.7.2, Windows Forms), Guna UI2 e MySQL.

## Como executar

Este guia leva do zero até o programa funcionando. Não é preciso saber programar: basta seguir os passos **na ordem**, sem pular nenhum. Reserve cerca de 30 minutos, a maior parte em instalações.

**Visão geral:**
1. Instalar os programas necessários
2. Baixar o código
3. Abrir o PowerShell na pasta do projeto
4. Criar o banco de dados
5. Guardar a senha do banco no Windows
6. Compilar o projeto
7. Criar a chave de criptografia
8. Executar o programa

---

### Passo 1 – Instale os programas necessários

São três programas, todos gratuitos:

| Programa | Para que serve | O que fazer na instalação |
|---|---|---|
| **Visual Studio Community** (2026, ou 2022 atualizado) | Abrir, compilar e executar o projeto | Marque a carga de trabalho **Desenvolvimento para desktop com .NET**. Depois, na aba **Componentes individuais**, pesquise `4.7.2` e marque o componente do **.NET Framework 4.7.2**. |
| **MySQL Server** (Community, versão 8.0.16 ou mais recente) | Guardar os dados do sistema | Crie uma senha para o usuário **root** e **anote-a**. Mantenha a porta **3306**. Deixe o MySQL configurado para iniciar como **serviço do Windows**. |
| **MySQL Workbench** | Abrir o banco de dados numa tela, sem usar o terminal | Mantenha as opções padrão. |

O MySQL já vem com a conexão criptografada (TLS) ligada. O sistema exige essa proteção, e não é preciso configurar nada a mais.

---

### Passo 2 – Baixe o código

1. Na página deste repositório no GitHub, clique no botão verde **Code** e depois em **Download ZIP**.
2. No Explorador de Arquivos, clique com o botão direito no arquivo baixado e escolha **Extrair Tudo**.

O Windows pode criar uma pasta dentro de outra com o mesmo nome (`SoftwarePI-main`). A pasta certa, que este guia chama de **raiz do projeto**, é a que contém o arquivo `README.md` e as pastas `database`, `ExpediteCripto` e `WindowsFormsApp1`.

> Quem já usa Git pode clonar o repositório em vez de baixar o ZIP. Nesse caso, a raiz do projeto é a pasta `SoftwarePI`.

---

### Passo 3 – Abra o PowerShell na raiz do projeto

Os passos 5 e 7 usam comandos, digitados no PowerShell, o terminal do Windows. Para abri-lo já na pasta certa:

1. Abra a raiz do projeto no Explorador de Arquivos.
2. Clique na barra de endereço (onde aparece o caminho da pasta), apague o texto, digite `powershell` e aperte **Enter**.

Para conferir se está no lugar certo, digite `dir` e aperte **Enter**. A lista deve mostrar `README.md`, `database`, `ExpediteCripto` e `WindowsFormsApp1`.

> **Como usar os comandos deste guia:** copie o comando daqui, clique na janela do PowerShell, cole com **Ctrl+V** e aperte **Enter**. Rode um comando de cada vez.

---

### Passo 4 – Crie o banco de dados

Este passo é feito todo dentro do **MySQL Workbench**, sem usar o terminal.

**4.1. Entre no MySQL**

1. Abra o **MySQL Workbench** pelo menu Iniciar.
2. Na tela inicial, em **MySQL Connections**, clique duas vezes na conexão do seu computador (geralmente **Local instance MySQL80**).
3. Digite a senha do `root`, criada no passo 1, e clique em **OK**.

> **Não apareceu nenhuma conexão?** Clique no **+** ao lado de **MySQL Connections**. Preencha **Connection Name** com `Expedite`, **Hostname** com `127.0.0.1`, **Port** com `3306` e **Username** com `root`. Clique em **OK** e abra a conexão criada.

**4.2. Crie o banco e as tabelas**

1. No menu, clique em **File > Open SQL Script**.
2. Vá até a raiz do projeto, entre na pasta `database` e abra `01_criar_banco.sql`.
3. Clique no **primeiro ícone de raio**, acima do texto, sem deixar nada selecionado. Ele executa o arquivo inteiro.
4. Olhe o painel **Output**, embaixo. Ícones verdes significam que deu certo. Um ícone vermelho é erro: veja a seção [Problemas comuns](#problemas-comuns).

**4.3. Crie o usuário do sistema**

O sistema não entra no MySQL como `root`. Ele usa um usuário próprio, `expedite_app`, que só tem as permissões de que precisa.

1. Em **File > Open SQL Script**, abra `02_usuario_app.sql`.
2. Procure a linha:

   ```
       identified by 'troque_esta_senha'
   ```

3. Troque só o texto entre as aspas simples por uma senha criada por você. Use apenas letras e números, sem espaços e sem aspas. Por exemplo:

   ```
       identified by 'MinhaSenhaForte2026'
   ```

4. **Anote a senha**: ela será usada de novo no passo 5.
5. Clique no primeiro ícone de raio e confira o painel **Output**.

Não envie o arquivo com a sua senha para o GitHub.

**4.4. Crie as regras automáticas (triggers)**

1. Em **File > Open SQL Script**, abra `03_triggers.sql`.
2. Clique no primeiro ícone de raio e confira o painel **Output**. Na primeira vez, avisos amarelos nas linhas `drop trigger` são normais.

**4.5. Veja o banco pronto**

1. No painel da esquerda, clique na aba **Schemas** e depois no ícone de **atualizar** (duas setas).
2. Abra **expedite > Tables**. Devem aparecer 5 tabelas: `demandas`, `funcionarios`, `historico_status`, `logs_auditoria` e `setores`.
3. Para ver os dados de uma tabela, clique nela com o botão direito e escolha **Select Rows**.
4. Para fazer uma consulta, clique em **File > New Query Tab**, digite o comando abaixo e clique no raio:

   ```
   select * from expedite.funcionarios;
   ```

| Script | O que faz |
|---|---|
| `01_criar_banco.sql` | Cria o banco `expedite`, as tabelas, os setores, os usuários de teste e algumas demandas de exemplo. |
| `02_usuario_app.sql` | Cria o usuário `expedite_app`, com permissões mínimas e conexão criptografada obrigatória. |
| `03_triggers.sql` | Cria as regras automáticas do banco: auditoria, separação por setor e ordem dos status. |

---

### Passo 5 – Guarde a senha do banco no Windows

O sistema lê a senha do banco de uma **variável de ambiente** do Windows. Assim, a senha nunca fica gravada no código.

No PowerShell, rode o comando abaixo, trocando `MinhaSenhaForte2026` pela senha que você escolheu no passo 4.3:

```
setx EXPEDITE_DB_SENHA "MinhaSenhaForte2026"
```

Deve aparecer uma mensagem de êxito.

**Importante:** a variável só vale para programas abertos **depois** desse comando. Feche o PowerShell (e o Visual Studio, se estiver aberto) e abra o PowerShell de novo, como no passo 3.

---

### Passo 6 – Compile o projeto

1. Abra o Visual Studio e escolha **Abrir um projeto ou uma solução**.
2. Vá até a raiz do projeto, entre na pasta `WindowsFormsApp1` e abra o arquivo `WindowsFormsApp1.slnx`.
3. No menu, clique em **Compilar > Compilar Solução** (atalho **Ctrl+Shift+B**).
4. Espere terminar. Na janela **Saída**, a última linha deve indicar **2** projetos com êxito e **0** com falha.

Na primeira vez, o Visual Studio baixa sozinho as bibliotecas do projeto (Guna UI2, MySql.Data e BouncyCastle). Por isso, é preciso estar conectado à internet.

A compilação gera dois programas: o sistema (`WindowsFormsApp1`) e a ferramenta de criptografia (`ExpediteCripto`), usada no próximo passo.

---

### Passo 7 – Crie a chave de criptografia

Quando um administrador cadastra um funcionário, a senha dele é cifrada com uma chave que fica **só no seu computador**, num arquivo chamado `.env`, na raiz do projeto.

No PowerShell aberto na raiz, rode os dois comandos abaixo, um de cada vez:

```
$linha = .\ExpediteCripto\bin\Debug\net472\ExpediteCripto.exe gerar-chave | Select-String '^EXPEDITE_CHAVE_CRIPTO='
```

```
Set-Content .env $linha.Line
```

O primeiro gera uma chave aleatória, e o segundo grava essa chave no arquivo `.env`. Para conferir, rode `Get-Content .env`: deve aparecer uma linha começando com `EXPEDITE_CHAVE_CRIPTO=`, seguida de letras e números.

**Cuidados com a chave:**
- **Rode este passo uma vez só.** Uma chave nova não abre as senhas cifradas com a chave anterior.
- **Guarde o arquivo `.env`.** Para usar o sistema em outro computador com o mesmo banco, copie o mesmo `.env` para lá.
- **Nunca envie o `.env` para o GitHub.** O projeto já está configurado para ignorá-lo.

---

### Passo 8 – Execute o programa

O sistema procura o MySQL no próprio computador, na porta `3306`. Se o seu MySQL estiver em outro computador ou em outra porta, ajuste o arquivo `WindowsFormsApp1/App.config` antes de executar.

1. No Visual Studio, no painel **Gerenciador de Soluções**, clique com o botão direito em `WindowsFormsApp1` e escolha **Definir como Projeto de Inicialização**.
2. Aperte **F5** (ou clique no botão verde **Iniciar**).
3. Na tela de login, entre com o e-mail `mateus.orsoni@expedite.local` e a senha `Teste1234`.

**Pronto!** A tela principal mostra as demandas de exemplo. Os outros usuários de teste estão na seção **Usuários de teste**, logo abaixo, e a seção **Como usar** explica cada botão.

---

### Problemas comuns

**No MySQL Workbench:**

| O que aparece | O que fazer |
|---|---|
| `Access denied for user 'root'` | A senha do `root` está errada. Use a senha criada na instalação do MySQL. |
| `Unable to connect` ou `Can't connect to MySQL server` | O MySQL está parado. Pesquise **Serviços** no menu Iniciar, procure o serviço que começa com **MySQL**, clique com o botão direito e escolha **Iniciar**. |
| `Can't create database 'expedite'; database exists` | O banco já foi criado antes. Para recriar do zero, abra o `01_criar_banco.sql`, apague o `--` do começo da linha `drop database if exists expedite;` e rode os três scripts de novo. **Isso apaga todos os dados do sistema.** |
| A senha nova do `expedite_app` não funciona | Se o usuário já existia, o script não muda a senha dele. Numa nova consulta, rode `alter user 'expedite_app'@'localhost' identified by 'SuaSenha';`, com a mesma senha do passo 5. |

**Ao rodar os comandos no PowerShell:**

| O que aparece | O que fazer |
|---|---|
| `O termo '.\ExpediteCripto\...' não é reconhecido` | A compilação (passo 6) ainda não foi feita, ou o PowerShell não está na raiz do projeto. |

**No Visual Studio:**

| O que aparece | O que fazer |
|---|---|
| O arquivo `.slnx` não abre | O Visual Studio está desatualizado. Abra o **Visual Studio Installer** e clique em **Atualizar**. Se não for possível atualizar, abra o arquivo `WindowsFormsApp1/WindowsFormsApp1.csproj` no lugar do `.slnx` e, no PowerShell, compile a ferramenta com `dotnet build ExpediteCripto\ExpediteCripto.csproj`. |
| Aviso de que o .NET Framework 4.7.2 não foi encontrado | Abra o **Visual Studio Installer**, clique em **Modificar**, vá em **Componentes individuais**, pesquise `4.7.2`, marque o componente do .NET Framework 4.7.2 e instale. |

**Ao usar o programa:**

| O que aparece | O que fazer |
|---|---|
| "Defina a variável de ambiente EXPEDITE_DB_SENHA..." | Faça o passo 5. Se já fez, feche o Visual Studio e abra de novo. |
| "Não foi possível acessar o banco de dados" | Confira se o MySQL está rodando (veja o item do MySQL parado, acima) e se a senha do passo 5 é igual à do passo 4.3. Se o MySQL estiver em outro computador ou porta, confira o `App.config`. |
| "A chave de criptografia não está configurada" | Falta o arquivo `.env` na raiz do projeto (passo 7). O login funciona sem ele, mas o cadastro de funcionários não. |
| "E-mail ou senha inválidos, ou conta bloqueada" | Confira o e-mail e a senha `Teste1234`. Depois de 5 erros seguidos, a conta fica bloqueada por 1 minuto. |

## Usuários de teste

Senha padrão de todos: `Teste1234`.

| E-mail | Setor | Perfil |
|---|---|---|
| `mateus.orsoni@expedite.local` | TI | Administrador |
| `rafael.fazzi@expedite.local` | Comercial | Administrador |
| `andrews.matsubara@expedite.local` | TI | Funcionário |
| `joao.santos@expedite.local` | Comercial | Funcionário |

## Como usar

**Entrar.** Informe e-mail e senha de um dos usuários de teste acima. Depois de 5 senhas erradas seguidas, a conta fica bloqueada por 1 minuto.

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
2. No MySQL Workbench, abra uma nova consulta (**File > New Query Tab**), rode `select * from expedite.funcionarios;` e mostre que `senha_hash` e `senha_cifrada` estão ilegíveis.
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
