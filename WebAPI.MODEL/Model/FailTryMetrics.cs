using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace PlasticHouseWebAPI.WebAPI.MODEL.Models
{
    public class IntentoFallidoMetric
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public string Metodo { get; set; } = string.Empty;
        public string Ruta { get; set; } = string.Empty;
        public int Codigo { get; set; }
        public string Ip { get; set; } = string.Empty;
        public DateTime Fecha { get; set; } = DateTime.UtcNow;
    }
}
