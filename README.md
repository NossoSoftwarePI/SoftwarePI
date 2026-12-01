# SoftwarePI

Repositório do grupo de Andrey, Luca, Adrian e Lucas para o Projeto do Projeto Integrador 4.

Central de demandas da Expedite: funcionários registram e acompanham demandas de clientes, separadas por setor, com login seguro, senhas criptografadas e auditoria. Feito em C# (.NET Framework 4.7.2, Windows Forms), Guna UI2 e MySQL.

## Como executar

Requisitos: Windows, Visual Studio com .NET Framework 4.7.2 e MySQL 8.0.16 ou superior.

1. **Banco de dados.** Com um usuário administrador do MySQL, execute em ordem:
   - `database/01_criar_banco.sql`
   - `database/02_usuario_app.sql`, depois de trocar `troque_esta_senha` por uma senha forte (não faça commit dela)
   - `database/03_triggers.sql` (usa `delimiter`; se der erro, rode pelo cliente `mysql` em linha de comando)
2. **Senha do banco.** No PowerShell, grave a senha escolhida no passo 1 numa variável de ambiente:

   ```
   setx EXPEDITE_DB_SENHA "a-senha-do-passo-1"
   ```

   O `setx` só vale para programas abertos depois dele: feche e abra de novo o Visual Studio.
3. **Compilação.** Abra `WindowsFormsApp1/WindowsFormsApp1.slnx` e compile a solução (Ctrl+Shift+B). Os pacotes NuGet são restaurados sozinhos e os dois projetos, `WindowsFormsApp1` e `ExpediteCripto`, são compilados.
4. **Chave de criptografia.** Na pasta raiz do repositório, gere a chave:

   ```
   .\ExpediteCripto\bin\Debug\net472\ExpediteCripto.exe gerar-chave
   ```

   Crie um arquivo `.env` na raiz (use o `.env.example` como modelo) e cole nele a linha `EXPEDITE_CHAVE_CRIPTO=...` que o comando mostrou. Como alternativa, use `setx EXPEDITE_CHAVE_CRIPTO "..."`. O `.env` está no `.gitignore` e nunca deve ir para o Git. Sem a chave, o login funciona, mas o cadastro de funcionários mostra "A chave de criptografia não está configurada".
5. **Execução.** Defina `WindowsFormsApp1` como projeto de inicialização e aperte F5. Servidor, porta, banco, usuário e tempo de sessão ficam em `WindowsFormsApp1/App.config`.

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

## Riscos conhecidos


- **Acesso direto ao banco:** todos os computadores usam o mesmo usuário do MySQL, com a senha em variável de ambiente. Quem usar essa credencial fora do aplicativo consegue ignorar as regras de setor, de perfil e de auditoria. A correção exigiria um servidor de aplicação entre o aplicativo e o banco.
- **Senha reversível:** quem tiver a chave e o banco decifra as senhas cadastradas pelo aplicativo.
- **Chave e senha do banco sem proteção extra:** variável de ambiente e `.env` podem ser lidos por qualquer programa da mesma conta do Windows. Em produção, ficariam em um cofre de chaves.
- **Certificado do servidor:** a conexão é criptografada, mas o certificado não é validado.
- **Edição simultânea:** se duas pessoas editam a mesma demanda, vale a última gravação.
- **Funções ausentes:** não há troca de senha, edição nem desativação de funcionários pela tela.
