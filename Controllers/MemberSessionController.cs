using GymManagementSystem.Data;
using GymManagementSystem.Models;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Controllers
{
    [Authorize]
    public class MemberSessionController : Controller
    {
        private readonly IBookingService _bookingService;
        private readonly ISessionService _sessionService;
        private readonly ApplicationDbContext _context;

        public MemberSessionController(
            IBookingService bookingService,
            ISessionService sessionService,
            ApplicationDbContext context)
        {
            _bookingService = bookingService;
            _sessionService = sessionService;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var result = await _bookingService.GetAllBookingsAsync();

            if (!result.IsSuccess)
            {
                TempData["Error"] = "Failed to load bookings.";
                return View(Enumerable.Empty<BookingViewModel>());
            }

            return View(result.Data);
        }

        public async Task<IActionResult> Create()
        {
            await LoadDropdowns();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int memberId, int sessionId)
        {
            if (memberId <= 0 || sessionId <= 0)
            {
                ModelState.AddModelError(string.Empty, "Please select member and session.");
                await LoadDropdowns(memberId, sessionId);
                return View();
            }

            var result = await _bookingService.CreateBookingAsync(memberId, sessionId);

            if (!result.IsSuccess)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error);

                await LoadDropdowns(memberId, sessionId);
                return View();
            }

            TempData["Success"] = result.Message ?? "Booking created successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var result = await _bookingService.CancelBookingAsync(id);

            if (!result.IsSuccess)
                TempData["Error"] = result.Errors.FirstOrDefault() ?? "Failed to cancel booking.";
            else
                TempData["Success"] = result.Message ?? "Booking cancelled successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAttendance(int id)
        {
            var result = await _bookingService.MarkAttendanceAsync(id);

            if (!result.IsSuccess)
                TempData["Error"] = result.Errors.FirstOrDefault() ?? "Failed to mark attendance.";
            else
                TempData["Success"] = result.Message ?? "Attendance marked successfully.";

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> GetMembersForUpcomingSession(int sessionId)
        {
            var sessionsResult = await _sessionService.GetUpcomingSessionsAsync();

            var sessions = sessionsResult.IsSuccess && sessionsResult.Data != null
                ? sessionsResult.Data
                : Enumerable.Empty<SessionViewModel>();

            ViewBag.Sessions = new SelectList(sessions, "Id", "Description", sessionId);

            if (sessionId <= 0)
                return View(new List<Booking>());

            var bookings = await _context.Bookings
                .Include(b => b.Member)
                .Include(b => b.Session)
                .Where(b => b.SessionId == sessionId && b.Session.StartDate > DateTime.Now)
                .AsNoTracking()
                .ToListAsync();

            return View(bookings);
        }

        public async Task<IActionResult> GetMembersForOngoingSessions(int sessionId)
        {
            var sessionsResult = await _sessionService.GetOngoingSessionsAsync();

            var sessions = sessionsResult.IsSuccess && sessionsResult.Data != null
                ? sessionsResult.Data
                : Enumerable.Empty<SessionViewModel>();

            ViewBag.Sessions = new SelectList(sessions, "Id", "Description", sessionId);

            if (sessionId <= 0)
                return View(new List<Booking>());

            var now = DateTime.Now;

            var bookings = await _context.Bookings
                .Include(b => b.Member)
                .Include(b => b.Session)
                .Where(b => b.SessionId == sessionId &&
                            b.Session.StartDate <= now &&
                            b.Session.EndDate >= now)
                .AsNoTracking()
                .ToListAsync();

            return View(bookings);
        }

        private async Task LoadDropdowns(int? selectedMemberId = null, int? selectedSessionId = null)
        {
            var members = await _context.Members
                .AsNoTracking()
                .ToListAsync();

            var sessionsResult = await _sessionService.GetUpcomingSessionsAsync();

            var sessions = sessionsResult.IsSuccess && sessionsResult.Data != null
                ? sessionsResult.Data
                : Enumerable.Empty<SessionViewModel>();

            ViewBag.Members = new SelectList(members, "Id", "Name", selectedMemberId);
            ViewBag.Sessions = new SelectList(sessions, "Id", "Description", selectedSessionId);
        }
    }
}