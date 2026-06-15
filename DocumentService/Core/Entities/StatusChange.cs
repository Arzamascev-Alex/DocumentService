using DocumentService.Application.Requests;
using DocumentService.Core.Enums;
using System.Globalization;

namespace DocumentService.Core.Entities
{
    public class StatusChange
    {
        public RequestStatus From { get; set; }
        public RequestStatus To { get; set; } 
        public string ChangeBy { get; set; } = string.Empty;
        public DateTime ChangeAt { get; set; }
        public string? Comment { get; set; }

    }
}
