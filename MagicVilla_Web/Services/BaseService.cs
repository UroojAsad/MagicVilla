using MagicVilla_Web.Models;
using MagicVilla_Web.Services.IServices;
using Newtonsoft.Json;
using System.Net;
using System.Text;
using MagicVilla_Utility;

namespace MagicVilla_Web.Services
{
    public class BaseService : IBaseService
    {
        public APIResponse responseModel { get; set; }
        public IHttpClientFactory httpClient { get; set; }

        public BaseService(IHttpClientFactory httpClient)
        {
            this.responseModel = new();
            this.httpClient = httpClient;
        }

        public async Task<T> SendAsync<T>(APIRequest apiRequest)
        {
            try
            {
                var client = httpClient.CreateClient("MagicAPI");
                HttpRequestMessage message = new HttpRequestMessage();
                message.Headers.Add("Accept", "application/json");
                message.RequestUri = new Uri(apiRequest.Url);

                // body add karo sirf POST / PUT ke liye
                if (apiRequest.Data != null &&
                    (apiRequest.ApiType == SD.ApiType.POST || apiRequest.ApiType == SD.ApiType.PUT))
                {
                    message.Content = new StringContent(
                        JsonConvert.SerializeObject(apiRequest.Data),
                        Encoding.UTF8, "application/json");
                }

                // method set karo
                switch (apiRequest.ApiType)
                {
                    case SD.ApiType.POST:
                        message.Method = HttpMethod.Post;
                        break;
                    case SD.ApiType.PUT:
                        message.Method = HttpMethod.Put;
                        break;
                    case SD.ApiType.DELETE:
                        message.Method = HttpMethod.Delete;
                        break;
                    default:
                        message.Method = HttpMethod.Get;
                        break;
                }

                var apiResponse = await client.SendAsync(message);

                // ✅ fix 1: handle 204 explicitly
                if (apiResponse.StatusCode == HttpStatusCode.NoContent)
                {
                    var dto = new APIResponse
                    {
                        StatusCode = HttpStatusCode.NoContent,
                        IsSuccess = true,
                        Result = null
                    };
                    var json = JsonConvert.SerializeObject(dto);
                    return JsonConvert.DeserializeObject<T>(json);
                }

                var apiContent = await apiResponse.Content.ReadAsStringAsync();

                // ✅ fix 2: agar content empty hai aur status success hai → error na banao
                if (string.IsNullOrWhiteSpace(apiContent))
                {
                    var emptyDto = new APIResponse
                    {
                        StatusCode = apiResponse.StatusCode,
                        IsSuccess = apiResponse.IsSuccessStatusCode,
                        ErrorMessages = apiResponse.IsSuccessStatusCode
                            ? null
                            : new List<string> { "No content returned from API." }
                    };
                    var resEmpty = JsonConvert.SerializeObject(emptyDto);
                    return JsonConvert.DeserializeObject<T>(resEmpty);
                }

                // --- Try to deserialize as APIResponse first ---
                APIResponse apiRespObj = null;
                try
                {
                    apiRespObj = JsonConvert.DeserializeObject<APIResponse>(apiContent);
                }
                catch
                {
                    apiRespObj = null;
                }

                if (apiRespObj != null)
                {
                    // Agar status 400/404 ho to success false set karo
                    if (apiResponse.StatusCode == HttpStatusCode.BadRequest ||
                        apiResponse.StatusCode == HttpStatusCode.NotFound)
                    {
                        apiRespObj.StatusCode = apiResponse.StatusCode;
                        apiRespObj.IsSuccess = false;

                        var badRes = JsonConvert.SerializeObject(apiRespObj);
                        return JsonConvert.DeserializeObject<T>(badRes);
                    }

                    var okRes = JsonConvert.SerializeObject(apiRespObj);
                    return JsonConvert.DeserializeObject<T>(okRes);
                }

                // --- Handle bool raw response ---
                var trimmed = apiContent.Trim().ToLowerInvariant();
                if (trimmed == "true" || trimmed == "false")
                {
                    var boolDto = new APIResponse
                    {
                        StatusCode = apiResponse.StatusCode,
                        IsSuccess = trimmed == "true",
                        Result = trimmed == "true"
                    };
                    var boolJson = JsonConvert.SerializeObject(boolDto);
                    return JsonConvert.DeserializeObject<T>(boolJson);
                }

                // --- Last fallback: try direct T ---
                try
                {
                    return JsonConvert.DeserializeObject<T>(apiContent);
                }
                catch (Exception ex)
                {
                    var dto = new APIResponse()
                    {
                        StatusCode = apiResponse.StatusCode,
                        IsSuccess = false,
                        ErrorMessages = new List<string> { "Failed to parse response: " + ex.Message }
                    };
                    var errJson = JsonConvert.SerializeObject(dto);
                    return JsonConvert.DeserializeObject<T>(errJson);
                }
            }
            catch (Exception e)
            {
                var dto = new APIResponse()
                {
                    ErrorMessages = new List<string> { e.Message },
                    IsSuccess = false
                };
                var json = JsonConvert.SerializeObject(dto);
                return JsonConvert.DeserializeObject<T>(json);
            }
        }
    }
}

