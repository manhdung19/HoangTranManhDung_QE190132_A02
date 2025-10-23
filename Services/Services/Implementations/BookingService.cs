using Services.Services.Interfaces;
using BusinessObjects;
using DataAccessLayer.Repositories.Implementations;
using DataAccessLayer.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Services.Implementations
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepository;

        public BookingService()
        {
            _bookingRepository = BookingRepository.Instance;
        }
        public List<BookingReservation> GetAllBookings()
        {
            return _bookingRepository.GetAllBookings();
        }
        public List<BookingReservation> GetBookingsByCustomerId(int customerId)
        {
            return _bookingRepository.GetBookingsByCustomerId(customerId);
        }

        public List<BookingReservation> GetBookingsReport(DateTime startDate, DateTime endDate)
        {
            return _bookingRepository.GetBookingsByDateRange(startDate, endDate);
        }
        public void AddBooking(BookingReservation booking)
        {
            _bookingRepository.AddBooking(booking);
        }
        public void UpdateBooking(BookingReservation booking)
        {
            _bookingRepository.UpdateBooking(booking);
        }
        public void DeleteBooking(int bookingId)
        {
            _bookingRepository.DeleteBooking(bookingId);
        }
    }
}
