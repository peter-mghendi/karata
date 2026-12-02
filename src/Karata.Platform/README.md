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

A PostgreSQL database with the [TimescaleDB](https://github.com/timescale/timescaledb) extension is required.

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

The server reads its configuration from environment variables. See [Configuration](#configuration).

### Building from source

```shell
git clone https://github.com/peter-mghendi/karata.git
cd karata

dotnet publish src/Karata.Platform -c Release
```

## Configuration

The server reads its configuration from environment variables. For example, a `.env` file for the commands above:

```shell
DATABASE_URL=postgres://karata:change-me@db.example.com:5432/platform_db
PORT=5000

Keycloak__realm=karata
Keycloak__auth-server-url=https://id.example.com
Keycloak__resource=karata-platform
Keycloak__credentials__secret=<the karata-platform client's secret>
Keycloak__verify-token-audience=true
Keycloak__ssl-required=external
Keycloak__confidential-port=0
```

| Variable                 | Description                                                                                                                                                                                                                                          |
|--------------------------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `DATABASE_URL`           | Required. The database, as `postgres://user:password@host:port/database`. It's created and migrated on startup. The password isn't URL-decoded, so keep it to letters, digits, `-` and `_`.                                                          |
| `Keycloak__*`            | Required. The `karata-platform` client's Keycloak adapter settings: the keys of its `keycloak.json`, with `__` for nesting. `Keycloak__auth-server-url` must be the address players sign in through, because tokens are checked against it.         |
| `PORT`                   | The port to listen on, on all interfaces. Without it, the container image listens on 8080 and the binary on `http://localhost:5000`.                                                                                                                |
| `ASPNETCORE_ENVIRONMENT` | `Production` by default. `Development` adds the OpenAPI document and detailed errors.                                                                                                                                                               |
