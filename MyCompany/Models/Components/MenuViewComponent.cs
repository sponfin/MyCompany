using Microsoft.AspNetCore.Mvc;
using MyCompany.Domain;
using MyCompany.Domain.Entities;
using MyCompany.Infrastructure;

namespace MyCompany.Models.Components
{
    public class MenuViewComponent: ViewComponent
    {
        private readonly DataManager _dataManager;

        public MenuViewComponent(DataManager dataManager)
        {
            _dataManager = dataManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            IEnumerable<Service> list = await _dataManager.Services.GetServicesAsync();

            //Доменную сущность на клиенте использовать не рекоммендуется, оборачиваем ее в DTO
            IEnumerable<ServiceDTO> listDTO = HelperDTO.TtansformServices(list);
            

            return await Task.FromResult((IViewComponentResult) View("Default", listDTO));
        }
    }
}
