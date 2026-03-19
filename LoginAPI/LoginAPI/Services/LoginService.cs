using LoginAPI.DTOs;
using System.Net.Http;
using System.Text;
using Newtonsoft.Json;
using System.Threading.Tasks;
using LoginAPI.Models;
using LoginAPI.Data;

namespace LoginAPI.Services
{
    public class LoginService : ILoginService
    {
        private readonly HttpClient _httpClient;
        private readonly ApplicationDbContext _context;

        public LoginService(HttpClient httpClient, ApplicationDbContext context)
        {
            _httpClient = httpClient;
            _context = context;
        }

        public async Task<UserLocation[]> LoginAsync(LoginRequestDto loginRequest)
        {
            var apiUrl = "https://ez-staging-api.azurewebsites.net/api/External_Api/POS_Api/Invoke";

            // Serialize request DTO to JSON
            var jsonContent = JsonConvert.SerializeObject(loginRequest);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(apiUrl, content);

            if (!response.IsSuccessStatusCode)
                return null;

            var apiResponse = await response.Content.ReadAsStringAsync();

            // Deserialize the User_Locations from API response
            var userLocations = JsonConvert.DeserializeObject<UserLocation[]>(apiResponse);

            // Save User_Locations to the database
            await _context.UserLocations.AddRangeAsync(userLocations);
            await _context.SaveChangesAsync();

            return userLocations;
        }
    }

    public interface ILoginService
    {
        Task<UserLocation[]> LoginAsync(LoginRequestDto loginRequest);
    }
}