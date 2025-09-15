using Finstro.Core.Interfaces;
using System;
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
        public IHttpActionResult Get(Guid id)
        {
            return Ok(_taskService.GetTaskById(id));
        }

        [HttpGet]
        [Route("status/{status:int}")]
        public IHttpActionResult GetFilteredTasks(int status)
        {
            return Ok(_taskService.GetFilteredTasks(status));
        }
    }
}