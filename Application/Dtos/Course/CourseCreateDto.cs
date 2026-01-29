using Domain.Entities.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Course
{
    public class CourseCreateDto
    {
        [Required]
        [MaxLength(250)]
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        [Range(1, 10)]
        public int Credits { get; set; }
        [Required]
        public int StageId { get; set; }
        public int? BranchId { get; set; }
        [Required]
        public int TeacherId { get; set; }
        [Required]
        public ProgramEnum Program { get; set; }

    }
}
