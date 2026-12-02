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

The server reads its configuration from environment variables. See [Configuration](#configuration).

### Building from source

```shell
git clone https://github.com/peter-mghendi/karata.git
cd karata

dotnet publish src/Karata.Trivia -c Release
```

## Configuration

The server reads its configuration from environment variables. For example, a `.env` file for the commands above:

```shell
DATABASE_URL=postgres://karata:change-me@db.example.com:5432/trivia_db
PLATFORM_URL=https://platform.example.com
PORT=5000

Keycloak__realm=karata
Keycloak__auth-server-url=https://id.example.com
Keycloak__resource=karata-trivia
Keycloak__credentials__secret=<the karata-trivia client's secret>
Keycloak__verify-token-audience=true
Keycloak__ssl-required=external
Keycloak__confidential-port=0

KARATA_ID_AUTHORITY=https://id.example.com/realms/karata
KARATA_ID_AUDIENCE=karata-platform
KARATA_ID_CLIENT_ID=karata-trivia
KARATA_ID_CLIENT_SECRET=<the karata-trivia client's secret>
```

| Variable                 | Description                                                                                                                                                                                                                                         |
|--------------------------|-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `DATABASE_URL`           | Required. The database, as `postgres://user:password@host:port/database`. It's created and migrated on startup. The password isn't URL-decoded, so keep it to letters, digits, `-` and `_`.                                                         |
| `PLATFORM_URL`           | Required. Where `Karata.Platform` lives. Trivia looks up a challenged player's profile there the first time it sees them.                                                                                                                            |
| `Keycloak__*`            | Required. The `karata-trivia` client's Keycloak adapter settings: the keys of its `keycloak.json`, with `__` for nesting. `Keycloak__auth-server-url` must be the address players sign in through, because tokens are checked against it.          |
| `KARATA_ID_*`            | Required to call Platform, which Trivia does on the player's behalf. It exchanges the player's token at the realm in `KARATA_ID_AUTHORITY`, as client `KARATA_ID_CLIENT_ID` with `KARATA_ID_CLIENT_SECRET`, for one meant for `KARATA_ID_AUDIENCE`. |
| `PORT`                   | The port to listen on, on all interfaces. Without it, the container image listens on 8080 and the binary on `http://localhost:5000`.                                                                                                               |
| `ASPNETCORE_ENVIRONMENT` | `Production` by default. `Development` adds the OpenAPI document and detailed errors.                                                                                                                                                              |
