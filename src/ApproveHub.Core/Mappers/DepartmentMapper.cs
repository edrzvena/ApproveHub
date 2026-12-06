using ApproveHub.Core.Dtos;
using ApproveHub.Core.Entities;

namespace ApproveHub.Core.Mappers;

public static class DepartmentMapper
{
    public static DepartmentDto ToDto(this Department department) =>
        new(department.Id, department.Name, department.IsActive);
}