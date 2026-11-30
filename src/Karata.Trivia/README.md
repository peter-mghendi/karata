# Karata.Trivia

`Karata.Trivia` is the supported trivia game server runtime, adapted from QuizWars with support for Karata auth.
It is built on the `Karata.Runtime` "framework".

## Running it

### Docker (recommended)

The latest server image is published to GitHub Container Registry.

Pull:

```shell
docker pull ghcr.io/peter-mghendi/karata-trivia:latest
```

Run:

```shell
docker run -d \
  --name karata-trivia \
  --env-file path/to/your/.env \
  -p 5000:5000 \
  ghcr.io/peter-mghendi/karata-trivia:latest
```

A PostgreSQL-compatible database is required.

### Pre-built binary

Pre-built server binaries are attached to GitHub Releases as `karata-trivia-linux-<arch>.tar.gz`.

Builds are currently available for:

- `linux-arm64`
- `linux-x64`

```shell
tar -xzf karata-trivia-linux-x64.tar.gz
chmod +x publish/x64/karata-trivia

set -a && source path/to/your/.env && set +a
./publish/x64/karata-trivia
```

The server expects its configuration to be supplied via environment variables.

### Building from source

```shell
git clone https://github.com/peter-mghendi/karata.git
cd karata

dotnet publish src/Karata.Trivia -c Release
```
