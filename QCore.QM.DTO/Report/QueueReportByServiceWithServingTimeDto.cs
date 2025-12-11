namespace QCore.QM.DTO.QueueReportByServiceServingTimeDto
{
    public class QueueReportByServiceWithServingTimeDto
    {
        public List<QueueReportByServiceWithServingTimeInnerValue> List { get; set; } = null!;

        public double LessThanTenMinsPercent { get; set; }
        public double TenToTwentyMinsPercent { get; set; }
        public double TwentyToThirtyMinsPercent { get; set; }
        public double ThirtyToFortyMinsPercent { get; set; }
        public double FortyToFiftyMinsPercent { get; set; }
        public double FiftyToSixtyMinsPercent { get; set; }
        public double MoreThanSixtyMinsPercent { get; set; }
    }

    public class QueueReportByServiceWithServingTimeInnerValue
    {
        public string ServiceName { get; set; } = null!;
        public int LessThanTenMinsCount { get; set; }
        public int TenToTwentyMinsCount { get; set; }
        public int TwentyToThirtyMinsCount { get; set; }
        public int ThirtyToFortyMinsCount { get; set; }
        public int FortyToFiftyMinsCount { get; set; }
        public int FiftyToSixtyMinsCount { get; set; }
        public int MoreThanSixtyMinsCount { get; set; }
        public int TotalCount { get; set; }
        public int MinTime {  get; set; }
        public int AvgTime {  get; set; }
        public int MaxTime {  get; set; }
    }
}
