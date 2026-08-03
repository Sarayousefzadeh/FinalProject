using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationService.DTOs.PersonDto
{
    public class GetPersonDto
    {
        public int Id { get; set; }
        public string FName { get; set; }
        public string LName { get; set; }
        public string FullName => $"{FName},{LName}";
    }
}
