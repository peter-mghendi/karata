# Karata.Desktop

`Karata.Desktop` is a multiplatform [Photino](https://www.tryphotino.io/) desktop app built completely on public, documented APIs,
the `Karata.Kit` SDK and the `Karata.Surface` UI kit.

It shares its pages with `Karata.Web`, so it has everything the browser client has:
cards (rooms, live games with friends or the bot, spectating, replays and results), trivia, profiles and the activity feed.
Room links and QR codes point to `Karata.Web`, so anyone can join from a browser.

You sign in through your system browser. The app doesn't remember you between launches yet, so you sign in each time you start it.

## Running it

### Pre-built binary (recommended)

Pre-built desktop binaries are attached to GitHub Releases as `karata-desktop-<runtime>.tar.gz`.

Builds are currently available for:

- `linux-arm64`
- `linux-x64`

```shell
tar -xzf karata-desktop-linux-x64.tar.gz
chmod +x publish/linux-x64/karata-desktop

./publish/linux-x64/karata-desktop
```

On Linux, the app needs:

- WebKitGTK 4.1 and GTK 3 to draw its window (`libwebkit2gtk-4.1-0` on Debian and Ubuntu).
- `xsel` to copy room links and IDs.
- GStreamer's plugins to play trivia's sounds (`gstreamer1.0-plugins-good` on Debian and Ubuntu).

### Building from source

```shell
git clone https://github.com/peter-mghendi/karata.git
cd karata

dotnet publish src/Karata.Desktop -c Release
```

## Configuration

The app reads no configuration. Which services it talks to depends on how it was built:

- Release builds, including the pre-built binaries and `dotnet publish`, use the hosted services at `karata.app`.
- Debug builds, including `dotnet run` and the AppHost, use the local services the AppHost starts.

The service addresses live in `Hosts` in `Karata.Surface`, and the sign-in client in [`Configuration.cs`](Configuration.cs).

On Linux, the app sets `WEBKIT_SKIA_ENABLE_CPU_RENDERING=1` for itself so that WebKitGTK draws on the CPU, because its GPU renderer blurs text.
If you set the variable yourself, the app keeps your value.
