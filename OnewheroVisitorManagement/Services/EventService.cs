using MongoDB.Driver;
using OnewheroVisitorManagement.Data;
using OnewheroVisitorManagement.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OnewheroVisitorManagement.Services
{
    public class EventService
    {
        private readonly IMongoCollection<Event> _events;

        public EventService()
        {
            var context = new MongoDBContext();
            _events = context.GetCollection<Event>("Events");
        }

        // CREATE - Add new event
        public async Task<bool> AddEvent(Event eventItem)
        {
            try
            {
                eventItem.EventId = Guid.NewGuid().ToString();
                await _events.InsertOneAsync(eventItem);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding event: {ex.Message}");
                return false;
            }
        }

        // READ - Get all events
        public async Task<List<Event>> GetAllEvents()
        {
            try
            {
                return await _events.Find(_ => true).ToListAsync();
            }
            catch (Exception)
            {
                return new List<Event>();
            }
        }

        // READ - Get upcoming events
        public async Task<List<Event>> GetUpcomingEvents()
        {
            try
            {
                var filter = Builders<Event>.Filter.Gte(e => e.EventDate, DateTime.Today);
                return await _events.Find(filter).SortBy(e => e.EventDate).ToListAsync();
            }
            catch (Exception)
            {
                return new List<Event>();
            }
        }

        // READ - Get event by ID
        public async Task<Event> GetEventById(string eventId)
        {
            try
            {
                return await _events.Find(e => e.EventId == eventId).FirstOrDefaultAsync();
            }
            catch (Exception)
            {
                return null;
            }
        }

        // UPDATE - Update event
        public async Task<bool> UpdateEvent(Event eventItem)
        {
            try
            {
                var result = await _events.ReplaceOneAsync(
                    e => e.EventId == eventItem.EventId,
                    eventItem);
                return result.ModifiedCount > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        // DELETE - Delete event
        public async Task<bool> DeleteEvent(string eventId)
        {
            try
            {
                var result = await _events.DeleteOneAsync(e => e.EventId == eventId);
                return result.DeletedCount > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        // Get event count
        public async Task<long> GetEventCount()
        {
            try
            {
                var filter = Builders<Event>.Filter.Gte(e => e.EventDate, DateTime.Today);
                return await _events.CountDocumentsAsync(filter);
            }
            catch (Exception)
            {
                return 0;
            }
        }
    }
}