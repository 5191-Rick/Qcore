using QCore.QM.Common;

namespace QCore.QM.DTO.QueueReportByServiceServingTimeDto
{
    public class QueueReportByServicePointInput
    {
        public required DateOnly StartDate {  get; set; }
        public required DateOnly EndDate {  get; set; }
        public required List<Guid> ServicePointList {  get; set; }
    }

    public class QueueReportByServicePointDto
    {
        public void FillReport(QueueReportTypeEnum reportType,DateTime startingDate, DateTime endingDate, List<String> filteredServicePointList, List<QueueReportByServicePointInnerValue> data)
        {
            List = data;

            StartDate = startingDate;
            EndDate = endingDate;
            ReportType = (int)reportType;

            FilteredServicePoints = "All";
            if (filteredServicePointList != null && filteredServicePointList.Count > 0)
            {
                FilteredServicePoints = String.Join(", ", filteredServicePointList).Trim();
            }

            foreach(var servicePointCategory in data)
            {
                LessThanTenMinsTotalCount += servicePointCategory.LessThanTenMinsCount;
                TenToTwentyMinsTotalCount += servicePointCategory.TenToTwentyMinsCount;
                TwentyToThirtyMinsTotalCount += servicePointCategory.TwentyToThirtyMinsCount;
                ThirtyToFortyMinsTotalCount += servicePointCategory.ThirtyToFortyMinsCount;
                FortyToFiftyMinsTotalCount += servicePointCategory.FortyToFiftyMinsCount;
                FiftyToSixtyMinsTotalCount += servicePointCategory.FiftyToSixtyMinsCount;
                MoreThanSixtyMinsTotalCount += servicePointCategory.MoreThanSixtyMinsCount;

                TotalCount += servicePointCategory.Count;
            }

            LessThanTenMinsPercent = TotalCount != 0 ? Math.Round((double) LessThanTenMinsTotalCount/(double)TotalCount * 100, 2) : 0;
            TenToTwentyMinsPercent = TotalCount != 0 ? Math.Round((double) TenToTwentyMinsTotalCount/(double)TotalCount * 100, 2) : 0;
            TwentyToThirtyMinsPercent = TotalCount != 0 ? Math.Round((double) TwentyToThirtyMinsTotalCount/(double)TotalCount * 100, 2) : 0;
            ThirtyToFortyMinsPercent = TotalCount != 0 ? Math.Round((double) ThirtyToFortyMinsTotalCount/(double)TotalCount * 100, 2) : 0;
            FortyToFiftyMinsPercent = TotalCount != 0 ? Math.Round((double) FortyToFiftyMinsTotalCount/(double)TotalCount * 100, 2) : 0;
            FiftyToSixtyMinsPercent = TotalCount != 0 ? Math.Round((double) FiftyToSixtyMinsTotalCount/(double)TotalCount * 100, 2) : 0;
            MoreThanSixtyMinsPercent = TotalCount != 0 ? Math.Round((double) MoreThanSixtyMinsTotalCount/(double)TotalCount * 100, 2) : 0;
        }

        public List<QueueReportByServicePointInnerValue> List { get; set; } = null!;

        public int ReportType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public String FilteredServicePoints { get; set; } = null!;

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

    public class QueueReportByServicePointInnerValue
    {
        public string ServicePointName { get; set; } = null!;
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
