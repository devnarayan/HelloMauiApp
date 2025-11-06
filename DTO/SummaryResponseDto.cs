using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelloMauiApp.DTO
{
    public class SummaryResponseDto
    {
        public int FyiCount { get; set; }
        public int EsclateCount { get; set; }
        public string? AvgCloseTime { get; set; }
        public int TotalfeedbackCount { get; set; }
        public List<StatusItem>? StatusList { get; set; }
    }

    public class StatusItem
    {
        public int Count { get; set; }
        public int UnReadCount { get; set; }
        public string? Svg { get; set; }
        public int StatusId { get; set; }
        public string? StatusName { get; set; }
        public string? StatusColor { get; set; }
        public int Sequence { get; set; }
    }
}
