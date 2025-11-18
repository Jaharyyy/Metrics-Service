using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace PlasticHouseWebAPI.WebAPI.MODEL.Models
{
    public class PingMetric
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public double ResponseTimeMs { get; set; }
        public string Status { get; set; } = "OK";
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
