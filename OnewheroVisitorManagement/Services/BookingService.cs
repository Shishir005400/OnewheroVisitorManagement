using MongoDB.Driver;
using OnewheroVisitorManagement.Data;
using OnewheroVisitorManagement.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OnewheroVisitorManagement.Services
{
    public class BookingService
    {
        private readonly IMongoCollection<Booking> _bookings;
        private readonly EventService _eventService;

        public BookingService()
        {
            var context = new MongoDBContext();
            _bookings = context.GetCollection<Booking>("Bookings");
            _eventService = new EventService();
        }

        // CREATE - Create booking
        public async Task<bool> CreateBooking(Booking booking)
        {
            try
            {
                // Check event availability
                var eventItem = await _eventService.GetEventById(booking.EventId);

                if (eventItem == null)
                {
                    Console.WriteLine("Event not found");
                    return false;
                }

                if (eventItem.AvailableSlots < booking.NumberOfTickets)
                {
                    Console.WriteLine("Not enough slots");
                    return false;
                }

                booking.BookingId = Guid.NewGuid().ToString();
                booking.BookingDate = DateTime.Now;
                booking.Status = "Confirmed";

                await _bookings.InsertOneAsync(booking);

                // Update event slots
                eventItem.AvailableSlots -= booking.NumberOfTickets;
                await _eventService.UpdateEvent(eventItem);

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating booking: {ex.Message}");
                return false;
            }
        }

        // READ - Get all bookings
        public async Task<List<Booking>> GetAllBookings()
        {
            try
            {
                return await _bookings.Find(_ => true).ToListAsync();
            }
            catch (Exception)
            {
                return new List<Booking>();
            }
        }

        // READ - Get bookings by visitor
        public async Task<List<Booking>> GetBookingsByVisitor(string visitorId)
        {
            try
            {
                return await _bookings.Find(b => b.VisitorId == visitorId).ToListAsync();
            }
            catch (Exception)
            {
                return new List<Booking>();
            }
        }

        // READ - Get bookings by event
        public async Task<List<Booking>> GetBookingsByEvent(string eventId)
        {
            try
            {
                return await _bookings.Find(b => b.EventId == eventId).ToListAsync();
            }
            catch (Exception)
            {
                return new List<Booking>();
            }
        }

        // UPDATE - Cancel booking
        public async Task<bool> CancelBooking(string bookingId)
        {
            try
            {
                var booking = await _bookings.Find(b => b.BookingId == bookingId).FirstOrDefaultAsync();

                if (booking == null || booking.Status == "Cancelled")
                {
                    return false;
                }

                booking.Status = "Cancelled";
                await _bookings.ReplaceOneAsync(b => b.BookingId == bookingId, booking);

                // Return slots to event
                var eventItem = await _eventService.GetEventById(booking.EventId);
                if (eventItem != null)
                {
                    eventItem.AvailableSlots += booking.NumberOfTickets;
                    await _eventService.UpdateEvent(eventItem);
                }

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        // Get booking count
        public async Task<long> GetBookingCount()
        {
            try
            {
                var filter = Builders<Booking>.Filter.Eq(b => b.Status, "Confirmed");
                return await _bookings.CountDocumentsAsync(filter);
            }
            catch (Exception)
            {
                return 0;
            }
        }
    }
}