namespace MyCompany.Domain.Entities
{
    public class ServiceCategory: EntityBase
    {
        public ICollection<Service>? Services { get; set; } // навигационное свойство в EF при связи один ко многим. Одна категория может быть у многих услуг, поэтому это свойство определяется как коллекция
    }
}
