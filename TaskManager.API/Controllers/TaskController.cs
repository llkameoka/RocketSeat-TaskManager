using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.UseCases.Task.Delete;
using TaskManager.Application.UseCases.Task.GetAll;
using TaskManager.Application.UseCases.Task.GetById;
using TaskManager.Application.UseCases.Task.Register;
using TaskManager.Communication.Requests;
using TaskManager.Communication.Responses;

namespace TaskManager.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        [HttpPost]
        [ProducesResponseType(typeof(ResponseTaskJson), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult Create([FromBody] RequestTaskJson request)
        {
            var response = new RegisterTaskUseCase().Execute(request);
            return Created(string.Empty, response);
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ResponseErrorsJson), StatusCodes.Status400BadRequest)]
        [Route("{id}")]
        public IActionResult Update([FromRoute] int id, [FromBody] RequestTaskJson request) 
        { 
            return NoContent();
        }

        [HttpGet]
        [ProducesResponseType(typeof(ResponseAllTaskJson),StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]

        public IActionResult GetAll() 
        {
            var response = new GetAllTaskUseCase().Execute();
            if (response.Tasks.Any())
            {
                return Ok(response);
            }
            return NoContent();
        }

        [HttpGet]
        [ProducesResponseType(typeof(ResponseTaskJson), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ResponseErrorsJson), StatusCodes.Status404NotFound)]
        [Route("{id}")]

        public IActionResult Get([FromRoute] int id)
        {
            var response = new GetByIdTaskUseCase().Execute(id);
            return Ok(response);
        }

        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ResponseErrorsJson), StatusCodes.Status400BadRequest)]
        [Route("{id}")]

        public IActionResult Delete(int id) 
        {
            var useCase = new DeleteByIdUsesCase();
            useCase.Execute(id);
            return NoContent();
        }

    }
}
