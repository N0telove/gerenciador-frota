var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.Run();


int[][] matriz =
[
    new int[3],
    new int[2],
    new int[1]
];
