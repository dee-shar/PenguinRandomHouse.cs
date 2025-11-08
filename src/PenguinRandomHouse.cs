using System.Net.Http;

namespace PenguinRandomHouseApi
{
    public class PenguinRandomHouse
    {
        private readonly HttpClient httpClient;
        private readonly string apiUrl = "https://reststop.randomhouse.com";
        public PenguinRandomHouse()
        {
            httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(
                "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/142.0.0.0 Safari/537.36"
            );
        }

        public async Task<string> GetAuthors()
        {
            var response = await httpClient.GetAsync($"{apiUrl}/resources/authors");
            return await response.Content.ReadAsStringAsync();
        }

        public async Task<string> GetAuthor(int authorId)
        {
            var response = await httpClient.GetAsync($"{apiUrl}/resources/authors/{authorId}");
            return await response.Content.ReadAsStringAsync();
        }

        public async Task<string> GetWorks()
        {
            var response = await httpClient.GetAsync($"{apiUrl}/resources/works");
            return await response.Content.ReadAsStringAsync();
        }

        public async Task<string> GetWork(int workId)
        {
            var response = await httpClient.GetAsync($"{apiUrl}/resources/works/{workId}");
            return await response.Content.ReadAsStringAsync();
        }
        public async Task<string> GetTitles()
        {
            var response = await httpClient.GetAsync($"{apiUrl}/resources/titles");
            return await response.Content.ReadAsStringAsync();
        }
        public async Task<string> GetTitle(long Isbn)
        {
            var response = await httpClient.GetAsync($"{apiUrl}/resources/titles/{Isbn}");
            return await response.Content.ReadAsStringAsync();
        }
        public async Task<string> GetAuthorEvents()
        {
            var response = await httpClient.GetAsync($"{apiUrl}/resources/authorevents");
            return await response.Content.ReadAsStringAsync();
        }

        public async Task<string> GetAuthorEvent(int eventId)
        {
            var response = await httpClient.GetAsync($"{apiUrl}/resources/authors/{eventId}");
            return await response.Content.ReadAsStringAsync();
        }
    }
}
