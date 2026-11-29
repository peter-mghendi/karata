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
