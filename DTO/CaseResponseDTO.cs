using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelloMauiApp.DTO
{
    public class CaseResponseDTO
    {
        public int TotalCount { get; set; }
        public List<CaseData>? Data { get; set; }
        public string? OrgSecondaryEmail { get; set; }
    }

    public class CaseData
    {
        public int CaseId { get; set; }
        public string? Title { get; set; }
        public string? Comment { get; set; }
        public string? Description { get; set; }
        public string? PcNumber { get; set; }
        public string? CaseNumber { get; set; }
        public int? CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public int LocationId { get; set; }
        public string? LocationAddress { get; set; }
        public string? LocationPhone { get; set; }
        public string? LocationEmail { get; set; }
        public int? AttatchmentCount { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public int StatusId { get; set; }
        public string? StatusName { get; set; }
        public string? StatusColor { get; set; }
        public int ResEmpId { get; set; }
        public string? ResEmpName { get; set; }
        public string? ResEmpTitle { get; set; }
        public bool IsRead { get; set; }
        public bool IsFYI { get; set; }
        public bool IsEscalated { get; set; }
        public bool AllowAction { get; set; }
        public bool AllowVoiceNote { get; set; }
        public string? ResEmpEmail { get; set; }
        public string? EmailFrom { get; set; }
        public string? EmailTo { get; set; }
        public string? EmailSubject { get; set; }
        public List<ActionItem>? Actions { get; set; }
        public List<object>? Attachments { get; set; }  // Adjust if you have attachment structure
        public object? GuestInfoData { get; set; }       // Adjust type if known
    }

    public class ActionItem
    {
        public int ActionId { get; set; }
        public string? ActionTitle { get; set; }
        public int Priority { get; set; }
        public bool Primary { get; set; }
        public string? ActionDescription { get; set; }
    }
}
