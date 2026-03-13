using Domain.Enums;

namespace Domain.Enitites
{
    public class Role
    {
        public int RoleId { get; set; }
        public string Name { get; set; }
        public SystemRole Code { get; set; }
        public ICollection<User> users { get; set; }
    }
}
