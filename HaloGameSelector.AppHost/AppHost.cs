using CoconutSharp.Aspire.Hosting;

// halogameselector.com is a Blazor app published as a static website (CoconutSharp.Blazor.Static, see
// build/StaticSite.targets): its pages are prerendered HTML and the selector runs in WebAssembly in the browser. It is
// hosted on Cloudflare Pages; it used to run on Azure App Service (HaloGameSelector, resource group Halo).
var builder = CoconutSharpApplication.CreateBuilder("HaloGameSelector", args);

builder.OnPublish(publish => publish.UseStaticWebsiteHosting(CoconutStaticWebsiteHosting.CloudflarePages));

// One environment: Production, published to the Pages project's production branch in the Cloudflare account that holds
// the halogameselector.com zone (the account is chosen by the Cloudflare token saved for this AppHost, not by this code).
builder.UseEnvironment("Production");

// Deploying connects the domain when it is not connected yet (its DNS record and the Pages custom domain) and, by
// CoconutSharp's defaults, redirects www. to it and HTTP to HTTPS, with HSTS. Canonical URLs, Open Graph and the sitemap
// use Site:BaseUrl from the web project's appsettings.json.
builder.AddStaticWebsite("website", "../HaloGameSelector")
    .OnPublish(publish => publish
        .UseCloudflarePages("halogameselector")
        .UsePublicOrigin("https://halogameselector.com"));

builder.Build().Run();
