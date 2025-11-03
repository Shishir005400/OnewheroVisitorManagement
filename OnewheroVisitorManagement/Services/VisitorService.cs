using MongoDB.Driver;
using OnewheroVisitorManagement.Data;
using OnewheroVisitorManagement.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OnewheroVisitorManagement.Services
{
    public class VisitorService
    {
        private readonly IMongoCollection<Visitor> _visitors;

        public VisitorService()
        {
            var context = new MongoDBContext();
            _visitors = context.GetCollection<Visitor>("Visitors");
        }

        // CREATE - Add new visitor
        public async Task<bool> AddVisitor(Visitor visitor)
        {
            try
            {
                visitor.VisitorId = Guid.NewGuid().ToString();
                visitor.RegistrationDate = DateTime.Now;
                await _visitors.InsertOneAsync(visitor);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding visitor: {ex.Message}");
                return false;
            }
        }

        // READ - Get all visitors
        public async Task<List<Visitor>> GetAllVisitors()
        {
            try
            {
                return await _visitors.Find(_ => true).ToListAsync();
            }
            catch (Exception)
            {
                return new List<Visitor>();
            }
        }

        // READ - Get visitor by ID
        public async Task<Visitor> GetVisitorById(string visitorId)
        {
            try
            {
                return await _visitors.Find(v => v.VisitorId == visitorId).FirstOrDefaultAsync();
            }
            catch (Exception)
            {
                return null;
            }
        }

        // UPDATE - Update visitor
        public async Task<bool> UpdateVisitor(Visitor visitor)
        {
            try
            {
                var result = await _visitors.ReplaceOneAsync(
                    v => v.VisitorId == visitor.VisitorId,
                    visitor);
                return result.ModifiedCount > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        // DELETE - Delete visitor
        public async Task<bool> DeleteVisitor(string visitorId)
        {
            try
            {
                var result = await _visitors.DeleteOneAsync(v => v.VisitorId == visitorId);
                return result.DeletedCount > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        // SEARCH - Search visitors
        public async Task<List<Visitor>> SearchVisitors(string searchTerm)
        {
            try
            {
                var filter = Builders<Visitor>.Filter.Or(
                    Builders<Visitor>.Filter.Regex("FirstName", new MongoDB.Bson.BsonRegularExpression(searchTerm, "i")),
                    Builders<Visitor>.Filter.Regex("LastName", new MongoDB.Bson.BsonRegularExpression(searchTerm, "i")),
                    Builders<Visitor>.Filter.Regex("Email", new MongoDB.Bson.BsonRegularExpression(searchTerm, "i"))
                );
                return await _visitors.Find(filter).ToListAsync();
            }
            catch (Exception)
            {
                return new List<Visitor>();
            }
        }

        // Get visitor count
        public async Task<long> GetVisitorCount()
        {
            try
            {
                return await _visitors.CountDocumentsAsync(_ => true);
            }
            catch (Exception)
            {
                return 0;
            }
        }
    }
}