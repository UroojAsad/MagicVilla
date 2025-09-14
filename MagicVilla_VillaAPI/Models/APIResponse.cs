using System.Net;

namespace MagicVilla_VillaAPI.Models
{
    public class APIResponse
    {
        public HttpStatusCode StatusCode { get; set; }
        //public bool Success { get; set; } = true;
        public List<string> ErrorMessages { get; set; }
        public object Result { get; set; }
        public bool IsSuccess { get; internal set; }
    }
}
