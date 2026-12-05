namespace ApproveHub.Core.Constants;

public static class RoleNames
{
    public const string Employee = "Employee";
    public const string Manager = "Manager";
    public const string HR = "HR";
    public const string Finance = "Finance";
    public const string Admin = "Admin";

    public static readonly IReadOnlyList<string> All = [Employee, Manager, HR, Finance, Admin];
}