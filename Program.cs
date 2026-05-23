var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();


app.UseHttpsRedirection();



app.MapGet("/", () =>
{
    return "Bienvenido a mi API de ASP.NET Core!";
});

app.MapGet("/Presentacion", () =>
{
    var persona = new Dictionary<string, string>
    {
        {"nombre", "Wilian"},
        {"apellido", "Pilier"}
    };
    return $"Hola  mi nombre es {persona["nombre"]} y mi apellido es {persona["apellido"]} Y soy estudiante de software";
    
});

app.Run();

