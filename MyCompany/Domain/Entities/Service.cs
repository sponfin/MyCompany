using MyCompany.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace MyCompany.Domain.Entities
{
    public class Service: EntityBase
    {
        [Display(Name = "Выберите категорию, к которой относится услуга")]
        public int? ServiceCategoryId {  get; set; }
        public ServiceCategory? ServiceCategory { get; set; } //навигационное свойство при связи один ко многим. Тут свойство одно, т.к. одна категория может соответствовать многим услугам

        [Display(Name = "Краткое описание")]
        [MaxLength(3_000)]
        public string? DedcriptionShort { get; set; }

        [Display(Name = "Описание")]
        [MaxLength(100_000)]
        public string? Dedcription { get; set; }

        [Display(Name = "Титульная картинка")]
        public string? Photo { get; set; }

        [Display(Name = "Тип услуги")]
        public ServiceTypeEnum Type { get; set; }


    }
}
