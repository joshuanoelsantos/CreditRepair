using Autofac;
using Autofac.Integration.WebApi;
using Finstro.Core;
using Finstro.Core.Interfaces;
using Finstro.Core.Models;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using System.Web.Http;

namespace Finstro.Web
{
    public class AutofacConfig
    {
        public static void RegisterDependencies()
        {
            var builder = new ContainerBuilder();

            // Register Web API controllers
            builder.RegisterApiControllers(Assembly.GetExecutingAssembly());

            // Register ITaskRepository implementation
            builder.RegisterType<TaskRepository>().As<ITaskRepository>().InstancePerLifetimeScope();
            builder.RegisterType<TaskService>().As<ITaskService>().InstancePerLifetimeScope();

            var container = builder.Build();
            var resolver = new AutofacWebApiDependencyResolver(container);
            GlobalConfiguration.Configuration.DependencyResolver = resolver;
        }
    }

    public class TaskRepository : ITaskRepository
    {
        public Task Create(TaskItem item)
        {
            // TODO: Implement database logic
            return Task.CompletedTask;
        }

        public Task Delete(Guid id)
        {
            // TODO: Implement database logic
            return Task.CompletedTask;
        }

        public Task<TaskItem> GetById(Guid id)
        {
            // TODO: Implement database logic
            return Task.FromResult(new TaskItem { Id = id, Title = "Sample Task", Status = Core.Enums.TaskStatus.Done });
        }

        public Task<IEnumerable<TaskItem>> GetFilteredTasks(Core.Enums.TaskStatus taskStatus)
        {
            // TODO: Implement database logic
            var tasks = new List<TaskItem>
            {
                new TaskItem { Id = Guid.NewGuid(), Title = "Sample Task", Status = taskStatus }
            };
            return Task.FromResult<IEnumerable<TaskItem>>(tasks);
        }

        public Task Update(TaskItem item)
        {
            // TODO: Implement database logic
            return Task.CompletedTask;
        }

        Task<TaskItem> ITaskRepository.GetFilteredTasks(Core.Enums.TaskStatus taskStatus)
        {
            throw new NotImplementedException();
        }
    }
}