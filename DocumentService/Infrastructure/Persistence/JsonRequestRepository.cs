using System.Text.Json;
using System.Text.Json.Serialization;
using DocumentService.Application.Requests;
using DocumentService.Core.Entities;
using DocumentService.Core.Enums;
using System.Text.Encodings.Web;

namespace DocumentService.Infrastructure.Persistence
{
    public class JsonRequestRepository : IRequestRepository
    {
        private static readonly SemaphoreSlim FileLock = new(1, 1);

        private static readonly JsonSerializerOptions JsonOption = new(JsonSerializerDefaults.Web)
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,  //  для Ру-символов
            Converters =
            {
                new JsonStringEnumConverter()
            }
        };

        private readonly string _filePath;

        public JsonRequestRepository() 
        {
            _filePath = Path.Combine(Directory.GetCurrentDirectory(), "Infrastructure", "Persistence", "request.json");
        }




        private async Task EnsureFileExistsAsync()
        {
            var directory = Path.GetDirectoryName(_filePath);

            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            if (!File.Exists(_filePath))
            {
                await File.WriteAllTextAsync(_filePath, "[]");
            }
        }

        private async Task<List<CertificateRequestData>> ReadAllInternalAsync()
        {
            await EnsureFileExistsAsync();

            var json = await File.ReadAllTextAsync(_filePath);

            if (string.IsNullOrWhiteSpace(json))
                return [];

            return JsonSerializer.Deserialize<List<CertificateRequestData>>(json, JsonOption) ?? [];
        }

        private async Task WriteAllInternalAsync(List<CertificateRequestData> data)
        {
            await EnsureFileExistsAsync();

            var json = JsonSerializer.Serialize(data, JsonOption);

            await File.WriteAllTextAsync(_filePath, json);
        }

        public async Task<IReadOnlyList<CertificateRequest>> GetAllAsync()
        {
            await FileLock.WaitAsync();

            try
            {
                var data = await ReadAllInternalAsync();

                return data.Select(x => x.ToEntity()).ToList();
            }
            finally
            {
                FileLock.Release();
            }

        }

        public async Task<CertificateRequest?> GetByIdAsync(Guid id)
        {
            await FileLock.WaitAsync();

            try
            {
                var data = await ReadAllInternalAsync();

                var requestData = data.FirstOrDefault(x => x.Id == id);

                return requestData?.ToEntity();

            }
            finally
            {
                FileLock.Release();
            }
        }

        public async Task AddAsync(CertificateRequest request)
        {
            await FileLock.WaitAsync();

            try
            {
                var data = await ReadAllInternalAsync();

                var alreadyExists = data.Any(x => x.Id == request.Id);

                if (alreadyExists)
                    throw new InvalidOperationException("Такая заявка уже существует");

                data.Add(CertificateRequestData.FromEntity(request));

                await WriteAllInternalAsync(data);
            }
            finally
            {
                FileLock.Release();
            }
        }

        public async Task UpdateAsync(CertificateRequest request)
        {
            await FileLock.WaitAsync();

            try
            {
                var data = await ReadAllInternalAsync();

                var index = data.FindIndex(x => x.Id == request.Id);

                if (index == -1)
                {
                    data.Add(CertificateRequestData.FromEntity(request));

                }
                else
                {
                    data[index] = CertificateRequestData.FromEntity(request);
                }

                await WriteAllInternalAsync(data);

            }
            finally
            {
                FileLock.Release();
            }
        }


        private class CertificateRequestData
        {
            public Guid Id { get; set; }
            public string EmployeeId { get; set; } = string.Empty;
            public string EmployeeFullName { get; set; } = string.Empty;
            public CertificateType CertificateType { get; set; }
            public string? CustomCertificateName { get; set; }
            public int CopiesCount { get; set; }
            public RequestStatus Status { get; set; }
            public string? Comment { get; set; }
            public DateTime CreateAt { get; set; }
            public DateTime UpdateAt { get; set; }
            public List<StatusChange> History { get; set; } = [];


            public CertificateRequest ToEntity()
            {
                return CertificateRequest.Restore(
                    Id,
                    EmployeeId,
                    EmployeeFullName,
                    CertificateType,
                    CustomCertificateName,
                    CopiesCount,
                    Status,
                    Comment,
                    CreateAt,
                    UpdateAt,
                    History
                    );
            }

            public static CertificateRequestData FromEntity(CertificateRequest request)
            {
                return new CertificateRequestData
                {
                    Id = request.Id,
                    EmployeeId = request.EmployeeId,
                    EmployeeFullName = request.EmployeeFullName,
                    CertificateType = request.CertificateType,
                    CustomCertificateName = request.CustomCertificateName,
                    CopiesCount = request.CopiesCount,
                    Status = request.Status,
                    Comment = request.Comment,
                    CreateAt = request.CreateAt,
                    UpdateAt = request.UpdateAt,
                    History = request.History
                };
            }

        }

    }

    

}
