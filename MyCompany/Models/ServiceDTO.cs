namespace MyCompany.Models
{
    //Класс DTO  - предназначен для передачи на клиет (View, HTML)
    //скрывает за собой архитектуру реальной доменной модели Srvice
    public class ServiceDTO
    {
        public int Id { get; set; }
        public string? CatagoryName { get; set; }
        public string? Title { get; set; }
        public string? DescriptionShort { get; set; }
        public string? Description { get; set; }
        public string? PhotoFileName { get; set; }
        public string? Type { get; set; }
    }
}
