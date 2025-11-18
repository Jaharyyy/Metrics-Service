using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace PlasticHouseWebAPI.WebAPI.MODEL.Models
{
    public class TokenUsoMetric
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public string TokenHash { get; set; } = string.Empty; // Hash para seguridad
        public string Usuario { get; set; } = string.Empty;   // Username o UserId
        public string Ruta { get; set; } = string.Empty;
        public DateTime Fecha { get; set; } = DateTime.UtcNow;
        public bool Valido { get; set; }                      // Token válido o inválido
        public string Ip { get; set; } = string.Empty;
    }
}


