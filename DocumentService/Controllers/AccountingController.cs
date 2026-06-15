using Microsoft.AspNetCore.Mvc;
using DocumentService.Application.Common;
using DocumentService.Application.Requests;
using DocumentService.Core.Enums;


namespace DocumentService.Controllers
{

    [ApiController]
    [Route("api/accounting/requests")]

    public class AccountingController : Controller
    {

        private readonly RequestService _requestService;

        public AccountingController(RequestService requestService)
        {
            _requestService = requestService;
        }

        [HttpGet]
        public async Task<IActionResult> GetQueue([FromQuery] RequestStatus? status = null)
        {
            var result = await _requestService.GetAccountingQueueAsync(status);

            if (result.IsFailure)
            {
                return MapFailure(result);
            }

            return Ok(result.Value);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var result = await _requestService.GetByIdAsync(id);

            if (result.IsFailure)
            {
                return MapFailure(result);
            }

            return Ok(result.Value);
        }


        [HttpPatch("{id:guid}/status")]
        public async Task<IActionResult> ChangeStatus(
            [FromRoute] Guid id,
            [FromBody] ChangeRequestStatusCommand command
            )
        {
            command.RequestId = id;

            var result = await _requestService.ChangeStatusAsync(command);

            if (result.IsFailure)
            {
                return MapFailure(result);
            }

            return NoContent();
        }

        private IActionResult MapFailure(Result result)
        {
            return result.ErrorType switch
            {
                ErrorType.Validation => BadRequest(result.Error),
                ErrorType.NotFound => NotFound(result.Error),
                ErrorType.Conflict => Conflict(result.Error),
                ErrorType.InvalidOperation => UnprocessableEntity(result.Error),
                _ => BadRequest(result.Error)

            };
        }


    }
}
