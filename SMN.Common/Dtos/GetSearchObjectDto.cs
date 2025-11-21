namespace SMN.Common.Dtos
{
    public class GetSearchObjectDto<T>
    {
        public int totalRecord { get; set; }
        public List<T> Data { get; set; } = new List<T>();
    }
}

