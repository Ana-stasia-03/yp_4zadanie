namespace CleanPlanet.Domain.RBAC;

public class RbacService
{
    public bool CanAccessPartners(string role) => role is "Admin" or "Manager";
    public bool CanAccessOrders(string role) => role is "Admin" or "Manager";
    public bool CanAccessInventory(string role) => role is "Admin";
    public bool CanEditRatings(string role) => role is "Admin" or "Manager";
    public bool CanImport(string role) => role is "Admin";
    public bool CanViewReports(string role) => role is "Admin" or "Manager";
}
