using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.Controllers
{
    [Authorize]
    public class MemberSessionController : Controller
    {
        private readonly IBookingService _bookingService;
        private readonly ISessionService _sessionService;
        private readonly IMemberService _memberService;

        public MemberSessionController(
            IBookingService bookingService,
            ISessionService sessionService,
            IMemberService memberService)
        {
            _bookingService = bookingService;
            _sessionService = sessionService;
            _memberService = memberService;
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

            var bookingsResult = await _bookingService.GetBookingsForUpcomingSessionAsync(sessionId);

            if (!bookingsResult.IsSuccess)
            {
                TempData["Error"] = "Failed to load upcoming session members.";
                return View(Enumerable.Empty<BookingViewModel>());
            }

            return View(bookingsResult.Data);
        }

        public async Task<IActionResult> GetMembersForOngoingSessions(int sessionId)
        {
            var sessionsResult = await _sessionService.GetOngoingSessionsAsync();

            var sessions = sessionsResult.IsSuccess && sessionsResult.Data != null
                ? sessionsResult.Data
                : Enumerable.Empty<SessionViewModel>();

            ViewBag.Sessions = new SelectList(sessions, "Id", "Description", sessionId);

            var bookingsResult = await _bookingService.GetBookingsForOngoingSessionAsync(sessionId);

            if (!bookingsResult.IsSuccess)
            {
                TempData["Error"] = "Failed to load ongoing session members.";
                return View(Enumerable.Empty<BookingViewModel>());
            }

            return View(bookingsResult.Data);
        }

        private async Task LoadDropdowns(int? selectedMemberId = null, int? selectedSessionId = null)
        {
            var membersResult = await _memberService.GetAllMembersAsync();

            var members = membersResult.IsSuccess && membersResult.Data != null
                ? membersResult.Data
                : Enumerable.Empty<MemberViewModel>();

            var sessionsResult = await _sessionService.GetUpcomingSessionsAsync();

            var sessions = sessionsResult.IsSuccess && sessionsResult.Data != null
                ? sessionsResult.Data
                : Enumerable.Empty<SessionViewModel>();

            ViewBag.Members = new SelectList(members, "Id", "Name", selectedMemberId);
            ViewBag.Sessions = new SelectList(sessions, "Id", "Description", selectedSessionId);
        }
    }
}