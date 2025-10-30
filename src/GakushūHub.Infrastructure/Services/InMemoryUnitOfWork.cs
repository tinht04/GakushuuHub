using System;
using GakushūHub.Application.Interfaces;

namespace GakushūHub.Infrastructure.Services
{
    // Lightweight in-memory UnitOfWork placeholder for development
    public class InMemoryUnitOfWork : IUnitOfWork, IDisposable
    {
        private bool _disposed;

        public void Commit()
        {
            // no-op for in-memory
        }

        public void Rollback()
        {
            // no-op for in-memory
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            // free resources if any
        }
    }
}
