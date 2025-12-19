using QCore.QM.Common;

namespace QCore.QM.DTO.QueueReportByServiceServingTimeDto
{
    public class QueueReportByServiceInput
    {
        public required DateOnly StartDate {  get; set; }
        public required DateOnly EndDate {  get; set; }
        public required List<Guid> ServiceList {  get; set; }
    }

    public class QueueReportByServiceDto
    {
        public void FillReport(QueueReportTypeEnum reportType, DateTime startingDate, DateTime endingDate, List<String> filteredServiceList, List<QueueReportByServiceInnerValue> data)
        {
            List = data;

            ReportType = (int)reportType;
            StartDate = startingDate;
            EndDate = endingDate;

            FilteredServices = "All";
            if (filteredServiceList != null && filteredServiceList.Count > 0)
            {
                FilteredServices = String.Join(", ", filteredServiceList).Trim();
            }

            foreach(var serviceCategory in data)
            {
                LessThanTenMinsTotalCount += serviceCategory.LessThanTenMinsCount;
                TenToTwentyMinsTotalCount += serviceCategory.TenToTwentyMinsCount;
                TwentyToThirtyMinsTotalCount += serviceCategory.TwentyToThirtyMinsCount;
                ThirtyToFortyMinsTotalCount += serviceCategory.ThirtyToFortyMinsCount;
                FortyToFiftyMinsTotalCount += serviceCategory.FortyToFiftyMinsCount;
                FiftyToSixtyMinsTotalCount += serviceCategory.FiftyToSixtyMinsCount;
                MoreThanSixtyMinsTotalCount += serviceCategory.MoreThanSixtyMinsCount;

                TotalCount += serviceCategory.Count;
            }

            LessThanTenMinsPercent = TotalCount != 0 ? Math.Round((double) LessThanTenMinsTotalCount/(double)TotalCount * 100, 2) : 0;
            TenToTwentyMinsPercent = TotalCount != 0 ? Math.Round((double) TenToTwentyMinsTotalCount/(double)TotalCount * 100, 2) : 0;
            TwentyToThirtyMinsPercent = TotalCount != 0 ? Math.Round((double) TwentyToThirtyMinsTotalCount/(double)TotalCount * 100, 2) : 0;
            ThirtyToFortyMinsPercent = TotalCount != 0 ? Math.Round((double) ThirtyToFortyMinsTotalCount/(double)TotalCount * 100, 2) : 0;
            FortyToFiftyMinsPercent = TotalCount != 0 ? Math.Round((double) FortyToFiftyMinsTotalCount/(double)TotalCount * 100, 2) : 0;
            FiftyToSixtyMinsPercent = TotalCount != 0 ? Math.Round((double) FiftyToSixtyMinsTotalCount/(double)TotalCount * 100, 2) : 0;
            MoreThanSixtyMinsPercent = TotalCount != 0 ? Math.Round((double) MoreThanSixtyMinsTotalCount/(double)TotalCount * 100, 2) : 0;
        }

        public List<QueueReportByServiceInnerValue> List { get; set; } = null!;

        public int ReportType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public String FilteredServices { get; set; } = null!;

        public double LessThanTenMinsPercent { get; set; }
        public double TenToTwentyMinsPercent { get; set; }
        public double TwentyToThirtyMinsPercent { get; set; }
        public double ThirtyToFortyMinsPercent { get; set; }
        public double FortyToFiftyMinsPercent { get; set; }
        public double FiftyToSixtyMinsPercent { get; set; }
        public double MoreThanSixtyMinsPercent { get; set; }
        public int LessThanTenMinsTotalCount { get; set; }
        public int TenToTwentyMinsTotalCount { get; set; }
        public int TwentyToThirtyMinsTotalCount { get; set; }
        public int ThirtyToFortyMinsTotalCount { get; set; }
        public int FortyToFiftyMinsTotalCount { get; set; }
        public int FiftyToSixtyMinsTotalCount { get; set; }
        public int MoreThanSixtyMinsTotalCount { get; set; }
        public int TotalCount { get; set; }
    }

    public class QueueReportByServiceInnerValue
    {
        public string ServiceName { get; set; } = null!;
        public int LessThanTenMinsCount { get; set; }
        public int TenToTwentyMinsCount { get; set; }
        public int TwentyToThirtyMinsCount { get; set; }
        public int ThirtyToFortyMinsCount { get; set; }
        public int FortyToFiftyMinsCount { get; set; }
        public int FiftyToSixtyMinsCount { get; set; }
        public int MoreThanSixtyMinsCount { get; set; }
        public int Count { get; set; }
        public int MinTime {  get; set; }
        public int AvgTime {  get; set; }
        public int MaxTime {  get; set; }
    }
}
