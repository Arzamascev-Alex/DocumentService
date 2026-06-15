using DocumentService.Core.Entities;
using DocumentService.Core.Enums;
using System.Diagnostics.Contracts;

namespace DocumentService.Application.Requests
{
    public class RequestDto
    {
        public Guid Id { get; set; }
        public string EmployeeId { get; set; } = string.Empty;
        public string EmployeeFullName { get; set; } = string.Empty;
        public CertificateType CertifcateType { get; set; }
        public string? CustomCertificateName { get; set; }
        public int CopiesCount { get; set; }
        public RequestStatus Status { get; set; }
        public string? Commet { get; set; }
        public DateTime? CreateAt { get; set; }
        public DateTime UpdateAt { get; set; }
        public List<StatusChangeDto> History { get; set; } = [];

        public static RequestDto FromEntity(CertificateRequest request)
        {
            return new RequestDto
            {
                Id = request.Id,
                EmployeeId = request.EmployeeId,
                EmployeeFullName = request.EmployeeFullName,
                CertifcateType = request.CertificateType,
                CustomCertificateName = request.CustomCertificateName,
                CopiesCount = request.CopiesCount,
                Status = request.Status,
                Commet = request.Comment,
                CreateAt = request.CreateAt,
                UpdateAt = request.UpdateAt,
                History = request.History.Select(x => new StatusChangeDto
                {
                    From = x.From,
                    To = x.To,
                    ChangeBy = x.ChangeBy,
                    ChangeAt = x.ChangeAt,
                    Comment = x.Comment
                })
                .ToList()

            };

        }

        public class StatusChangeDto
        {
            public RequestStatus From { get; set; }
            public RequestStatus To { get; set; }
            public string ChangeBy { get; set; } = string.Empty;
            public DateTime ChangeAt { get; set; }
            public string? Comment {  get; set; }
        }
    }
}
