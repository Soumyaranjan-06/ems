using EmployeeManagement.Data;
using EmployeeManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Services
{
    public class CheckInOutService : ICheckInOutService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<CheckInOutService> _logger;

        public CheckInOutService(
            ApplicationDbContext context,
            ILogger<CheckInOutService> logger)
        {
            _context = context;
            _logger = logger;
        }

        // =========================
        // CHECK IN
        // =========================
        public async Task<CheckInOut?> CheckInAsync(int employeeId, string workLocation)
        {
            var today = DateTime.Today;

            if (DateTime.Today.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
                throw new InvalidOperationException("Check-in allowed only on weekdays.");

            if (workLocation != "In Office" && workLocation != "Work From Home")
                throw new ArgumentException("Invalid work location.");

            var hasActive = await _context.CheckInOuts
                .AnyAsync(x =>
                    x.EmployeeId == employeeId &&
                    x.Date == today &&
                    x.CheckOutTime == null);

            if (hasActive)
                throw new InvalidOperationException("Already checked in. Please check out first.");

            var checkIn = new CheckInOut
            {
                EmployeeId = employeeId,
                Date = today,
                CheckInTime = DateTime.UtcNow,
                WorkLocation = workLocation,
                CreatedAt = DateTime.UtcNow
            };

            _context.CheckInOuts.Add(checkIn);
            await _context.SaveChangesAsync();

            _ = UpdateWorkingStatusAsync(employeeId, today, workLocation);

            return checkIn;
        }

        // =========================
        // CHECK OUT
        // =========================
        public async Task<CheckInOut?> CheckOutAsync(int employeeId)
        {
            var today = DateTime.Today;

            var checkIn = await _context.CheckInOuts
                .FirstOrDefaultAsync(x =>
                    x.EmployeeId == employeeId &&
                    x.Date == today &&
                    x.CheckOutTime == null);

            if (checkIn == null)
                throw new InvalidOperationException("No active check-in found.");

            checkIn.CheckOutTime = DateTime.UtcNow;

            if (checkIn.CheckInTime.HasValue)
            {
                checkIn.TotalHours =
                    (decimal)(checkIn.CheckOutTime.Value - checkIn.CheckInTime.Value).TotalHours;
            }

            checkIn.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var hasActive = await _context.CheckInOuts
                .AnyAsync(x =>
                    x.EmployeeId == employeeId &&
                    x.Date == today &&
                    x.CheckOutTime == null);

            if (!hasActive)
                await UpdateCheckedOutStatusAsync(employeeId, today);

            return checkIn;
        }

        // =========================
        // TODAY CHECK-IN OUT
        // =========================
        public async Task<CheckInOut?> GetTodayCheckInOutAsync(int employeeId)
        {
            return await _context.CheckInOuts
                .AsNoTracking()
                .Where(x => x.EmployeeId == employeeId && x.Date == DateTime.Today)
                .OrderByDescending(x => x.CheckInTime)
                .FirstOrDefaultAsync();
        }

        // =========================
        // TODAY HISTORY
        // =========================
        public async Task<List<CheckInOut>> GetTodayAllCheckInsAsync(int employeeId)
        {
            return await _context.CheckInOuts
                .AsNoTracking()
                .Where(x => x.EmployeeId == employeeId && x.Date == DateTime.Today)
                .OrderBy(x => x.CheckInTime)
                .ToListAsync();
        }

        // =========================
        // TOTAL HOURS TODAY
        // =========================
        public async Task<decimal> GetTodayTotalHoursAsync(int employeeId)
        {
            return await _context.CheckInOuts
                .AsNoTracking()
                .Where(x => x.EmployeeId == employeeId && x.Date == DateTime.Today)
                .SumAsync(x => x.TotalHours ?? 0);
        }

        // =========================
        // HISTORY RANGE
        // =========================
        public async Task<List<CheckInOut>> GetEmployeeCheckInOutHistoryAsync(
            int employeeId,
            DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            var query = _context.CheckInOuts
                .AsNoTracking()
                .Where(x => x.EmployeeId == employeeId);

            if (fromDate.HasValue)
                query = query.Where(x => x.Date >= fromDate.Value.Date);

            if (toDate.HasValue)
                query = query.Where(x => x.Date <= toDate.Value.Date);

            return await query
                .OrderByDescending(x => x.Date)
                .ToListAsync();
        }

        // =========================
        // WORKING STATUS UPDATE
        // =========================
        private async Task UpdateWorkingStatusAsync(int employeeId, DateTime date, string location)
        {
            try
            {
                var status = await _context.WorkingStatuses
                    .FirstOrDefaultAsync(x => x.EmployeeId == employeeId && x.Date == date);

                if (status == null)
                {
                    _context.WorkingStatuses.Add(new WorkingStatus
                    {
                        EmployeeId = employeeId,
                        Date = date,
                        Status = location,
                        CreatedAt = DateTime.UtcNow
                    });
                }
                else
                {
                    status.Status = location;
                    status.UpdatedAt = DateTime.UtcNow;
                }

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Working status update failed");
            }
        }

        // =========================
        // CHECKED OUT STATUS
        // =========================
        private async Task UpdateCheckedOutStatusAsync(int employeeId, DateTime date)
        {
            try
            {
                var status = await _context.WorkingStatuses
                    .FirstOrDefaultAsync(x => x.EmployeeId == employeeId && x.Date == date);

                if (status == null)
                {
                    _context.WorkingStatuses.Add(new WorkingStatus
                    {
                        EmployeeId = employeeId,
                        Date = date,
                        Status = "Checked Out",
                        Remarks = "Completed all sessions",
                        CreatedAt = DateTime.UtcNow
                    });
                }
                else
                {
                    status.Status = "Checked Out";
                    status.Remarks = "Completed all sessions";
                    status.UpdatedAt = DateTime.UtcNow;
                }

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Checked-out status update failed");
            }
        }
    }
}