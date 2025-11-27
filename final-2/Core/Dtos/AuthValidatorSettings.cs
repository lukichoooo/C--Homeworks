namespace Core.Dtos
{
    public class AuthValidatorSettings
    {
        public required int MinPasswordLength { get; set; }
        public required int MaxPasswordLength { get; set; }
        public required int MinUsernameLength { get; set; }
        public required int MaxUsernameLength { get; set; }
    }
}
