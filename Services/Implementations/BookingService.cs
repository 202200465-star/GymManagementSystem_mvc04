using AutoMapper;
using GymManagementSystem.Data;
using GymManagementSystem.Helpers;
using GymManagementSystem.Models;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Services.Implementations
{
    public class BookingService : IBookingService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public BookingService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ServiceResult<IEnumerable<BookingViewModel>>> GetAllBookingsAsync()
        {
            var bookings = await _context.Bookings
                .Include(b => b.Member)
                .Include(b => b.Session)
                    .ThenInclude(s => s.Trainer)
                .Include(b => b.Session)
                    .ThenInclude(s => s.Category)
                .AsNoTracking()
                .ToListAsync();

            var bookingViewModels = _mapper.Map<IEnumerable<BookingViewModel>>(bookings);

            return ServiceResult<IEnumerable<BookingViewModel>>.Success(bookingViewModels);
        }

        public async Task<ServiceResult<BookingViewModel>> GetBookingByIdAsync(int id)
        {
            var booking = await _context.Bookings
                .Include(b => b.Member)
                .Include(b => b.Session)
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null)
                return ServiceResult<BookingViewModel>.NotFound("Booking not found.");

            var bookingViewModel = _mapper.Map<BookingViewModel>(booking);

            return ServiceResult<BookingViewModel>.Success(bookingViewModel);
        }

        public async Task<ServiceResult> CreateBookingAsync(int memberId, int sessionId)
        {
            var memberExists = await _context.Members.AnyAsync(m => m.Id == memberId);

            if (!memberExists)
                return ServiceResult.NotFound("Member not found.");

            var session = await _context.Sessions
                .Include(s => s.Bookings)
                .FirstOrDefaultAsync(s => s.Id == sessionId);

            if (session == null)
                return ServiceResult.NotFound("Session not found.");

            if (session.StartDate <= DateTime.Now)
                return ServiceResult.Validation("Only future sessions can be booked.");

            var hasActiveMembership = await _context.Memberships
                .AnyAsync(m => m.MemberId == memberId && m.EndDate > DateTime.Now);

            if (!hasActiveMembership)
                return ServiceResult.Validation("Member must have an active membership to book sessions.");

            var alreadyBooked = await _context.Bookings
                .AnyAsync(b => b.MemberId == memberId && b.SessionId == sessionId);

            if (alreadyBooked)
                return ServiceResult.Validation("Member cannot book the same session twice.");

            var bookingCount = await _context.Bookings
                .CountAsync(b => b.SessionId == sessionId);

            if (bookingCount >= session.Capacity)
                return ServiceResult.Validation("Session capacity is full.");

            var booking = new Booking
            {
                MemberId = memberId,
                SessionId = sessionId,
                BookingDate = DateTime.Now,
                IsAttended = false
            };

            await _context.Bookings.AddAsync(booking);
            await _context.SaveChangesAsync();

            return ServiceResult.Success("Booking created successfully.");
        }

        public async Task<ServiceResult> CancelBookingAsync(int bookingId)
        {
            var booking = await _context.Bookings
                .Include(b => b.Session)
                .FirstOrDefaultAsync(b => b.Id == bookingId);

            if (booking == null)
                return ServiceResult.NotFound("Booking not found.");

            if (booking.Session == null)
                return ServiceResult.NotFound("Session not found.");

            if (booking.Session.StartDate <= DateTime.Now)
                return ServiceResult.Validation("Only future bookings can be cancelled.");

            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();

            return ServiceResult.Success("Booking cancelled successfully.");
        }

        public async Task<ServiceResult> MarkAttendanceAsync(int bookingId)
        {
            var booking = await _context.Bookings
                .Include(b => b.Session)
                .FirstOrDefaultAsync(b => b.Id == bookingId);

            if (booking == null)
                return ServiceResult.NotFound("Booking not found.");

            if (booking.Session == null)
                return ServiceResult.NotFound("Session not found.");

            var now = DateTime.Now;

            if (!(booking.Session.StartDate <= now && booking.Session.EndDate >= now))
                return ServiceResult.Validation("Attendance can only be marked for ongoing sessions.");

            booking.IsAttended = true;

            await _context.SaveChangesAsync();

            return ServiceResult.Success("Attendance marked successfully.");
        }
    }
}