namespace Base.API.DTOs
{
    /// <summary>
    /// A single role, as returned by GET api/Roles/list.
    /// </summary>
    public class RoleDTO
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }
}
