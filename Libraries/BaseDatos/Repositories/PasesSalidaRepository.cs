using BaseDatos.Documents;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;

namespace BaseDatos.Repositories;

public class PasesSalidaRepository : Repository
{
    /*
    a) Insertar un pase de salida
b) Modifcar un pase de salida
c) Eliminar un pase de salida
d) Consultar un pase de Salida
e) Consultar los pases de un alumno
*/
    private readonly IMongoCollection<PaseSalida> pases;
    public PasesSalidaRepository(IMongoClient client, IOptions<MongoDbSettings> options) : base(client, options)
    {
        var db = client.GetDatabase(options.Value.DatabaseName);
        this.pases = db.GetCollection<PaseSalida>("pases-salida");
    }

    public async Task Insertar(PaseSalida item)
    {
        await this.pases.InsertOneAsync(item);
    }

    public async Task Modificar(PaseSalidaModificar item)
    {
        await this.pases.UpdateOneAsync(
            x => x.Id == item.Id,
            Builders<PaseSalida>.Update
                .Set(x => x.Fecha, item.Fecha)
                .Set(x => x.Motivo, item.Motivo)
                .Set(x => x.NombreTutor, item.NombreTutor)
                .Set(x => x.Parentesco, item.Parentesco)
                .Set(x => x.Telefono, item.Telefono)
                .Set(x => x.Comentarios, item.Comentarios)
        );
    }

    public async Task Eliminar(ObjectId id)
    {
        await this.pases.DeleteOneAsync(x => x.Id == id);
    }

    public async Task<PaseSalida> Consultar(ObjectId id)
    {
        var respuesta = await this.pases.FindAsync(x => x.Id == id);
        var pase = await respuesta.FirstOrDefaultAsync();
        return pase;
    }

    public async Task<List<PaseSalida>> ListarPasesAlumno(long numControl)
    {
        var respuesta = await this.pases.FindAsync(x => x.NumControl == numControl);
        var pases = await respuesta.ToListAsync();
        return pases;
    }
}