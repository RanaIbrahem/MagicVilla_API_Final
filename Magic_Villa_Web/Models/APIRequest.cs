using static MagicVilla_Utility.SD;

namespace Magic_Villa_Web.Models
{
    public class APIRequest
    {
        public APiType ApiType { get; set; } = APiType.GET;
        public object Data { get; set; }
        public string Url { get; set; } = string.Empty;
    }
}
