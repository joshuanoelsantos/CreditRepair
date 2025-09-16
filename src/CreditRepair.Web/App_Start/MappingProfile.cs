using AutoMapper;
using CreditRepair.Core.Dtos;
using CreditRepair.Core.Models;
using CreditRepair.Web.Dtos;

namespace CreditRepair.Web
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