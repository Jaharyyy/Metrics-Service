using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace PlasticHouseWebAPI.WebAPI.MODEL.Models
{
    public class TiempoRespuestaMetric
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public string Metodo { get; set; } = string.Empty;
        public string Ruta { get; set; } = string.Empty;
        public double Milisegundos { get; set; }
        public DateTime Fecha { get; set; } = DateTime.UtcNow;
    }
}

