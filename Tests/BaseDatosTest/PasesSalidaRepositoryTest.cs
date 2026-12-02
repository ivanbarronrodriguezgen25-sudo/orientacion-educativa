using BaseDatos;
using BaseDatos.Documents;
using BaseDatos.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;

namespace BaseDatosTest;

public class PasesSalidaRepostoryTest
{
    private IServiceProvider serviceProvider;

    [SetUp]
    public void Setup()
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", false)
            .Build();

        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);
        services.Configure<MongoDbSettings>(configuration.GetSection("MongoDb"));

        services.AddSingleton<IMongoClient>(sp =>
        {
            var settings = sp.GetRequiredService<IOptions<MongoDbSettings>>().Value;
            return new MongoClient(settings.ConnectionString);
        });

        services.AddTransient<PasesSalidaRepository>();

        this.serviceProvider = services.BuildServiceProvider();
    }

    [TearDown]
    public void TearDown()
    {
        if(this.serviceProvider is IDisposable disposable)
        {
            disposable.Dispose();
        }
    }

    // 1. Listar pases de salida para un alumno existente
    [Test]
    public async Task ListarPasesAlumno()
    {
        var repository = this.serviceProvider.GetRequiredService<PasesSalidaRepository>();
        var list = await repository.ListarPasesAlumno(24328051051234);
        int cantidadPasesEsperados = 2;

        int cantidadPasesObtenidos = list.Count;

        Assert.That(cantidadPasesEsperados == cantidadPasesObtenidos, $"Se esparaban {cantidadPasesEsperados} registros y se obtuvieron {cantidadPasesObtenidos} de la base de datos");
    }
    
    [Test]
    public async Task ObtenerPase()
    {
        var repository = this.serviceProvider.GetRequiredService<PasesSalidaRepository>();
        ObjectId id = ObjectId.Parse("6af2551ede8bb4f1a5b12b27");
        var pase = await repository.Consultar(id);
        Assert.That(pase is not null, "No se encontró el pase con el ID proporcionado");
    }

    [Test]
    public async Task Insertar()
    {
        var repository = this.serviceProvider.GetRequiredService<PasesSalidaRepository>();
        PaseSalida pase = new PaseSalida();
        pase.Carrera = "Electrónica";
        pase.Fecha = new DateTime(2026, 11, 1, 9, 15, 0);
        pase.Grupo = "E";
        pase.Motivo = "Cuestiones familiares";
        pase.NombreTutor = "Sr. Juan Pérez";
        pase.NumControl = 24328051052222;
        pase.Parentesco = "Padre";
        pase.Semestre = 1;
        pase.Telefono = "8333334455";
        
        await repository.Insertar(pase);
    }

    [Test]
    public async Task Modificar()
    {
        var repository = this.serviceProvider.GetRequiredService<PasesSalidaRepository>();
        PaseSalidaModificar pase = new PaseSalidaModificar();
        pase.Id = ObjectId.Parse("6af25e2a3e395be9bca81b8e");
        pase.Fecha = new DateTime(2026, 10, 30, 9, 15, 0);
        pase.Motivo = "Cuestiones familiares";
        pase.NombreTutor = "Sr. Juan Pérez";
        pase.Parentesco = "Padre";
        pase.Telefono = "8333334465";
        pase.Comentarios = "El padre comentó que saldrían de viaje por las festividades del día de muertos";

        await repository.Modificar(pase);
    }

    [Test]
    public async Task Eliminar()
    {
        var repository = this.serviceProvider.GetRequiredService<PasesSalidaRepository>();
        ObjectId id = ObjectId.Parse("6af25e2a3e395be9bca81b8e");

        await repository.Eliminar(id);
    }
}