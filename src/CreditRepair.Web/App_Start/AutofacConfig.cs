using Autofac;
using Autofac.Integration.WebApi;
using AutoMapper;
using CreditRepair.Core;
using CreditRepair.Core.Interfaces;
using CreditRepair.Core.Models;
using CreditRepair.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Web.Http;

namespace CreditRepair.Web
{
    public class AutofacConfig
    {
        public static void RegisterDependencies()
        {
            var builder = new ContainerBuilder();

            // Register Web API controllers
            builder.RegisterApiControllers(Assembly.GetExecutingAssembly());

            // Register AutoMapper
            var mapperConfig = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<MappingProfile>();
            });
            builder.RegisterInstance(mapperConfig).As<IConfigurationProvider>().SingleInstance();
            builder.Register(c => new Mapper(c.Resolve<IConfigurationProvider>())).As<IMapper>().InstancePerLifetimeScope();


            // Register ITaskRepository implementation
            builder.RegisterType<TaskRepository>().As<ITaskRepository>().InstancePerLifetimeScope();
            //builder.RegisterType<InMemoryTaskRepository>().As<ITaskRepository>().SingleInstance();
            builder.RegisterType<TaskService>().As<ITaskService>().InstancePerLifetimeScope();

            var container = builder.Build();
            var resolver = new AutofacWebApiDependencyResolver(container);
            GlobalConfiguration.Configuration.DependencyResolver = resolver;
        }
    }

    public class InMemoryTaskRepository : ITaskRepository
    {
        private List<TaskItem> _tasks = new List<TaskItem>();
        public Task Create(TaskItem item)
        {
            // TODO: Implement database logic
            _tasks.Add(item);

            return Task.CompletedTask;
        }

        public async Task Delete(Guid id)
        {
            // TODO: Implement database logic
            var task = await GetById(id);
            _tasks.Remove(task);
        }

        public Task<List<TaskItem>> GetAll()
        {
            return Task.FromResult(_tasks);
        }

        public Task<TaskItem> GetById(Guid id)
        {
            // TODO: Implement database logic
            return Task.FromResult(_tasks.FirstOrDefault(x => x.Id == id));
        }

        public Task<List<TaskItem>> GetByStatus(Core.Enums.TaskStatus taskStatus)
        {
            // TODO: Implement database logic
            return Task.FromResult(_tasks.Where(x => x.Status == taskStatus).ToList());
        }

        public async Task Update(TaskItem item)
        {
            // TODO: Implement database logic
            var task = await GetById(item.Id);

            task.Title = item.Title;
            task.Description = item.Description;
            task.Status = item.Status;
        }
    }
}