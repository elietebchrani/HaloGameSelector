using AngryMonkey.CloudBlazor;
using AngryMonkey.CloudBlazor.Web;
using HaloGameSelector.Components;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// The pages are statically rendered; only the selector itself is interactive, and it
// runs in WebAssembly (see Components/Pages/Home.razor).
builder.Services.AddRazorComponents().AddInteractiveWebAssemblyComponents();

// CloudBlazor.Web owns the <head>: title, meta, social cards, robots and bundles.
builder.Services.AddCloudWeb(config =>
{
    config.TitleSuffix = " · Halo Game Selector";

    config.PageDefaults
        .SetTitle("Halo Game Selector")
        .SetDescription("A fan concept for Halo Infinite unranked matchmaking: tick the team sizes, modes and maps you actually want and search only those.")
        .SetKeywords("halo infinite, matchmaking, unranked, playlist, map picker, game selector, fan concept")
        .SetFavicon("/favicon.svg")
        .SetThemeColor("#08090b")
        .SetManifest("/site.webmanifest")
        .SetSiteName("Halo Game Selector")
        .SetLocale("en_US")
        .SetMaxImagePreview(CloudMaxImagePreviews.Large)
        .SetMaxSnippet(-1)
        .SetImage(new CloudPageImage
        {
            Url = "/img/social-card.png",
            Width = 1200,
            Height = 630,
            Alt = "Halo Game Selector — pick the team sizes, modes and maps you want"
        })
        .SetTwitterCreator("@elietebchrani")
        .AddHeadLinks(
            CloudHeadLink.Preconnect("https://fonts.googleapis.com"),
            CloudHeadLink.Preconnect("https://fonts.gstatic.com", crossOrigin: "anonymous"),
            CloudHeadLink.AppleTouchIcon("/apple-touch-icon.png", "180x180"))
        .AppendBundles(
            new CloudBundle
            {
                // Google Fonts serves its own optimised CSS, so it is taken as-is.
                Source = "https://fonts.googleapis.com/css2?family=Saira+Condensed:wght@500;600;700&family=Barlow:wght@400;500;600&family=IBM+Plex+Mono:wght@400;500&display=swap",
                MinOnRelease = false,
                AppendVersion = false,
                UseMapping = false
            },
            new CloudBundle
            {
                // Generated from src/css/app.less by CloudMate.
                Source = "css/app.css",
                MinOnRelease = false,
                AppendVersion = true
            },
            new CloudBundle
            {
                // Blazor's scoped-CSS bundle: every .razor.css in this project and in
                // HaloGameSelector.Client, resolved through the static asset manifest.
                Source = "HaloGameSelector.styles.css",
                MinOnRelease = false,
                AppendVersion = true
            });
});

WebApplication app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.MapStaticAssets();

app.UseAntiforgery();

// Both SEO files are generated from code rather than kept as files that drift.
app.MapCloudSitemap(sitemap => sitemap
    .Add("/", changeFrequency: CloudChangeFrequencies.Weekly, priority: 1.0)
    .Add("/about", changeFrequency: CloudChangeFrequencies.Monthly, priority: 0.5));

app.MapCloudRobotsTxt(robots => robots
    .Allow("/")
    .AddSitemap("/sitemap.xml"));

app.MapRazorComponents<App>()
    .AddInteractiveWebAssemblyRenderMode();

app.Run();
