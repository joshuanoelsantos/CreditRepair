using AutoMapper;
using CreditRepair.Core.Dtos;
using CreditRepair.Core.Interfaces;
using CreditRepair.Web.Dtos;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace CreditRepair.Web.Controllers
{
    [RoutePrefix("api/tasks")]
    public class TaskController : ApiController
    {
        private readonly ITaskService _taskService;
        private readonly IMapper _mapper;

        public TaskController(ITaskService taskRepository, IMapper mapper)
        {
            _taskService = taskRepository;
            _mapper = mapper;
        }

        [HttpGet]
        [Route("")]
        public async Task<IHttpActionResult> Get()
        {
            var tasks = await _taskService.GetAll();
            return Ok(_mapper.Map<List<TaskDto>>(tasks));
        }

        [HttpGet]
        [Route("{id:guid}")]
        public async Task<IHttpActionResult> Get(Guid id)
        {
            return Ok(await _taskService.GetTaskById(id));
        }

        [HttpPost]
        [Route("")]
        public async Task<IHttpActionResult> Create(CreateTaskDto item)
        {
            if (item == null)
                return BadRequest("Task data is required");

            var createTaskModel = _mapper.Map<CreateTaskModel>(item);
            return Ok(await _taskService.CreateTask(createTaskModel));
        }

        [HttpPut]
        [Route("{id:guid}")]
        public async Task<IHttpActionResult> Update(Guid id, UpdateTaskDto item)
        {
            if (item == null)
                return BadRequest("Task data is required");

            var updateTaskModel = _mapper.Map<UpdateTaskModel>(item);

            return Ok(await _taskService.UpdateTask(id, updateTaskModel));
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
            var tasks = await _taskService.GetFilteredTasks(status);
            return Ok(_mapper.Map<List<TaskDto>>(tasks));
        }
    }
}