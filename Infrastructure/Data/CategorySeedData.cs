using Domain.Entities;
using Domain.Entities.Enum;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data
{
    public static class CategorySeedData
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
             new Category { Id = 1, Name = "Science", Code = CategoryEnum.NationalScience, Program = ProgramEnum.National },
            new Category { Id = 2, Name = "Arts", Code = CategoryEnum.NationalArts, Program = ProgramEnum.National },
            new Category { Id = 3, Name = "Physics", Code = CategoryEnum.NationalPhysics, Program = ProgramEnum.National },
            new Category { Id = 4, Name = "Mathematics", Code = CategoryEnum.NationalMathematics, Program = ProgramEnum.National },
            new Category { Id = 5, Name = "History", Code = CategoryEnum.NationalHistory, Program = ProgramEnum.National },

            new Category { Id = 6, Name = "Science", Code = CategoryEnum.InterScience, Program = ProgramEnum.International },
            new Category { Id = 7, Name = "Arts", Code = CategoryEnum.InterArts, Program = ProgramEnum.International },
            new Category { Id = 8, Name = "Physics", Code = CategoryEnum.InterPhysics, Program = ProgramEnum.International },
            new Category { Id = 9, Name = "Mathematics", Code = CategoryEnum.InterMathematics, Program = ProgramEnum.International },
            new Category { Id = 10, Name = "History", Code = CategoryEnum.InterHistory, Program = ProgramEnum.International }


            );
        }
    }
}
