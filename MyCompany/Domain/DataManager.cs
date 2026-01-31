using MyCompany.Domain.Repositories.Abstract;

namespace MyCompany.Domain
{
    public class DataManager // класс-обертка для репозиториев, нужен для того, чтобы при необходимости передачи несколько репозиториев, передавать один объект DataManager. И у него уже вызывать нужные репозитории 
    {
        public IServiceCategoriesRepository ServiceCategories {  get; set; }
        public IServicesRepository Services { get; set; }

        public DataManager(IServiceCategoriesRepository serviceCategoriesRepository, IServicesRepository servicesRepository)
        {
            ServiceCategories = serviceCategoriesRepository;
            Services = servicesRepository;

        }
    }
}
