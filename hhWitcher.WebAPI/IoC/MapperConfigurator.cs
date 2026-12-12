namespace hhWitcher.WebAPI.IoC;

public static class MapperConfigurator
{
    public static void ConfigureMapper(this IServiceCollection services)
    {
        services.AddAutoMapper(cfg => { cfg.AddProfile<hhWitcher.BusinessLogic.Mapper.OrderBlProfile>(); });
    }
}