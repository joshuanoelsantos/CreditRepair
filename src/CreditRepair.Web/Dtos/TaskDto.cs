using CreditRepair.Core.Enums;
using System;

namespace CreditRepair.Web.Dtos
{
    public class TaskDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public TaskStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }

        public string StatusName => Enum.GetName(typeof(TaskStatus), Status);
    }
}