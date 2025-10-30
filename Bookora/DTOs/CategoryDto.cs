namespace Bookora.DTOs
{
    public class CategoryDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int? ParentCategoryId { get; set; }

        // Danh mục con
        public List<CategoryDto> SubCategories { get; set; } = new();
    }
}
