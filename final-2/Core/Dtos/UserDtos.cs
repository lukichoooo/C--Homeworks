namespace Core.Dtos
{
    public record LoginRequest(
            string UserName,
            string Email,
            string Password
            );

    public record AuthResponse(
            string Token
            );

    public record RegisterRequest(
            string FirstName,
            string LastName,
            string UserName,
            string Email,
            DateTime BirthDate,
            decimal Salary,
            string Password
            );

    public record UserDetails(
            int Id,
            string FirstName,
            string LastName,
            string UserName,
            string Email,
            DateTime BirthDate,
            bool IsBlocked,
            decimal Salary
            );

    public record UserDto(
            int Id,
            string UserName,
            string Initials
            );

}
