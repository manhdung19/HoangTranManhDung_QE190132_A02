using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessObjects;
using DataAccessLayer.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories.Implementations
{
    public class BookingRepository : IBookingRepository
    {
        //Singleton Pattern
        private static BookingRepository instance = null;
        private static readonly object instanceLock = new object();
        private BookingRepository() { }
        public static BookingRepository Instance
        {
            get
            {
                lock (instanceLock)
                {
                    if (instance == null)
                    {
                        instance = new BookingRepository();
                    }
                    return instance;
                }
            }
        }
        public List<BookingReservation> GetBookingsByCustomerId(int customerId)
        {
            using (var context = new FUMiniHotelManagementContext())
            {
                return context.BookingReservations
                    .Include(br => br.BookingDetails)
                        .ThenInclude(bd => bd.RoomInformation)
                    .Where(br => br.CustomerID == customerId)
                    .ToList();
            }
        }

        public List<BookingReservation> GetAllBookings()
        {
            using (var context = new FUMiniHotelManagementContext())
            {
                return context.BookingReservations
                    .Include(br => br.Customer)
                    .Include(br => br.BookingDetails)
                        .ThenInclude(bd => bd.RoomInformation)
                    .ToList();
            }
        }

        public List<BookingReservation> GetBookingsByDateRange(DateTime startDate, DateTime endDate)
        {
            using (var context = new FUMiniHotelManagementContext())
            {
                var reservationIds = context.BookingDetails
                    .Where(bd => bd.StartDate >= startDate && bd.EndDate <= endDate)
                    .Select(bd => bd.BookingReservationID)
                    .Distinct();

                return context.BookingReservations
                    .Include(br => br.Customer)
                    .Include(br => br.BookingDetails)
                    .Where(br => reservationIds.Contains(br.BookingReservationID))
                    .OrderByDescending(br => br.TotalPrice)
                    .ToList();
            }
        }
        public void AddBooking(BookingReservation booking)
        {
            using (var context = new FUMiniHotelManagementContext())
            {
                int maxId;

                if (context.BookingReservations.Any())
                {
                    maxId = context.BookingReservations.Max(b => b.BookingReservationID);
                }
                else
                {
                    maxId = 0;
                }

                booking.BookingReservationID = maxId + 1;

                context.BookingReservations.Add(booking);
                context.SaveChanges();
            }
        }
        public void UpdateBooking(BookingReservation booking)
        {
            using (var context = new FUMiniHotelManagementContext())
            {
                context.Update(booking);
                context.SaveChanges();
            }
        }
        public void DeleteBooking(int bookingId)
        {
            using (var context = new FUMiniHotelManagementContext())
            {
                var booking = context.BookingReservations.Include(b => b.BookingDetails).FirstOrDefault(b => b.BookingReservationID == bookingId);

                if (booking != null)
                {
                    context.BookingDetails.RemoveRange(booking.BookingDetails);
                    context.BookingReservations.Remove(booking);
                    context.SaveChanges();
                }
            }
        }
    }
}
