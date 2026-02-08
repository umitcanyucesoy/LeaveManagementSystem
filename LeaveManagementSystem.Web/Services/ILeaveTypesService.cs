using LeaveManagementSystem.Web.Models.LeaveTypes;

namespace LeaveManagementSystem.Web.Services;

public interface ILeaveTypesService
{
    public Task<List<LeaveTypeReadOnlyVM>> GetAll();
    public Task<T?> Get<T>(int id) where T : class;
    public Task Remove(int id);
    public Task Edit(LeaveTypeEditVM leaveType);
    public Task Create(LeaveTypeCreateVM leaveType);
    public Task<bool> CheckIfLeaveTypeNameExists(string name);
    public Task<bool> CheckIfLeaveTypeNameExists(LeaveTypeEditVM leaveTypeEdit);
    public bool LeaveTypeExists(int id);
}