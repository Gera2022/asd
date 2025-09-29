using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace cs2
{
    public static class OffsetUpdater
    {
        private static readonly HttpClient client = new HttpClient();

        public static async Task<string> FetchOffsetsAsync(string url)
        {
            try
            {
                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();
                string responseBody = await response.Content.ReadAsStringAsync();
                return responseBody;
            }
            catch (HttpRequestException e)
            {
                Console.WriteLine("\nException Caught!");
                Console.WriteLine("Message :{0} ", e.Message);
                return null;
            }
        }
    }
}