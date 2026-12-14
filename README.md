# Halo Game Selector

A fan concept for Halo Infinite unranked matchmaking.

Ranked stays fixed on purpose: a locked pool of maps and modes is what makes ratings
comparable across players. Unranked has no such reason to be locked, so this reworks it
around the player instead. Tick the team sizes you actually play, then the modes and
maps inside each one, save that combination as a library, and search only what you
picked. Random Game rolls one match out of everything, for nights when nobody wants to
decide.

Built for a large screen: the team size tabs, the objectives and maps side by side, and
the search bar all assume the room a desktop or a laptop gives them, not a phone.

Designed and built by **Elie Tebchrani** (*Decoder*).
[Twitter/X](https://x.com/elietebchrani) · [TikTok](https://tiktok.com/@DecoderSPK7) ·
[GitHub](https://github.com/elietebchrani/HaloGameSelector)

## Projects

| Project | What it is |
|---|---|
| `HaloGameSelector.AppHost` | CoconutSharp Aspire AppHost: runs the site locally and deploys it to Cloudflare Pages. |
| `HaloGameSelector` | ASP.NET Core host: statically rendered pages, the document head, and the static assets. |
| `HaloGameSelector.Client` | Blazor WebAssembly: the selector itself and its data model. |

The pages are statically rendered so a crawler gets real HTML. Only the selector is
interactive, and it runs in WebAssembly (`@rendermode InteractiveWebAssembly`), which is
prerendered on the server before the runtime takes over.

## Libraries

- **[AngryMonkey.CloudBlazor.Web](https://www.nuget.org/packages/AngryMonkey.CloudBlazor.Web)**
  owns the `<head>`: title and description, Open Graph and Twitter cards, JSON-LD,
  canonical URLs, robots directives, and the CSS bundles. `sitemap.xml` and `robots.txt`
  are endpoints generated in `Program.cs` instead of files that drift out of date.
- **[AngryMonkey.CloudMate](https://www.nuget.org/packages/AngryMonkey.CloudMate)**
  compiles every `.less` source into the `.css` beside it.

## Styles

One global stylesheet holds the palette as CSS custom properties
(`HaloGameSelector/src/css/app.less`, compiled to `wwwroot/css/app.css`). Everything else
is Blazor CSS isolation: each component has a `Name.razor.less` compiled to
`Name.razor.css` next to it, sharing mixins from
`HaloGameSelector.Client/src/less/lib.less`.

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

Or start `HaloGameSelector.AppHost` (F5 in Visual Studio), which also opens the Aspire dashboard and the CoconutSharp launcher.

## Publishing and hosting

The site is a static website on Cloudflare Pages (project `halogameselector`, domain halogameselector.com). `dotnet publish` renders the pages, `sitemap.xml` and `robots.txt` to plain files with CoconutSharp.Blazor.Static (`build/StaticSite.targets`), in WebAssembly-islands mode: the pages are prerendered HTML, and the selector becomes interactive once the .NET WebAssembly runtime has loaded in the browser.

```bash
dotnet publish HaloGameSelector/HaloGameSelector.csproj -c Release
```

Pages are written as `about.html` rather than `about/index.html`, so Cloudflare Pages serves `/about` without a trailing-slash redirect. Canonical URLs, Open Graph and the sitemap use `Site:BaseUrl` from `appsettings.json`.

To deploy, start the AppHost and use the CoconutSharp launcher in the dashboard. The first time, it asks for a Cloudflare API token for the account that holds halogameselector.com, and saves it encrypted in the AppHost's user secrets.

## Credits

Map thumbnails are AI-illustrated views from a fan-made map atlas, not gameplay
screenshots. An independent fan concept, not affiliated with or endorsed by 343
Industries, Halo Studios or Xbox Game Studios.
