using Finstro.Core.Models;
using System.Threading.Tasks;

namespace Finstro.Core.Interfaces
{
    public interface ITaskRepository
    {
        Task Create(TaskItem item);
    }
}