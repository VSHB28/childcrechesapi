using AutoMapper;
using ChildApp_BRD.DTOs;
using ChildApp_BRD.Models;
using ChildApp_BRD.Mapping;

namespace TestAutoMapper
{
    class Program
    {
        static void Main(string[] args)
        {
            // Test AutoMapper configuration
            var config = new MapperConfiguration(cfg => cfg.AddProfile<AutoMapperProfile>());
            var mapper = config.CreateMapper();

            // Test mapping from CreateLocationStateDto to LocationState
            var createDto = new CreateLocationStateDto
            {
                StateName = "Test State",
                StateCode = "TS01",
                IsActive = true,
                Translations = new List<LocationStateTranslationDto>
                {
                    new LocationStateTranslationDto
                    {
                        LanguageCode = 1,
                        StateName = "Test State Hindi"
                    }
                }
            };

            try
            {
                var locationState = mapper.Map<LocationState>(createDto);
                Console.WriteLine("SUCCESS: AutoMapper mapping works!");
                Console.WriteLine($"Mapped State: {locationState.StateName}, Code: {locationState.StateCode}, Active: {locationState.IsActive}");
                
                // Test reverse mapping
                var stateDto = mapper.Map<LocationStateDto>(locationState);
                Console.WriteLine($"Reverse mapping also works: {stateDto.StateName}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"AutoMapper ERROR: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }
    }
}