using MagicVilla_Web.Models;

namespace MagicVilla_Web.Services.IServices
{
    public interface IBaseService
    {
        APIResponse responseModel { get; set; }   // ✅ for holding last API response
        Task<T> SendAsync<T>(APIRequest apiRequest);  // ✅ generic method to send API requests
    }
}
