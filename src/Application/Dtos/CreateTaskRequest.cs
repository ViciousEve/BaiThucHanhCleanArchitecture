using System;


namespace Application.Dtos
{
    public class CreateTaskRequest
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
    }
}
