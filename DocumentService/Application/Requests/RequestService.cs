using DocumentService.Core.Entities;
using DocumentService.Core.Enums;
using DocumentService.Application.Common;

namespace DocumentService.Application.Requests
{
    public class RequestService
    {
        private readonly IRequestRepository _repository;

        public RequestService(IRequestRepository repository)
        {
            _repository = repository;

        }

        public async Task<Result<Guid>> CreateAsync(CreateRequestCommand command)       //создание заявки
        {
            if (string.IsNullOrWhiteSpace(command.EmployeeId))
            {
                return Result<Guid>.Failure("Необходимо указать ИД сотрудника", ErrorType.Validation);
            }

            if (string.IsNullOrWhiteSpace(command.EmployeeFullName))
            {
                return Result<Guid>.Failure("Необходимо указать полное имя сотрудника", ErrorType.Validation);
            }

            if (command.CopiesCount <= 0)
            {
                return Result<Guid>.Failure("Необходимо указать кол-во копий больше нуля", ErrorType.Validation);
            }

            if (command.CertificateType ==CertificateType.Custom && string.IsNullOrWhiteSpace(command.CustomCertificateName))
            {
                return Result<Guid>.Failure("Необходимо указать название справки", ErrorType.Validation);
            }

            var existingRequest = await _repository.GetAllAsync();

            var hasActiveDuplicate = existingRequest.Any(x =>
                x.EmployeeId == command.EmployeeId.Trim() &&
                x.CertificateType == command.CertificateType &&
                x.IsActive()
                );

            if (hasActiveDuplicate)
            {
                return Result<Guid>.Failure("Активная заявка на справку такого типа уже создана", ErrorType.Conflict);
            }

            var request = CertificateRequest.Create(
                command.EmployeeId,
                command.EmployeeFullName,
                command.CertificateType,
                command.CustomCertificateName,
                command.CopiesCount,
                command.Comment
                );

            await _repository.AddAsync(request);

            return Result<Guid>.Succes(request.Id);

        }

        public async Task<Result<IReadOnlyList<RequestDto>>> GetMyRequestAsync(string employeeId)       //получение своих заявок
        {
            if (string.IsNullOrWhiteSpace(employeeId))
            {
                return Result<IReadOnlyList<RequestDto>>.Failure("Укажите ИД сотрудника", ErrorType.Validation);
            }

            var requests = await _repository.GetAllAsync();

            var result = requests.Where(x =>
            x.EmployeeId == employeeId.Trim())
            .OrderByDescending(x => x.CreateAt)
            .Select(RequestDto.FromEntity)
            .ToList();

            return Result<IReadOnlyList<RequestDto>>.Succes(result);

        }

        public async Task<Result<IReadOnlyList<RequestDto>>> GetAccountingQueueAsync(RequestStatus? status = null)      //список всех заявок для бухгалтера
        {
            var requests = await _repository.GetAllAsync();

            if (status.HasValue)
            {
                requests = requests.Where(x => x.Status == status.Value).ToList();

            }

            var result = requests.OrderByDescending(x => x.CreateAt).Select(RequestDto.FromEntity).ToList();

            return Result<IReadOnlyList<RequestDto>>.Succes(result);
        }

        public async Task<Result<RequestDto>> GetByIdAsync(Guid id)     //возвращает заявку по ИД
        {
            var request = await _repository.GetByIdAsync(id);

            if(request is null)
            {
                return Result<RequestDto>.Failure("Заявка не найдена", ErrorType.NotFound);
            }

            return Result<RequestDto>.Succes(RequestDto.FromEntity(request));

        }

        public async Task<Result> ChangeStatusAsync(ChangeRequestStatusCommand command)     // меняет статус заявки
        {
            if(command.RequestId == Guid.Empty)
            {
                return Result.Failure("Укажте ИД заявки", ErrorType.Validation);
            }

            if (string.IsNullOrWhiteSpace(command.ChangeBy))
            {
                return Result.Failure("Укажите, кто изменил статус заявки", ErrorType.Validation);
            }

            var request = await _repository.GetByIdAsync(command.RequestId);

            if(request is null)
            {
                return Result.Failure("Заявка не найдена", ErrorType.NotFound);
            }

            try
            {
                request.ChangeStatus(command.NewStatus, command.ChangeBy, command.Comment);
            }
            catch (InvalidOperationException ex)
            {
                return Result.Failure(ex.Message, ErrorType.InvalidOperation);
            }
            catch(ArgumentException ex)
            {
                return Result.Failure(ex.Message, ErrorType.Validation);
            }

            await _repository.UpdateAsync(request);

            return Result.Succes();

        }


    }
}
