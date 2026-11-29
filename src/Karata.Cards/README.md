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
- [x] Desktop app (Experimental)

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

The server expects its configuration to be supplied via environment variables.

### Building from source

```shell
git clone https://github.com/peter-mghendi/karata.git
cd karata

dotnet publish src/Karata.Cards -c Release
```
