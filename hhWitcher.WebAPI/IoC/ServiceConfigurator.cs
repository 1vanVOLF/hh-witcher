using hhWitcher.BusinessLogic.Orders;

namespace hhWitcher.WebAPI.IoC;

public static class ServiceConfigurator
{
    public static void ConfigureServices(this IServiceCollection services)
    {
        services.AddScoped<IOrderManager, OrderManager>();
    }
}