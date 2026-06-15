using DocumentService.Core.Enums;

namespace DocumentService.Application.Requests
{
    public class CreateRequestCommand
    {
        public string EmployeeId {  get; set; } = string.Empty;
        public string EmployeeFullName { get; set; } = string.Empty;
        public CertificateType CertificateType { get; set; }
        public string? CustomCertificateName {  get; set; }
        public int CopiesCount {  get; set; }
        public string? Comment {  get; set; }
    }
}
