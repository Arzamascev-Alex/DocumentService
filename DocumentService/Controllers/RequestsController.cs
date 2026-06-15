using Microsoft.AspNetCore.Mvc;
using DocumentService.Application.Requests;
using DocumentService.Application.Common;


namespace DocumentService.Controllers
{
    [ApiController]
    [Route("api/requests")]


    public class RequestsController : Controller
    {
        public readonly RequestService _requestService;
        
        public RequestsController(RequestService requestService)
        {
            _requestService = requestService;
        }


        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateRequestCommand command)
        {
            var result = await _requestService.CreateAsync(command);

            if (result.IsFailure)
            {
                return MapFailure(result);
            }

            return Created(
                $"/api/accounting/requests/{result.Value}",
            new
            {
                requestId = result.Value
            });

        }

        [HttpGet("My")]
        public async Task<IActionResult> GetMyRequest([FromQuery] string employeeId)
        {
            var result = await _requestService.GetMyRequestAsync(employeeId);

            if (result.IsFailure)
            {
                return MapFailure(result);

            }

            return Ok(result.Value);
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
