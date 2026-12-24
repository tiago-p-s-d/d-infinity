# D-Infinity

Plataforma web de RPG de mesa (VTT) para mestres (DM) e jogadores: criação de sistemas de regras,
campanhas, fichas dinâmicas e uma **sala de sessão em tempo real** com mapa, tokens, chat, fog of war e grid calibrável.

## Stack

| Camada | Tecnologia |
|---|---|
| Backend | .NET 10 (`net10.0`), ASP.NET Core Web API (controllers), EF Core 9 + Pomelo (MySQL 8) |
| Tempo real | SignalR (`/hubs/chat`) |
| Autenticação | JWT Bearer, BCrypt, verificação de e-mail por SMTP |
| Frontend | Angular 20 (standalone components, zoneless, signals), RxJS, `@microsoft/signalr` |
| Infra | Docker Compose (MySQL, API com `dotnet watch`, Angular com `ng serve`) |

## Executando (tudo via Docker)

Não é preciso instalar .NET, Node ou MySQL localmente.

### 1. Crie o arquivo `.env`

Na raiz do projeto (onde está o `docker-compose.yml`). O arquivo é ignorado pelo Git — **nunca o versione**.

```bash
# --- Banco ---
DB_ROOT_PASSWORD=db_infinity
DB_NAME=d_infinity_db

# --- JWT ---
JWT_KEY=uma-chave-segura-com-32-ou-mais-caracteres
JWT_ISSUER=d-infinity-api
JWT_AUDIENCE=d-infinity-angular

# --- E-mail (Gmail SMTP) ---
# Use uma Senha de App do Google (16 dígitos), NÃO a senha da conta.
EMAIL_USER=seu-email@gmail.com
EMAIL_PASS=sua-senha-de-app
EMAIL_HOST=smtp.gmail.com
EMAIL_PORT=587
```

### 2. Suba os serviços

```bash
docker-compose up --build
```

| Serviço | URL |
|---|---|
| Frontend | http://localhost:4200 |
| API | http://localhost:5000 (OpenAPI em `/openapi/v1.json` em Development) |
| MySQL | `localhost:3306` |

As migrations do EF Core ficam em `backend/Api/Migrations`. Para criar uma nova:

```bash
cd backend/Api
dotnet ef migrations add NomeDaMigration
dotnet ef database update
```

## Funcionalidades

- **Conta:** cadastro, login, verificação de e-mail e recuperação de senha.
- **Conteúdo do mestre:** sistemas, classes, raças, habilidades, magias, itens, moedas e mapas (CRUD completo, com grupos).
- **Fichas dinâmicas:** o mestre monta o modelo de ficha (`field-builder`) e cada jogador preenche a sua.
- **Campanhas:** criação, convite por código e lista de campanhas em que o usuário entrou.
- **Sala de sessão:** chat com rolagem de dados (`/r 2d20+5`), mapa, tokens movíveis e sincronização em tempo real.

### Tabuleiro

- **Zoom e movimento:** roda do mouse dá zoom no ponto sob o cursor; arrastar o fundo (ou botão do meio) move a câmera. É local a cada usuário.
- **Coordenadas:** tokens, objetos e grid usam **pixels da imagem do mapa**, independentes do tamanho da janela.
- **Grid calibrável (DM → Tools → Grid):** tamanho da célula e deslocamento X/Y, salvos no mapa e enviados a todos. Tokens encaixam no grid calibrado.
- **Fog of war (DM → Tools → Fog of War):**
  - Jogadores só veem o mapa e os tokens dentro do raio de visão dos tokens de jogadores.
  - O DM desenha **muros, portas e janelas** que bloqueiam (ou não) a visão; cada objeto tem a opção *Blocks vision*
    (uma porta aberta pode simplesmente deixar de bloquear).
  - O DM vê tudo com a névoa translúcida e pode ativar *Preview as a player*.
  - Tudo é gerenciado só pelo DM; o servidor rejeita escrita de qualquer outro usuário.
  - Atalhos: `Esc` sai da ferramenta, `Del` apaga o objeto selecionado, `Alt` desliga o encaixe no grid ao desenhar.

> **Limite conhecido do fog of war:** a névoa é calculada e desenhada no navegador. O servidor controla quem pode
> alterá-la, mas a imagem do mapa e as posições dos tokens ainda são enviadas a todos os membros; um jogador
> que inspecione o tráfego de rede conseguiria ver o que está oculto. Para uma proteção total, o cálculo de visibilidade
> precisaria ir para o servidor.

## Arquitetura

### Backend (`backend/Api`)

- `Controllers/` — REST. Todos herdam de `BaseGameplayController` (`[ApiController]`, `[Authorize]`, `GetUserId()`).
- `Services/CampaignAccessService` — única fonte das regras "é membro?" / "é DM?", usada por controllers **e** pelo hub.
- `Hubs/ChatHub` — revalida membro/DM em **toda** chamada: só o DM altera o mapa, move qualquer token ou encerra a sessão;
  jogadores só movem o próprio token.
- `Controllers/Gameplay/BoardController` — grid, fog e objetos de visão (somente DM); persiste e depois difunde via SignalR.
- `Models/`, `Data/`, `Migrations/` — EF Core. Dados definidos pelo usuário (schemas de ficha/itens) ficam em colunas `json`.

### Frontend (`frontend/src/app`)

- `components/` por feature (`auth`, `gameplay`, `layout`, `global`), `services/` espelhando os domínios.
- Autenticação por `authInterceptor` (os serviços **não** montam headers) e `authGuard` nas rotas.
- URLs em `src/environments` (`apiUrl`, `hubUrl`).
- Estado reativo com signals; `BoardService` guarda o estado do tabuleiro, e `utils/visibility.ts` calcula os polígonos de visão.

## Tokens e armazenamento de imagens

A imagem de cada token é salva no MySQL como `blob` (`map_tokens.token_image`) e devolvida à API convertida
em Base64 (*data URL*, ~33% maior que o binário). Isso é simples e funciona bem para poucos tokens, mas **toda consulta
reenvia todas as imagens**. O servidor limita cada imagem a 2 MB. Se a mesa crescer, o caminho natural é gravar os arquivos em disco/objeto
(S3 etc.) e guardar só a URL no banco, deixando o navegador fazer cache.

## Testes

```bash
cd frontend
npm test
```

Os arquivos `*.spec.ts` foram gerados pelo Angular CLI; a maioria é apenas o esqueleto "should create".
`utils/visibility.spec.ts` cobre o algoritmo de visão do fog. O backend ainda não tem projeto de testes.
