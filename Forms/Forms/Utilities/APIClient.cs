namespace DesctopSheduleManager.Utilities
{
    public static class ApiClient
    {
        private static readonly HttpClient _client;

        static ApiClient()
        {
            _client = new HttpClient
            {
                BaseAddress = new Uri("http://localhost:5110/")
            };
        }

        public static HttpClient Instance => _client;
    }
}