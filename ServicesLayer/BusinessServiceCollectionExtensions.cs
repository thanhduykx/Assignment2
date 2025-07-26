// Copyright (c) Thanh Duy-Steve Author (@thanhduykx) - original contributions. https://github.com/thanhduykx
using BusinessObjects;
using DataAccessLayer;
using DataAccessLayer.Context;
using DataAccessLayer.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ServicesLayer;

public static class BusinessServiceCollectionExtensions
{
    public static IServiceCollection AddKnowledgeBusinessServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSingleton<IKnowledgeRepository>(_ =>
            new SqlKnowledgeRepository(configuration.GetConnectionString("DefaultConnection") ?? string.Empty));
        services.AddSingleton<IKnowledgeService, KnowledgeService>();

        return services;
    }
}
