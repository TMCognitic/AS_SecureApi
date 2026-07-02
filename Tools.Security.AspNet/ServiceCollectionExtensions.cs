namespace Tools.Security.AspNet;

public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddCustomSecurity(Action<SecurityOptionsBuilder>? configure = null)
        {
            SecurityOptionsBuilder optionsBuilder = new SecurityOptionsBuilder();                

            if (configure is not null)
                configure(optionsBuilder);

            services.Add(new ServiceDescriptor(typeof(SecurityOptionsBuilder), sp => optionsBuilder, ServiceLifetime.Singleton));

            if(optionsBuilder.RateLimitEnable)
                services.AddDistributedMemoryCache();

            if (optionsBuilder.EnableCors)
            {
                if (optionsBuilder.EnableCors)
                {
                    services.AddCors(o => o.AddPolicy(SharedConsts.PolicyName, builder =>
                    {
                        //Ajout des origins
                        if (optionsBuilder.Origins.Length > 0)
                        {
                            builder.WithOrigins(optionsBuilder.Origins.ToArray());
                        }
                        else
                        {
                            builder.AllowAnyOrigin();
                        }

                        //ajout des méthodes
                        List<string> methods = new List<string>() { "OPTIONS" };
                        foreach (string name in Enum.GetNames(typeof(Methods)))
                        {
                            if (optionsBuilder.AllowedMethods.HasFlag((Methods)Enum.Parse(typeof(Methods), name)))
                                methods.Add(name.ToUpper());
                        }

                        builder.WithMethods(methods.ToArray());

                        //Ajout des headers
                        if(optionsBuilder.Headers.Length > 0)
                        {
                            builder.WithHeaders(optionsBuilder.Headers.Select(h => h.Name).ToArray());
                        }
                    }));
                }
            };

            return services;
        }
    }

    extension(IApplicationBuilder app)
    {
        public IApplicationBuilder UseCustomSecurity()
        {
            SecurityOptionsBuilder optionBuilder = app.ApplicationServices.GetRequiredService<SecurityOptionsBuilder>();

            if (optionBuilder.EnableCors)
                app.UseCors(SharedConsts.PolicyName);

#if DEBUG
            else //À ne pas utiliser en prod
                app.UseCors(o => o.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
#endif
            return app.UseMiddleware<SecurityMiddleware>();
        }
    }
}
