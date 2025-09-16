using AutoMapper;
using Finstro.Core.Dtos;
using Finstro.Core.Models;
using Finstro.Web.Dtos;

namespace Finstro.Web
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateTaskDto, CreateTaskModel>();
            CreateMap<UpdateTaskDto, UpdateTaskModel>();
            CreateMap<TaskItem, TaskDto>();
        }
    }
}