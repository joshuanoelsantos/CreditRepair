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
        [Route("{id:guid}")]
        public async Task<IHttpActionResult> Get(Guid id)
        {
            return Ok(await _taskService.GetTaskById(id));
        }

        [HttpGet]
        [Route("status/{status:int}")]
        public async Task<IHttpActionResult> GetFilteredTasks(int status)
        {
            return Ok(await _taskService.GetFilteredTasks(status));
        }
    }
}