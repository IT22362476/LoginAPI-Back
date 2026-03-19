namespace LoginAPI.DTOs
{
    public class LoginRequestDto
    {
        public string API_Action { get; set; }
        public string Device_Id { get; set; }
        public string Sync_Time { get; set; }
        public string Company_Code { get; set; }
        public ApiBodyDto API_Body { get; set; }
    }

    public class ApiBodyDto
    {
        public string Username { get; set; }
        public string Pw { get; set; }
    }
}