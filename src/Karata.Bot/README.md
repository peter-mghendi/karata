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

The bot expects its configuration to be supplied via environment variables.

### Building from source

```shell
git clone https://github.com/peter-mghendi/karata.git
cd karata

dotnet publish src/Karata.Bot -c Release
```
