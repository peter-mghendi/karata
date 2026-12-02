# Karata.Cards

Real-time Kenyan street poker over ASP.NET Core SignalR/websockets.

`Karata.Cards` is the supported card game server runtime.
It is built on the `Karata.Runtime` "framework". The rules engine itself lives in `Karata.Kit`,
and the cards, decks and piles come from a custom [cards library](../Karata.Pips) with a complete [test suite](../../test/Karata.Pips.Tests).

The game is currently playable and implements all game logic.

## Features
- [x] Game rules
- [x] Real-time gameplay
- [x] Real-time in-game chat
- [x] Activity feed
- [x] Password-protected rooms
- [x] Player disconnection/reconnection handling
- [x] Resumable games
- [ ] Configurable rules
- [x] Game replays
- [ ] Friend system
- [ ] Tournaments/Knockouts
- [ ] Fines for illegal moves
- [x] Bots
- [x] Learner mode
- [x] Desktop app

## Rules

None of the sources I consulted could agree on a canonical set of rules (nor should they!) so I implemented some sensible defaults.
They're in [RULES.md](RULES.md), and on the in-game rules page.

## Running it

### Docker (recommended)

The latest server image is published to GitHub Container Registry.

Pull:

```shell
docker pull ghcr.io/peter-mghendi/karata-cards:latest
```

Run:

```shell
docker run -d \
  --name karata-cards \
  --env-file path/to/your/.env \
  -p 5000:5000 \
  ghcr.io/peter-mghendi/karata-cards:latest
```

A PostgreSQL-compatible database is required.

### Pre-built binary

Pre-built server binaries are attached to GitHub Releases as `karata-cards-linux-<arch>.tar.gz`.

Builds are currently available for:

- `linux-arm64`
- `linux-x64`

```shell
tar -xzf karata-cards-linux-x64.tar.gz
chmod +x publish/x64/karata-cards

set -a && source path/to/your/.env && set +a
./publish/x64/karata-cards
```

The server reads its configuration from environment variables. See [Configuration](#configuration).

### Building from source

```shell
git clone https://github.com/peter-mghendi/karata.git
cd karata

dotnet publish src/Karata.Cards -c Release
```

## Configuration

The server reads its configuration from environment variables. For example, a `.env` file for the commands above:

```shell
DATABASE_URL=postgres://karata:change-me@db.example.com:5432/cards_db
PLATFORM_URL=https://platform.example.com
PORT=5000

Keycloak__realm=karata
Keycloak__auth-server-url=https://id.example.com
Keycloak__resource=karata-cards
Keycloak__credentials__secret=<the karata-cards client's secret>
Keycloak__verify-token-audience=true
Keycloak__ssl-required=external
Keycloak__confidential-port=0

KARATA_ID_AUTHORITY=https://id.example.com/realms/karata
KARATA_ID_AUDIENCE=karata-platform
KARATA_ID_CLIENT_ID=karata-cards
KARATA_ID_CLIENT_SECRET=<the karata-cards client's secret>
```

| Variable                 | Description                                                                                                                                                                                                                                           |
|--------------------------|-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `DATABASE_URL`           | Required. The database, as `postgres://user:password@host:port/database`. It's created and migrated on startup. The password isn't URL-decoded, so keep it to letters, digits, `-` and `_`.                                                           |
| `PLATFORM_URL`           | Required. Where `Karata.Platform` lives. Cards posts activity there and looks up players' profiles.                                                                                                                                                   |
| `Keycloak__*`            | Required. The `karata-cards` client's Keycloak adapter settings: the keys of its `keycloak.json`, with `__` for nesting. `Keycloak__auth-server-url` must be the address players sign in through, because tokens are checked against it.             |
| `KARATA_ID_*`            | Required to call Platform, which Cards does on the player's behalf. It exchanges the player's token at the realm in `KARATA_ID_AUTHORITY`, as client `KARATA_ID_CLIENT_ID` with `KARATA_ID_CLIENT_SECRET`, for one meant for `KARATA_ID_AUDIENCE`.    |
| `PORT`                   | The port to listen on, on all interfaces. Without it, the container image listens on 8080 and the binary on `http://localhost:5000`.                                                                                                                 |
| `ASPNETCORE_ENVIRONMENT` | `Production` (the default) or `Development`. `Development` adds the OpenAPI document and detailed errors, and points activity links at a local `Karata.Web` (`https://localhost:7241`) instead of `https://web.karata.app`. Any other value stops the server at startup. |
