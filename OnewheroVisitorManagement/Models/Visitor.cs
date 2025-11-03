using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;

namespace OnewheroVisitorManagement.Models
{
    public class Visitor
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string VisitorId { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }

        public string Address { get; set; }

        public List<string> Interests { get; set; }

        public DateTime RegistrationDate { get; set; }

        public DateTime VisitDate { get; set; }

        // Constructor to initialize the Interests list
        public Visitor()
        {
            Interests = new List<string>();
        }
    }
}