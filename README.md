[![Verify Solution](https://github.com/peter-mghendi/karata/actions/workflows/verify.yml/badge.svg)](https://github.com/peter-mghendi/karata/actions/workflows/verify.yml)
[![Publish Artifacts](https://github.com/peter-mghendi/karata/actions/workflows/publish.yml/badge.svg)](https://github.com/peter-mghendi/karata/actions/workflows/publish.yml)
[![Netlify Status](https://api.netlify.com/api/v1/badges/0b4734fe-7614-4aac-99ca-fafa54e2f942/deploy-status)](https://app.netlify.com/projects/karata/deploys)

# karata

> Karata (cards) is a Swahili word that refers to both the Kenyan game of cards and the cards used to play it.

A small platform for real-time games over ASP.NET Core SignalR/websockets.

It started out as a card game and has grown a bit since: there's now a trivia game too, plus the services and clients they share.
Everything signs in through the same OAuth2/OIDC auth, talks to the same platform for users and activity, and is built on a shared SDK, server "framework" and UI kit.

## How to run this

> [!NOTE]
> This requires both the [.NET 11 SDK](https://get.dot.net/11) and the [.NET Aspire CLI](https://aspire.dev).
>
> PostgreSQL and Keycloak are provisioned automatically as Docker containers by Aspire, so no separate installation is required.

The easiest way to run everything locally is to run the [Aspire AppHost](src/Karata.AppHost/AppHost.cs):

```shell
git clone https://github.com/peter-mghendi/karata.git
cd karata

aspire run
# OR
dotnet run --project src/Karata.AppHost/Karata.AppHost.csproj
```

This starts the following services:
- A [PostgreSQL](https://www.postgresql.org/) database
- A [Keycloak](https://www.keycloak.org/) server
- Karata.Platform
- Karata.Go
- Karata.Cards
- Karata.Trivia
- Karata.Bot
- Karata.Web
- Karata.Operations
- Karata.Desktop

> [!IMPORTANT]
> Every application is configured as an OAuth 2.0/OpenID Connect (OIDC) client.
>
> Confidential clients are created with a default client secret. You can regenerate this secret at any time from the Keycloak Admin Console.
>
> For more information, see the Keycloak Server Administration guide:
>
> * [OIDC authentication flows](https://www.keycloak.org/docs/latest/server_admin/index.html#con-oidc-auth-flows_server_administration_guide)
> * [Confidential client credentials](https://www.keycloak.org/docs/latest/server_admin/index.html#_client-credentials)

To run a single project on its own (Docker images, pre-built binaries or building from source), see its README below.

## Projects

### Games

- [`Karata.Cards`](src/Karata.Cards) - real-time Kenyan street poker.
- [`Karata.Trivia`](src/Karata.Trivia) - a trivia game, adapted from QuizWars.

### Services

- [`Karata.Platform`](src/Karata.Platform) - mostly infrastructure, a centralized user and activity service.
- [`Karata.Go`](src/Karata.Go) - a tiny link shortener that understands Karata auth.
- [`Karata.Bot`](src/Karata.Bot) - a reference bot implementation.

### Clients

- [`Karata.Web`](src/Karata.Web) - the official browser client.
- [`Karata.Desktop`](src/Karata.Desktop) - a multiplatform desktop app (experimental).
- [`Karata.Operations`](src/Karata.Operations) - an operations dashboard for browsing rooms and games.

The servers and the bot are built on the `Karata.Runtime` "framework". The clients are built completely on public, documented APIs, the `Karata.Kit` SDK and the `Karata.Surface` UI kit.

## Included Packages

- `Karata.Pips` - a .NET class library that defines some common card-game primitives - cards, suits, faces/ranks, decks and piles, with a complete [test suite](test/Karata.Pips.Tests).
- `Karata.Pebble` - a tiny, platform-agnostic, [Flux](https://github.com/facebookarchive/flux)-inspired state store built around `System.Reactive` [`BehaviourSubjects`](https://reactivex.io/documentation/subject.html)
- `Karata.Kit` - an all-encompassing, platform-agnostic SDK classlib that contains the majority of client functionality for `Karata.Bot`, `Karata.Cards` (including the game rules engine), `Karata.Platform` and `Karata.Trivia`.
- `Karata.Runtime` - a server focused lib that bootstraps functionality common to Karata servers including OAuth2/OIDC (including [RFC 8693 Token Exchange](https://datatracker.ietf.org/doc/html/rfc8693) for delegated/"on-behalf-of" auth), health checks, OpenTelemetry, SignalR, WebPush, CORS and more.
- `Karata.Surface` - a Razor class library that contains shared frontend functionality including Razor UI Components and frontend OAuth2/OIDC auth.
