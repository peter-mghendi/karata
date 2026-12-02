# Karata.Web

`Karata.Web` is the official browser client built completely on public, documented APIs,
the `Karata.Kit` SDK and the `Karata.Surface` UI kit.

## Running it

### Release artifact

Compiled frontend assets are attached to GitHub Releases as `karata-web.tar.gz`.

Extract the archive and serve the resulting files using any static web server.

```shell
tar -xzf karata-web.tar.gz
```

### Published assets branch

The latest generated frontend assets are also available in the `releases-web` branch.

This branch contains build output only and may be used directly with static hosting providers.

### Building from source

```shell
git clone https://github.com/peter-mghendi/karata.git
cd karata

dotnet publish src/Karata.Web -c Release
```

## Configuration

`Karata.Web` runs entirely in the browser and reads no configuration. Which services it talks to is decided when it's built:

- Published builds, including the release artifact and the `releases-web` branch, use the hosted services at `karata.app`.
- Development builds, including `dotnet run` and the AppHost, use the local services the AppHost starts.

The service addresses live in `Hosts` in `Karata.Surface`, and the sign-in client in [`Configuration.cs`](Configuration.cs).
Its pages come from `Karata.Surface` too, where `Karata.Desktop` shares them.
