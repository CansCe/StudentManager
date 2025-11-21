using System.Runtime.Serialization;

namespace SMN.Common.Dtos
{
    [DataContract]
    public class ResponseWrapper<T>
    {
        [DataMember(Order = 1)]
        public string Message { get; set; } = string.Empty;

        [DataMember(Order = 2)]
        public T? Data { get; set; }
        public ResponseWrapper() { }

        public ResponseWrapper(string message, T data)
        {
            Message = message;
            Data = data;
        }
    }
}

