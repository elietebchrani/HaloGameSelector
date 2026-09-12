using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

// The WebAssembly entry point. Routing and the document head stay on the server
// (see HaloGameSelector/Program.cs); this host only runs the interactive components
// the server marks with @rendermode InteractiveWebAssembly.
WebAssemblyHostBuilder builder = WebAssemblyHostBuilder.CreateDefault(args);

await builder.Build().RunAsync();
