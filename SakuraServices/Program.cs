using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using SakuraServices.Klipy;
using SakuraServices.Tenor;

if (Environment.GetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS") == null)
{
	throw new Exception(
		"GOOGLE_APPLICATION_CREDENTIALS is not set!!! Please put your FCM Service Account key file in there");
}

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSingleton(FirebaseApp.Create(new AppOptions()
{
	Credential = GoogleCredential.GetApplicationDefault()
		.CreateScoped("https://www.googleapis.com/auth/firebase.messaging"),
}));
string? klipyApiKey = Environment.GetEnvironmentVariable("KLIPY_API_KEY");
if (klipyApiKey == null)
{
	Console.WriteLine("Klipy API key not provided, the Klipy GIF proxy will not be available.");
}
else
{
	builder.Services.AddSingleton(new KlipyApi(klipyApiKey));
}

string? tenorApiKey = Environment.GetEnvironmentVariable("TENOR_API_KEY");
if (tenorApiKey == null)
{
	Console.WriteLine("Tenor API key not provided, the Tenor GIF proxy will not be available.");
}
else
{
	builder.Services.AddSingleton(new TenorApi(tenorApiKey));
}
WebApplication app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();