using MyCompany.Domain.Entities;
using MyCompany.Models;

namespace MyCompany.Infrastructure
{
    public static class HelperDTO
    {
        // Service -> ServiceDTO
        public static ServiceDTO TtansformService(Service entity)
        {
            ServiceDTO entityDTO = new ServiceDTO();
            entityDTO.Id = entity.Id;
            entityDTO.CatagoryName = entity.ServiceCategory?.Title;
            entityDTO.Title = entity.Title;
            entityDTO.DescriptionShort = entity.DedcriptionShort;
            entityDTO.Description = entity.Dedcription;
            entityDTO.PhotoFileName = entity.Photo;
            entityDTO.Type = entity.Type.ToString();
            return entityDTO;
        }

        public static IEnumerable<ServiceDTO> TtansformServices(IEnumerable<Service> entities)
        {
            List<ServiceDTO> enitiesDTO = new List<ServiceDTO>();

            //в цикле каждую доменную модель из коллекции превращаем в DTO
            foreach (Service entity in entities)
                enitiesDTO.Add(TtansformService(entity));
            return enitiesDTO;
        }
    }
}
