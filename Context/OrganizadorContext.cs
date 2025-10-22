using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Siatema_DeGerenciamentoDe_Tarefa.Models;

namespace Siatema_DeGerenciamentoDe_Tarefa.Context
{
    public class OrganizadorContext : DbContext
    {
        public OrganizadorContext(DbContextOptions<OrganizadorContext> options) : base(options)
        {

        }
        public DbSet<Tarefa>  Tarefas{ get; set; }
        
    }
}