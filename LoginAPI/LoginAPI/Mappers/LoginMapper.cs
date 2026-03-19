using LoginAPI.DTOs;
using LoginAPI.Models;


namespace LoginAPI.Mappers
{
    public static class LoginMapper
    {
        public static UserLocation MapToUserLocation(UserLocationDto dto)
        {
            return new UserLocation
            {
                Location_Code = dto.Location_Code,
                Location_Name = dto.Location_Name
            };
        }
    }
}