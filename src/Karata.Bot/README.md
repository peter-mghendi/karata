# Karata.Bot

`Karata.Bot` is a reference bot implementation built on the `Karata.Runtime` server "framework",
which in turn builds on primitives defined in `Karata.Kit`.

## Running it

### Docker (recommended)

The latest bot image is published to GitHub Container Registry.

Pull:

```shell
docker pull ghcr.io/peter-mghendi/karata-bot:latest
```

Run:

```shell
docker run -d \
  --name karata-bot \
  --env-file path/to/your/.env \
  -p 5000:5000 \
  ghcr.io/peter-mghendi/karata-bot:latest
```

### Pre-built binary

Pre-built bot binaries are attached to GitHub Releases as `karata-bot-linux-<arch>.tar.gz`.

Builds are currently available for:

- `linux-arm64`
- `linux-x64`

```shell
tar -xzf karata-bot-linux-x64.tar.gz
chmod +x publish/x64/karata-bot

set -a && source path/to/your/.env && set +a
./publish/x64/karata-bot
```

The bot reads its configuration from environment variables. See [Configuration](#configuration).

### Building from source

```shell
git clone https://github.com/peter-mghendi/karata.git
cd karata

dotnet publish src/Karata.Bot -c Release
```

## Configuration

The bot reads its configuration from environment variables. For example, a `.env` file for the commands above:

```shell
KARATA_CARDS_HOST=https://cards.example.com
KARATA_PLATFORM_HOST=https://platform.example.com
PORT=5000

KARATA_ID_AUTHORITY=https://id.example.com/realms/karata
KARATA_ID_CLIENT_ID=karata-bot
KARATA_ID_CLIENT_SECRET=<the karata-bot client's secret>
KARATA_ID_SCOPE=openid profile email karata-cards karata-platform
```

| Variable               | Description                                                                                                                                                                                         |
|------------------------|-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `KARATA_CARDS_HOST`    | Required. Where `Karata.Cards` lives. The bot connects to it as it starts and joins the games it's invited to.                                                                                      |
| `KARATA_PLATFORM_HOST` | Required. Where `Karata.Platform` lives. The bot looks up its own profile there as it starts.                                                                                                       |
| `KARATA_ID_*`          | Required. The bot signs in as itself, with the client credentials grant at the realm in `KARATA_ID_AUTHORITY`, as client `KARATA_ID_CLIENT_ID` with `KARATA_ID_CLIENT_SECRET`. `KARATA_ID_SCOPE` is optional, and asks for access to Cards and Platform. |
| `PORT`                 | The port to listen on, on all interfaces. Without it, the container image listens on 8080 and the binary on `http://localhost:5000`.                                                               |

Keycloak, Cards and Platform must be up when the bot starts. If any of them isn't, the bot exits, so run it with a restart policy.
