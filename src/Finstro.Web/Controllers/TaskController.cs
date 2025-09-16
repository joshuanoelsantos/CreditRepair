using Finstro.Core.Dtos;
using Finstro.Core.Interfaces;
using System;
using System.Threading.Tasks;
using System.Web.Http;

namespace Finstro.Web.Controllers
{
    [RoutePrefix("api/task")]
    public class TaskController : ApiController
    {
        private readonly ITaskService _taskService;

        public TaskController(ITaskService taskRepository)
        {
            _taskService = taskRepository;
        }

        [HttpGet]
        public async Task<IHttpActionResult> Get()
        {
            return Ok(await _taskService.GetAll());
        }

        [HttpGet]
        [Route("{id:guid}")]
        public async Task<IHttpActionResult> Get(Guid id)
        {
            return Ok(await _taskService.GetTaskById(id));
        }

        [HttpPost]
        public async Task<IHttpActionResult> Create(CreateTaskDto item)
        {
            return Ok(await _taskService.CreateTask(item));
        }

        [HttpPut]
        [Route("{id:guid}")]
        public async Task<IHttpActionResult> Update(Guid id, UpdateTaskDto item)
        {
            return Ok(await _taskService.UpdateTask(id, item));
        }

        [HttpDelete]
        [Route("{id:guid}")]
        public async Task<IHttpActionResult> Delete(Guid id)
        {
            await _taskService.DeleteTask(id);
            return Ok();
        }

        [HttpGet]
        [Route("status/{status:int}")]
        public async Task<IHttpActionResult> GetFilteredTasks(int status)
        {
            return Ok(await _taskService.GetFilteredTasks(status));
        }
    }
}