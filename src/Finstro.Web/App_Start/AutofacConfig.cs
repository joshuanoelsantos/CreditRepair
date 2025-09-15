using Autofac;
using Autofac.Integration.WebApi;
using Finstro.Core;
using Finstro.Core.Interfaces;
using Finstro.Core.Models;
using System;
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
            builder.RegisterType<TaskRepository>().As<ITaskRepository>().InstancePerRequest();
            builder.RegisterType<TaskService>().As<ITaskService>().InstancePerRequest();

            var container = builder.Build();
            var resolver = new AutofacWebApiDependencyResolver(container);
            GlobalConfiguration.Configuration.DependencyResolver = resolver;
        }
    }

    public class TaskRepository : ITaskRepository
    {
        public Task Create(TaskItem item)
        {
            throw new NotImplementedException();
        }

        public Task Delete(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<TaskItem> GetById(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<TaskItem> GetFilteredTasks(Core.Enums.TaskStatus taskStatus)
        {
            throw new NotImplementedException();
        }

        public Task Update(TaskItem item)
        {
            throw new NotImplementedException();
        }
    }
}