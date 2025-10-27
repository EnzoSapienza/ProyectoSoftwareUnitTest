using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Response
{
    public class CreateEventTaskResponse
    {
        public int Id { get; set; }
        public int EventId { get; set; }

        public int BlueprintId { get; set; }

        public string Name { get; set; }

        public DateOnly DueDate { get; set; }

    }
}
