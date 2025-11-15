namespace PokemonReviewApp.Dto
{
    public class PokemonDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime BirthDate { get; set; }
        public List<CategoryDto> Categories { get; set; } = new List<CategoryDto>();
        public List<OwnerDto> Owners { get; set; } = new List<OwnerDto>();
    }

    public class PokemonCategoryDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
    }

    public class PokemonOwnerDto
    {
        public int OwnerId { get; set; }
        public string OwnerName { get; set; }
    }
}