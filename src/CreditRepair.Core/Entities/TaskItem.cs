using CreditRepair.Core.Enums;
using CreditRepair.Core.Exceptions;
using System;

namespace CreditRepair.Core.Models
{
    public class TaskItem
    {
        public Guid Id { get; private set; }

        public string Description { get; set; }
        public TaskStatus Status { get; set; }
        public DateTime CreatedAt { get; private set; }

        private string _title;

        public string Title
        {
            get { return _title; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new DomainValidationException("Title cannot be empty.");
                }
                _title = value;
            }
        }

        public TaskItem()
        {
            Id = Guid.NewGuid();
            CreatedAt = DateTime.Now;
        }
    }
}
