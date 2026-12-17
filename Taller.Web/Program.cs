var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

// Sirve los archivos del Client (incluidos los .razor.js)
app.MapStaticAssets();

// Aqui van los endpoints Minimal API bajo /api/...

app.MapFallbackToFile("index.html");

app.Run();