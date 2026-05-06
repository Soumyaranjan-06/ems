using EmployeeManagement.Data;
using EmployeeManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Services
{
    public class WorkingStatusService : IWorkingStatusService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<WorkingStatusService> _logger;

        public WorkingStatusService(
            ApplicationDbContext context,
            ILogger<WorkingStatusService> logger)
        {
            _context = context;
            _logger = logger;
        }

        // =========================
        // GET ALL STATUS (OPTIMIZED)
        // =========================
        public async Task<List<WorkingStatusDto>> GetAllStatusesAsync()
        {
            return await GetStatusesByDateAsync(DateTime.Today);
        }

        // =========================
        // GET BY DATE (MAIN OPTIMIZED LOGIC)
        // =========================
        public async Task<List<WorkingStatusDto>> GetStatusesByDateAsync(DateTime date)
        {
            var targetDate = date.Date;

            var employees = await _context.Employees
                .AsNoTracking()
                .Include(e => e.Department)
                .ToListAsync();

            var employeeIds = employees.Select(e => e.Id).ToList();

            var leaves = await _context.LeaveApplications
                .AsNoTracking()
                .Where(l =>
                    employeeIds.Contains(l.EmployeeId) &&
                    l.FromDate.Date <= targetDate &&
                    l.ToDate.Date >= targetDate &&
                    (l.Status == "Approved" || l.Status == "Auto-Approved"))
                .ToListAsync();

            var leaveMap = leaves.ToDictionary(x => x.EmployeeId);

            var statuses = await _context.WorkingStatuses
                .AsNoTracking()
                .Where(s => employeeIds.Contains(s.EmployeeId) && s.Date.Date == targetDate)
                .ToListAsync();

            var statusMap = statuses.ToDictionary(x => x.EmployeeId);

            var checkIns = await _context.CheckInOuts
                .AsNoTracking()
                .Where(c => employeeIds.Contains(c.EmployeeId) && c.Date.Date == targetDate)
                .ToListAsync();

            var checkInMap = checkIns
                .GroupBy(x => x.EmployeeId)
                .ToDictionary(g => g.Key, g => g.ToList());

            var result = new List<WorkingStatusDto>();

            foreach (var emp in employees)
            {
                leaveMap.TryGetValue(emp.Id, out var leave);
                statusMap.TryGetValue(emp.Id, out var status);
                checkInMap.TryGetValue(emp.Id, out var empCheckIns);

                empCheckIns ??= new List<CheckInOut>();

                var hasActiveCheckIn = empCheckIns.Any(c => c.CheckOutTime == null);

                // PRIORITY: Leave > Status > CheckIn > Absent
                if (leave != null)
                {
                    result.Add(BuildDto(
                        emp,
                        "On Leave",
                        targetDate,
                        leave.Reason,
                        empCheckIns,
                        hasActiveCheckIn));
                    continue;
                }

                if (status != null)
                {
                    result.Add(BuildDto(
                        emp,
                        status.Status,
                        targetDate,
                        status.Remarks,
                        empCheckIns,
                        hasActiveCheckIn));
                    continue;
                }

                if (empCheckIns.Any())
                {
                    result.Add(BuildDto(
                        emp,
                        hasActiveCheckIn ? "In Office" : "Checked Out",
                        targetDate,
                        hasActiveCheckIn ? "Working" : "Completed",
                        empCheckIns,
                        hasActiveCheckIn));
                    continue;
                }

                result.Add(BuildDto(
                    emp,
                    "Absent",
                    targetDate,
                    "Not checked in",
                    empCheckIns,
                    false));
            }

            return result;
        }

        // =========================
        // GET SINGLE EMPLOYEE STATUS
        // =========================
        public async Task<WorkingStatusDto?> GetEmployeeStatusAsync(int employeeId, DateTime date)
        {
            var targetDate = date.Date;

            var employee = await _context.Employees
                .AsNoTracking()
                .Include(e => e.Department)
                .FirstOrDefaultAsync(e => e.Id == employeeId);

            if (employee == null)
                return null;

            var leave = await _context.LeaveApplications
                .AsNoTracking()
                .FirstOrDefaultAsync(l =>
                    l.EmployeeId == employeeId &&
                    l.FromDate.Date <= targetDate &&
                    l.ToDate.Date >= targetDate);

            var status = await _context.WorkingStatuses
                .AsNoTracking()
                .FirstOrDefaultAsync(s =>
                    s.EmployeeId == employeeId &&
                    s.Date.Date == targetDate);

            var checkIns = await _context.CheckInOuts
                .AsNoTracking()
                .Where(c => c.EmployeeId == employeeId && c.Date.Date == targetDate)
                .ToListAsync();

            var hasActive = checkIns.Any(x => x.CheckOutTime == null);

            return BuildDto(
                employee,
                leave != null ? "On Leave" :
                status?.Status ?? (checkIns.Any() ? "Present" : "Absent"),
                targetDate,
                leave?.Reason ?? status?.Remarks,
                checkIns,
                hasActive);
        }

        // =========================
        // CREATE STATUS
        // =========================
        public async Task<WorkingStatusDto> CreateStatusAsync(CreateWorkingStatusDto dto)
        {
            var employee = await _context.Employees
                .AsNoTracking()
                .Include(e => e.Department)
                .FirstOrDefaultAsync(e => e.Id == dto.EmployeeId);

            if (employee == null)
                throw new Exception("Employee not found");

            var exists = await _context.WorkingStatuses
                .AnyAsync(x => x.EmployeeId == dto.EmployeeId && x.Date.Date == dto.Date.Date);

            if (exists)
                throw new Exception("Status already exists");

            var status = new WorkingStatus
            {
                EmployeeId = dto.EmployeeId,
                Status = dto.Status,
                Date = dto.Date.Date,
                Remarks = dto.Remarks,
                CreatedAt = DateTime.UtcNow
            };

            _context.WorkingStatuses.Add(status);
            await _context.SaveChangesAsync();

            var checkIns = await _context.CheckInOuts
                .AsNoTracking()
                .Where(c => c.EmployeeId == dto.EmployeeId && c.Date.Date == dto.Date.Date)
                .ToListAsync();

            return BuildDto(employee, dto.Status, dto.Date, dto.Remarks, checkIns, false);
        }

        // =========================
        // UPDATE STATUS
        // =========================
        public async Task<WorkingStatusDto?> UpdateStatusAsync(int id, UpdateWorkingStatusDto dto)
        {
            var status = await _context.WorkingStatuses
                .Include(x => x.Employee)
                    .ThenInclude(e => e!.Department)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (status == null)
                return null;

            status.Status = dto.Status;
            status.Date = dto.Date.Date;
            status.Remarks = dto.Remarks;
            status.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var checkIns = await _context.CheckInOuts
                .AsNoTracking()
                .Where(c => c.EmployeeId == status.EmployeeId && c.Date.Date == dto.Date.Date)
                .ToListAsync();

            return BuildDto(
                status.Employee!,
                status.Status,
                status.Date,
                status.Remarks,
                checkIns,
                checkIns.Any(x => x.CheckOutTime == null));
        }

        // =========================
        // DELETE STATUS
        // =========================
        public async Task<bool> DeleteStatusAsync(int id)
        {
            var status = await _context.WorkingStatuses.FindAsync(id);

            if (status == null)
                return false;

            _context.WorkingStatuses.Remove(status);
            await _context.SaveChangesAsync();

            return true;
        }

        // =========================
        // COMMON DTO BUILDER
        // =========================
        private WorkingStatusDto BuildDto(
            Employee emp,
            string status,
            DateTime date,
            string? remarks,
            List<CheckInOut> checkIns,
            bool hasActive)
        {
            return new WorkingStatusDto
            {
                Id = 0,
                EmployeeId = emp.Id,
                EmployeeName = emp.Name,
                Status = status,
                Date = date,
                Remarks = remarks,
                ProfileImageUrl = emp.ProfileImageUrl,
                DepartmentName = emp.Department?.Name ?? "",
                FirstCheckInTime = checkIns.FirstOrDefault()?.CheckInTime,
                LastCheckOutTime = checkIns.LastOrDefault()?.CheckOutTime,
                TotalHours = checkIns.Sum(x => x.TotalHours ?? 0),
                CheckInCount = checkIns.Count,
                HasActiveCheckIn = hasActive
            };
        }
    }
}