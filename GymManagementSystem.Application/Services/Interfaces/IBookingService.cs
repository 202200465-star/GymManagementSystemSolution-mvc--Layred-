using GymManagementSystem.Helpers;
using GymManagementSystem.ViewModels;

namespace GymManagementSystem.Services.Interfaces
{
    public interface IBookingService
    {
        Task<ServiceResult<IEnumerable<BookingViewModel>>> GetAllBookingsAsync();

        Task<ServiceResult<BookingViewModel>> GetBookingByIdAsync(int id);

        Task<ServiceResult> CreateBookingAsync(int memberId, int sessionId);

        Task<ServiceResult> CancelBookingAsync(int bookingId);

        Task<ServiceResult> MarkAttendanceAsync(int bookingId);

        Task<ServiceResult<IEnumerable<BookingViewModel>>> GetBookingsForUpcomingSessionAsync(int sessionId);

        Task<ServiceResult<IEnumerable<BookingViewModel>>> GetBookingsForOngoingSessionAsync(int sessionId);
    }
}