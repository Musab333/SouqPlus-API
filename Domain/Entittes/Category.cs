using Domain.Enums;

namespace Domain.Enitites
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string Name { get; set; }

        //public string Slug { get; set; }
        public string Image { get; set; }
        public bool IsActive { get; set; }

        // Navigation
        public int CategoryCommissionId { get; set; }
        public CategoryCommissionRate categoryCommissionRate { get; set; }

        public int? ParentId { get; set; }   //إنشاء تصنيفات فرعية
        public Category Parent { get; set; } //إنشاء تصنيفات فرعية
        public ICollection<Category> Children { get; set; } //إنشاء تصنيفات فرعية
        public ICollection<Product> Products { get; set; }
    }

}
