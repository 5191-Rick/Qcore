using QCore.QM.Common;

namespace QCore.QM.DTO.QueueReportByServiceServingTimeDto
{
    public class QueueReportByUserInput
    {
        public required DateOnly StartDate {  get; set; }
        public required DateOnly EndDate {  get; set; }
        public required List<Guid> UserList {  get; set; }
    }

    public class QueueReportByUserDto
    {
        public void FillReport(QueueReportTypeEnum reportType, DateTime startingDate, DateTime endingDate, List<String> filteredUserList, List<QueueReportByUserInnerValue> data)
        {
            List = data;

            StartDate = startingDate;
            EndDate = endingDate;
            ReportType = (int)reportType;

            FilteredUsers = "All";
            if (filteredUserList != null && filteredUserList.Count > 0)
            {
                FilteredUsers = String.Join(", ", filteredUserList).Trim();
            }

            foreach(var userCategory in data)
            {
                LessThanTenMinsTotalCount += userCategory.LessThanTenMinsCount;
                TenToTwentyMinsTotalCount += userCategory.TenToTwentyMinsCount;
                TwentyToThirtyMinsTotalCount += userCategory.TwentyToThirtyMinsCount;
                ThirtyToFortyMinsTotalCount += userCategory.ThirtyToFortyMinsCount;
                FortyToFiftyMinsTotalCount += userCategory.FortyToFiftyMinsCount;
                FiftyToSixtyMinsTotalCount += userCategory.FiftyToSixtyMinsCount;
                MoreThanSixtyMinsTotalCount += userCategory.MoreThanSixtyMinsCount;

                TotalCount += userCategory.Count;
            }

            LessThanTenMinsPercent = TotalCount != 0 ? Math.Round((double) LessThanTenMinsTotalCount/(double)TotalCount * 100, 2) : 0;
            TenToTwentyMinsPercent = TotalCount != 0 ? Math.Round((double) TenToTwentyMinsTotalCount/(double)TotalCount * 100, 2) : 0;
            TwentyToThirtyMinsPercent = TotalCount != 0 ? Math.Round((double) TwentyToThirtyMinsTotalCount/(double)TotalCount * 100, 2) : 0;
            ThirtyToFortyMinsPercent = TotalCount != 0 ? Math.Round((double) ThirtyToFortyMinsTotalCount/(double)TotalCount * 100, 2) : 0;
            FortyToFiftyMinsPercent = TotalCount != 0 ? Math.Round((double) FortyToFiftyMinsTotalCount/(double)TotalCount * 100, 2) : 0;
            FiftyToSixtyMinsPercent = TotalCount != 0 ? Math.Round((double) FiftyToSixtyMinsTotalCount/(double)TotalCount * 100, 2) : 0;
            MoreThanSixtyMinsPercent = TotalCount != 0 ? Math.Round((double) MoreThanSixtyMinsTotalCount/(double)TotalCount * 100, 2) : 0;
        }

        public List<QueueReportByUserInnerValue> List { get; set; } = null!;

        public int ReportType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public String FilteredUsers { get; set; } = null!;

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

    public class QueueReportByUserInnerValue
    {
        public string UserName { get; set; } = null!;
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
