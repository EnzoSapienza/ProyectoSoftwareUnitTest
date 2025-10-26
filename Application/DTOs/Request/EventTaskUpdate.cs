using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Request
{
    public class EventTaskUpdate
    {   
        //Puse solo los campos editables 
        public string Name { get; set; }
        public DateOnly? DueDate { get; set; }
        public string Status { get; set; }
        public string Result { get; set; }
    }
}
