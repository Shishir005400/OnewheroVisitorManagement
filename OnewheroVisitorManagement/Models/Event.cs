using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace OnewheroVisitorManagement.Models
{
    public class Event
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string EventId { get; set; }
        public string EventName { get; set; }
        public string EventType { get; set; }
        public string Description { get; set; }
        public DateTime EventDate { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public decimal Price { get; set; }
        public int Capacity { get; set; }
        public int AvailableSlots { get; set; }
        public string Location { get; set; }
    }
}