using EmployeeManagement.Models;

namespace EmployeeManagement.Services
{
    public interface ICheckInOutService
    {
        Task<CheckInOut?> CheckInAsync(int employeeId, string workLocation);
        Task<CheckInOut?> CheckOutAsync(int employeeId);
        Task<CheckInOut?> GetTodayCheckInOutAsync(int employeeId);
        Task<List<CheckInOut>> GetTodayAllCheckInsAsync(int employeeId);
        Task<decimal> GetTodayTotalHoursAsync(int employeeId);
        Task<List<CheckInOut>> GetEmployeeCheckInOutHistoryAsync(int employeeId, DateTime? fromDate = null, DateTime? toDate = null);
    }
}
