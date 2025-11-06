using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CustommerSupportData.Context;
using CustommerSupportData.Repositories.Interfaces;

namespace CustommerSupportData
{
    public interface IUnitOfWork : IDisposable
    {
        ITicketRepository Tickets {get; }
        Task<int> SaveChangesAsync();
    }
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        public ITicketRepository Tickets { get; }

        public UnitOfWork(AppDbContext context, ITicketRepository ticketRepository)
        {
            _context = context;
            Tickets = ticketRepository;
        }

        public void Dispose() => _context.Dispose();
        public Task<int> SaveChangesAsync() => _context.SaveChangesAsync();
    }
}
