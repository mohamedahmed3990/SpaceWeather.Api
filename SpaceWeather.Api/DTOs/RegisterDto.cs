namespace SpaceWeather.Api.DTOs
{
    public record RegisterDto
        (string FirstName, string LastName, string Email, string Password, string Affiliation, string Phone, string Level, string Country);
}
