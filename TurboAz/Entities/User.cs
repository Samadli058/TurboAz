using System.Collections.Generic;

namespace TurboAz.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public List<Car> Cars { get; set; } = new();
    }
}