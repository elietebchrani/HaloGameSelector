# Halo Game Selector

A fan concept for Halo Infinite unranked matchmaking: tick the team sizes, game modes
and maps you actually want, save the set as a library, and search only that. Ranked is
left untouched on purpose — a fixed pool is what makes ratings comparable — and Random
Game rolls one game out of everything for nights when nobody wants to decide.

Designed and built by **Elie Tebchrani** (*Decoder*) —
[X](https://x.com/elietebchrani) · [TikTok](https://tiktok.com/@DecoderSPK7).

## Projects

| Project | What it is |
|---|---|
| `HaloGameSelector` | ASP.NET Core host. Statically rendered pages, the document head, and the static assets. |
| `HaloGameSelector.Client` | Blazor WebAssembly. The selector itself and its data model. |

The pages are statically rendered so a crawler gets real HTML; only the selector is
interactive, and it runs in WebAssembly (`@rendermode InteractiveWebAssembly`), which is
prerendered on the server before the runtime takes over.

## Libraries

- **[AngryMonkey.CloudBlazor.Web](https://www.nuget.org/packages/AngryMonkey.CloudBlazor.Web)**
  owns the `<head>`: title and description, Open Graph and Twitter cards, JSON-LD,
  canonical URLs, robots directives, and the CSS bundles. `sitemap.xml` and `robots.txt`
  are endpoints generated in `Program.cs` rather than files that drift out of date.
- **[AngryMonkey.CloudMate](https://www.nuget.org/packages/AngryMonkey.CloudMate)**
  compiles every `.less` source to the `.css` beside it.

## Styles

One global stylesheet holds the palette as CSS custom properties
(`HaloGameSelector/src/css/app.less` → `wwwroot/css/app.css`). Everything else is Blazor
CSS isolation: each component has a `Name.razor.less` compiled to `Name.razor.css` next
to it, sharing mixins from `HaloGameSelector.Client/src/less/lib.less`.

CloudMate runs from the editor extension, not from the build, so the generated `.css`
files are committed. Edit the `.less`, never the `.css`. To compile from a terminal:

```bash
mate
```

Run it once in each project directory (both have a `mateconfig.json`), or `mate -w` to
watch.

## Running

```bash
dotnet run --project HaloGameSelector/HaloGameSelector.csproj
```

## Credits

Map thumbnails are AI-illustrated views from a fan-made map atlas, not gameplay
screenshots. An independent fan concept — not affiliated with or endorsed by 343
Industries, Halo Studios or Xbox Game Studios.
