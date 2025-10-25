using Consultorias.Core.Interfaces.Repositories;
using Consultorias.Core.Interfaces.Services;
using Consultorias.Core.Services;
using Consultorias.Infraestructure.Repositories;
using Consultorias.Infraestructure.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consultorias.Infraestructure.ServicesExtensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {

            services.AddScoped(typeof(IRepository<>), typeof(_BaseRepository<>));
            services.AddTransient<IUnitOfWork, UnitOfWork>();
            services.AddSingleton<IPasswordService, PasswordService>();

            services.AddTransient<IUsuariosService, UsuariosService>();
            services.AddTransient<IClientesService, ClientesService>();
            services.AddTransient<IOpcionesMenuN1Service, OpcionesMenuN1Service>();
            services.AddTransient<IUsuariosOpcionesMenuN1Service, UsuariosOpcionesMenuN1Service>();
            services.AddTransient<IVisitasClientesService, VisitasClientesService>();
            services.AddTransient<IEstadosService, EstadosService>();

            return services;
        }
    }
}
