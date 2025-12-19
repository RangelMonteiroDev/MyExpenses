using AutoMapper;
using Microsoft.EntityFrameworkCore;
using MyExpenses.Application.CQRS.Handlers.Categoria;
using MyExpenses.Application.CQRS.Handlers.Pessoa;
using MyExpenses.Application.CQRS.Handlers.Relatorio;
using MyExpenses.Application.CQRS.Handlers.Transactions;
using MyExpenses.Domain.Agregates.Categoria.Handlers;
using MyExpenses.Domain.Agregates.Categoria.Interfaces;
using MyExpenses.Domain.Agregates.Categoria.Service;
using MyExpenses.Domain.Agregates.Pessoa.Handlers;
using MyExpenses.Domain.Agregates.Pessoa.Interfaces;
using MyExpenses.Domain.Agregates.Pessoa.Service;
using MyExpenses.Domain.Agregates.Transacao.Handlers;
using MyExpenses.Domain.Agregates.Transacao.Interfaces;
using MyExpenses.Domain.Agregates.Transacao.Service;
using MyExpenses.Domain.Comon;
using MyExpenses.Infrastructure.Contexts;
using MyExpenses.Infrastructure.Interfaces;
using MyExpenses.Infrastructure.Repositorys;
using MyExpenses.Infrastructure.UnityOfWork;

namespace MyExpenses.API.Dependencys
{
    public static class ServiceRegistration 
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, string connectionString)
        {
            //DbContext
            services.AddDbContext<PostgreDbContext>(options =>
                options.UseNpgsql(connectionString)
            );

            // Services / UseCases
            services.AddScoped<IPessoaService, PessoaService>();
            services.AddScoped<IPessoaRepository, PessoaRepository>();
            services.AddScoped<ICategoriaService, CategoriaService>();
            services.AddScoped<ICategoriaRepository, CategoriaRepository>();
            services.AddScoped<ITransactionsService, TransactionsService>();
            services.AddScoped<ITransactionsRepository, TransactionsRepository>();

            //EmailService
            services.AddScoped<IEmailService,EmailService>();

            // Unit of Work
            services.AddScoped<IUnityOfWork, UnityOfWork>();

            // AutoMapper
            services.AddAutoMapper(cfg => { }, AppDomain.CurrentDomain.GetAssemblies());



            //MediatR
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(PessoaCadastradaHandle).Assembly));
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(PessoaGetByIDHandle).Assembly));
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(PessoaGetAllHandle).Assembly));
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(PessoaReceitaDespesaQueryHandle).Assembly));
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(PessoaUpdateHandle).Assembly));
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(PessoaDeletadaHandle).Assembly));

            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CategoriaCreateHandle).Assembly));
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CategoriaGetByIDHandle).Assembly));
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CategoriaGetAllHandle).Assembly));
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CategoriaReceitaDespesaQueryHandle).Assembly));
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CategoriaUpdateHandle).Assembly));

            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(TransactionCreateHandle).Assembly));
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(TransactionGetAllHandle).Assembly));

            //handlers de dominio
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CategoriaAtualizadaHandle).Assembly));
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CategoriaCriadaHandle).Assembly));

            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(PessoaAtualizadaHandle).Assembly));
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(PessoaCadastradaHandle).Assembly));
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(PessoaDeletadaHandle).Assembly));

            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(TransactionCadastradaHandle).Assembly));
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(TransationDeletadaHandle).Assembly));

            return services;
        }
    }
}
