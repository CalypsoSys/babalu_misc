using System;
using System.Net;
using System.Net.Http;
using System.Text;

namespace RegTest
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Guid x = new Guid();
                using var httpClient = new HttpClient();

                /*
                var jsonBody = JsonConvert.SerializeObject(license, new JsonSerializerSettings
                {
                    ContractResolver = new DefaultContractResolver
                    {
                        NamingStrategy = new CamelCaseNamingStrategy()
                    },
                    Formatting = Formatting.Indented
                });
                */

                var crmUrl = Environment.GetEnvironmentVariable("REGTEST_URL");
                if (string.IsNullOrWhiteSpace(crmUrl))
                {
                    Console.Error.WriteLine("Set REGTEST_URL to your own test endpoint.");
                    return;
                }
                using var request = new HttpRequestMessage
                {
                    RequestUri = new Uri(crmUrl),
                    Method = HttpMethod.Post,
                    //Content = new StringContent(jsonBody, Encoding.UTF8, "application/json"),
                };
                //request.Headers.TryAddWithoutValidation("Authorization", authCode);

                using var response = httpClient.Send(request);
                if (response.StatusCode != HttpStatusCode.NoContent)
                {

                    //var responseBody = response.Content.GetResponseBody();
                    response.EnsureSuccessStatusCode();

                }
            }
            catch (Exception ex)
            {
            }
        }
    }
}
