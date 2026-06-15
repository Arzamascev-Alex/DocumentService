using DocumentService.Core.Enums;

namespace DocumentService.Application.Requests
{
    public class ChangeRequestStatusCommand
    {
        public Guid RequestId {  get; set; }
        public RequestStatus NewStatus { get; set; }
        public string ChangeBy { get; set; } = string.Empty;
        public string? Comment { get; set; }

    }
}
