
using Dapper;
using RegistroEmpleadosAPI.Data;

var builder = WebApplication.CreateBuilder(args);
// Configuración CORS para permitir la conexión con Vue.js
builder.Services.AddCors(options =>
{
    options.AddPolicy("VuePolicy", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
// Registrar la conexion a PostgreSQL
builder.Services.AddSingleton<DbConnectionFactory>();

var app = builder.Build();
app.UseCors("VuePolicy");
// Ruta principal
app.MapGet("/", () =>
{
    return "API de Registro de Empleados funcionando correctamente";
});

// Comprobar conexion con PostgreSQL
app.MapGet("/api/prueba-conexion", async (DbConnectionFactory factory) =>
{
    try
    {
        using var connection = factory.CreateConnection();
        await connection.OpenAsync();

        var database = await connection.QuerySingleAsync<string>(
            "SELECT current_database()");

        return Results.Ok(new
        {
            mensaje = "Conexion exitosa con PostgreSQL",
            baseDatos = database
        });
    }
    catch (Exception ex)
    {
        return Results.Problem(ex.Message);
    }
});

// GET: Obtener todos los empleados
app.MapGet("/api/empleados", async (DbConnectionFactory factory) =>
{
    using var connection = factory.CreateConnection();

    var empleados = await connection.QueryAsync(
        "SELECT * FROM empleados ORDER BY id");

    return Results.Ok(empleados);
});

// GET: Obtener un empleado por ID
app.MapGet("/api/empleados/{id:int}", async (int id, DbConnectionFactory factory) =>
{
    using var connection = factory.CreateConnection();

    var empleado = await connection.QueryFirstOrDefaultAsync(
        "SELECT * FROM empleados WHERE id = @Id",
        new { Id = id });

    return empleado is null
        ? Results.NotFound(new { mensaje = "Empleado no encontrado" })
        : Results.Ok(empleado);
});

// POST: Registrar un empleado
app.MapPost("/api/empleados", async (Empleado empleado, DbConnectionFactory factory) =>
{
    using var connection = factory.CreateConnection();

    var sql = """
        INSERT INTO empleados
        (nombre, apellido, correo, telefono, puesto, departamento, salario)
        VALUES
        (@Nombre, @Apellido, @Correo, @Telefono, @Puesto, @Departamento, @Salario)
        RETURNING id;
        """;

    var id = await connection.ExecuteScalarAsync<int>(sql, empleado);

    return Results.Created($"/api/empleados/{id}", new
    {
        mensaje = "Empleado registrado correctamente",
        id
    });
});

// PUT: Actualizar un empleado
app.MapPut("/api/empleados/{id:int}", async (int id, Empleado empleado, DbConnectionFactory factory) =>
{
    using var connection = factory.CreateConnection();

    var sql = """
        UPDATE empleados
        SET nombre = @Nombre,
            apellido = @Apellido,
            correo = @Correo,
            telefono = @Telefono,
            puesto = @Puesto,
            departamento = @Departamento,
            salario = @Salario
        WHERE id = @Id;
        """;

    var filas = await connection.ExecuteAsync(sql, new
    {
        empleado.Nombre,
        empleado.Apellido,
        empleado.Correo,
        empleado.Telefono,
        empleado.Puesto,
        empleado.Departamento,
        empleado.Salario,
        Id = id
    });

    return filas == 0
        ? Results.NotFound(new { mensaje = "Empleado no encontrado" })
        : Results.Ok(new { mensaje = "Empleado actualizado correctamente" });
});

// DELETE: Eliminar un empleado
app.MapDelete("/api/empleados/{id:int}", async (int id, DbConnectionFactory factory) =>
{
    using var connection = factory.CreateConnection();

    var filas = await connection.ExecuteAsync(
        "DELETE FROM empleados WHERE id = @Id",
        new { Id = id });

    return filas == 0
        ? Results.NotFound(new { mensaje = "Empleado no encontrado" })
        : Results.Ok(new { mensaje = "Empleado eliminado correctamente" });
});

app.Run();

// Modelo de empleado
public record Empleado(
    string Nombre,
    string Apellido,
    string Correo,
    string? Telefono,
    string? Puesto,
    string? Departamento,
    decimal Salario
);
