using DocumentService.Application.Requests;
using DocumentService.Core.Enums;
using DocumentService.Core.Rules;

namespace DocumentService.Core.Entities
{
    public class CertificateRequest
    {
        public Guid Id { get; private set; }
        public string EmployeeId { get; private set; } = string.Empty;
        public string EmployeeFullName { get; private set; } = string.Empty;
        public CertificateType CertificateType { get; private set; }
        public string? CustomCertificateName { get; private set; }
        public int CopiesCount { get; private set; }
        public RequestStatus Status { get; private set; }
        public string? Comment { get; private set; }
        public DateTime CreateAt { get; private set; }
        public DateTime UpdateAt { get; private set; }
        public List<StatusChange> History { get; private set; } = [];
        
        private CertificateRequest()    // чтобы созлавать только через Create()
        {

        }

        public static CertificateRequest Create(
            string employeeId,
            string employeeFullName,
            CertificateType certificateType,
            string? customCertificateName,
            int copiesCount,
            string? comment)
        {
            if (string.IsNullOrWhiteSpace(employeeId))
            {
                throw new ArgumentException("Нужно указать Id сотрудника", nameof(employeeId));
            }

            if (string.IsNullOrWhiteSpace(employeeFullName))
            {
                throw new ArgumentException("Нужно указать полное имя сотрудника", nameof(employeeFullName));
            }

            if (copiesCount <= 0)
            {
                throw new ArgumentException("Укажите кол-во копий", nameof(copiesCount));
            }

            if (certificateType==CertificateType.Custom && string.IsNullOrWhiteSpace(customCertificateName))
            {
                throw new ArgumentException("Укажите название для пользовательского типа справки", nameof(CustomCertificateName));
            }

            var now = DateTime.UtcNow;

            return new CertificateRequest
            {
                Id = Guid.NewGuid(),
                EmployeeId = employeeId.Trim(),
                EmployeeFullName = employeeFullName.Trim(),
                CertificateType = certificateType,
                CustomCertificateName = string.IsNullOrWhiteSpace(customCertificateName) ? null : customCertificateName.Trim(),
                CopiesCount = copiesCount,
                Status = RequestStatus.New,
                Comment = string.IsNullOrWhiteSpace(comment) ? null : comment.Trim(),
                CreateAt = now,
                UpdateAt = now

            };

        }

        public void ChangeStatus(RequestStatus newStatus, string changeBy, string? comment)
        {
            if (string.IsNullOrWhiteSpace(changeBy))
            {
                throw new ArgumentException("Укажите пользователя, который изменил статус", nameof(changeBy));
            }

            if (!StatusChangePolicy.CanMove(Status, newStatus))
            {
                throw new InvalidOperationException($"Невозможно изменить статус с {Status} на {newStatus}");
            }

            var oldStatus = Status;
            var now = DateTime.UtcNow;

            Status = newStatus;
            UpdateAt = now;

            History.Add(new StatusChange
                {
                    From = oldStatus,
                    To = newStatus,
                    ChangeBy = changeBy.Trim(),
                    ChangeAt = now,
                    Comment = string.IsNullOrWhiteSpace(comment) ? null : comment.Trim()
                }
            );

        }

        public bool IsActive()
        {
            return Status is RequestStatus.New or RequestStatus.InProgress;
        }

        public static CertificateRequest Restore        //для восстановления заявки из json
            (
            Guid id, 
            string employeeId,
            string employeeFullName,
            CertificateType certificateType,
            string? customCertifcate,
            int copiesCount,
            RequestStatus status,
            string? comment,
            DateTime createAt,
            DateTime updateAt,
            List<StatusChange>? history)
        {
            return new CertificateRequest
            {
                Id = id,
                EmployeeId = employeeId,
                EmployeeFullName = employeeFullName,
                CertificateType = certificateType,
                CustomCertificateName = customCertifcate,
                CopiesCount = copiesCount,
                Status = status,
                Comment = comment,
                CreateAt = createAt,
                UpdateAt = updateAt,
                History = history ?? []
            };
        }

    }
}
