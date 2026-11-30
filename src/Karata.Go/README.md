# Karata.Go

`Karata.Go` is a tiny link shortener service that understands Karata auth, intended to be used by other services.
It is built on the `Karata.Runtime` "framework".

## Running it

### Docker (recommended)

The latest server image is published to GitHub Container Registry.

Pull:

```shell
docker pull ghcr.io/peter-mghendi/karata-go:latest
```

Run:

```shell
docker run -d \
  --name karata-go \
  --env-file path/to/your/.env \
  -p 5000:5000 \
  ghcr.io/peter-mghendi/karata-go:latest
```

A PostgreSQL-compatible database is required.

### Pre-built binary

Pre-built server binaries are attached to GitHub Releases as `karata-go-linux-<arch>.tar.gz`.

Builds are currently available for:

- `linux-arm64`
- `linux-x64`

```shell
tar -xzf karata-go-linux-x64.tar.gz
chmod +x publish/x64/karata-go

set -a && source path/to/your/.env && set +a
./publish/x64/karata-go
```

The server expects its configuration to be supplied via environment variables.

### Building from source

```shell
git clone https://github.com/peter-mghendi/karata.git
cd karata

dotnet publish src/Karata.Go -c Release
```
