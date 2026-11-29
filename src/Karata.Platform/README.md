# Karata.Platform

`Karata.Platform` is mostly infrastructure, a centralized user service that currently stores user data and activity as reported by other services.
It is built on the `Karata.Runtime` "framework".

## Running it

### Docker (recommended)

The latest server image is published to GitHub Container Registry.

Pull:

```shell
docker pull ghcr.io/peter-mghendi/karata-platform:latest
```

Run:

```shell
docker run -d \
  --name karata-platform \
  --env-file path/to/your/.env \
  -p 5000:5000 \
  ghcr.io/peter-mghendi/karata-platform:latest
```

A PostgreSQL-compatible database is required.

### Pre-built binary

Pre-built server binaries are attached to GitHub Releases as `karata-platform-linux-<arch>.tar.gz`.

Builds are currently available for:

- `linux-arm64`
- `linux-x64`

```shell
tar -xzf karata-platform-linux-x64.tar.gz
chmod +x publish/x64/karata-platform

set -a && source path/to/your/.env && set +a
./publish/x64/karata-platform
```

The server expects its configuration to be supplied via environment variables.

### Building from source

```shell
git clone https://github.com/peter-mghendi/karata.git
cd karata

dotnet publish src/Karata.Platform -c Release
```
