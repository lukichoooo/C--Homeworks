using Core.Enums;

namespace Core.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string UserName { get; set; } = "";
        public string Email { get; set; } = "";
        public DateTime BirthDate { get; set; } = DateTime.UnixEpoch;
        public decimal Salary { get; set; } = 0;
        public RoleType Role { get; set; } = RoleType.User;
        public bool IsBlocked { get; set; } = false;
        public string Password { get; set; } = "";

        public List<Loan> Loans { get; } = [];
    }
}
