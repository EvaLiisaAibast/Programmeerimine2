using System.Threading.Tasks;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Features.LoyaltyPoints;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace KooliProjekt.WebAPI.Controllers
{
    public class LoyaltyPointsController : AdminApiBaseController
    {
        private readonly IMediator _mediator;

        public LoyaltyPointsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("get/{id}")]
        public async Task<IActionResult> Get(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            var query = new GetLoyaltyPointsQuery { Id = id };
            var result = await _mediator.Send(query);

            return Result(result);
        }

        [HttpGet("list")]
        public async Task<IActionResult> List([FromQuery] ListLoyaltyPointsQuery query)
        {
            var result = await _mediator.Send(query);

            return Result(result);
        }

        [HttpPost("save")]
        public async Task<IActionResult> Save([FromBody] LoyaltyPointsDto data)
        {
            var command = new SaveLoyaltyPointsCommand { Data = data };
            var result = await _mediator.Send(command);

            return Result(result);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            var command = new DeleteLoyaltyPointsCommand { Id = id };
            var result = await _mediator.Send(command);

            return Result(result);
        }
    }
}
