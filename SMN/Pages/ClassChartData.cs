namespace SMN.Pages
{
    public class ClassChartData
    {
        public int? ClassId { get; set; }
        public string ClassName { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public int StudentCount { get; set; }
        public decimal AverageScore { get; set; }
        public object[] ChartData { get; set; } = Array.Empty<object>();
    }
}

