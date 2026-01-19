using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;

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