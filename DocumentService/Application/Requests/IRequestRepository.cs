using DocumentService.Core.Entities;

namespace DocumentService.Application.Requests
{
    public interface IRequestRepository
    {
        Task<IReadOnlyList<CertificateRequest>> GetAllAsync();
        Task<CertificateRequest?> GetByIdAsync(Guid id);
        Task AddAsync(CertificateRequest request);
        Task UpdateAsync(CertificateRequest request);
    }
}
