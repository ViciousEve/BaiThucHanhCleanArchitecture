using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.ValueObjects
{
    public class TaskId
    {
        public Guid Value { get; }

        public TaskId(Guid value)
        {
            if (value == Guid.Empty)
                throw new ArgumentException("TaskId cannot be empty.");

            Value = value;
        }
    }
}
