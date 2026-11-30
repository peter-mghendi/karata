# Karata.Desktop

`Karata.Desktop` is a multiplatform [Photino](https://www.tryphotino.io/) desktop app built completely on public, documented APIs,
the `Karata.Kit` SDK and the `Karata.Surface` UI kit.

> [!NOTE]
> The desktop app is experimental.

## Running it

### Pre-built binary (recommended)

Pre-built desktop binaries are attached to GitHub Releases as `karata-desktop-<runtime>.tar.gz`.

Builds are currently available for:

- `linux-arm64`
- `linux-x64`

```shell
tar -xzf karata-desktop-linux-x64.tar.gz
chmod +x publish/linux-x64/karata-desktop

set -a && source path/to/your/.env && set +a
./publish/linux-x64/karata-desktop
```

The app expects its configuration to be supplied via environment variables.

### Building from source

```shell
git clone https://github.com/peter-mghendi/karata.git
cd karata

dotnet publish src/Karata.Desktop -c Release
```
