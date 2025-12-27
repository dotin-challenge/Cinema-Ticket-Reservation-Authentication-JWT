using CinemaReservationSystem.Domain.Common;

namespace CinemaReservationSystem.Domain.Entities;

public class Scope : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ICollection<RoleScope> RoleScopes { get; set; } = new List<RoleScope>();
}

