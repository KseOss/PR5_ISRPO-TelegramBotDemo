using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

public static class ApiService
{
    public static async Task<string> Get(string url)
    {
        HttpClient client = new HttpClient();
        var response = await client.GetAsync(url);
        return await response.Content.ReadAsStringAsync();
    }

    public static async Task<string> Post<T>(T obj, string url)
    {
        try
        {
            HttpClient httpClient = new HttpClient();
            StringContent jsonContent = new StringContent(
                JsonConvert.SerializeObject(obj),
                Encoding.UTF8,
                "application/json"
            );
            HttpResponseMessage response = await httpClient.PostAsync(url, jsonContent);
            return await response.Content.ReadAsStringAsync();
        }
        catch
        {
            return "false";
        }
    }
}