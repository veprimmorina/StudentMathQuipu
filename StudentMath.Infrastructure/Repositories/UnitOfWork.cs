using Microsoft.EntityFrameworkCore.Storage;
using StudentMath.Application.Interfaces;
using StudentMath.Domain.Entities;
using StudentMath.Infrastructure.Data;
using System.Data;

namespace StudentMath.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        public IStudentRepository studentRepository { get; }

        public IGenericRepository<Exam> ExamRepository { get; }
        private StudentMathDbContext _dbContext;
        private IDbContextTransaction _transaction;

        public UnitOfWork(IStudentRepository studentRepository, IGenericRepository<Exam> examRepository, StudentMathDbContext dbContext)
        {
            this.studentRepository = studentRepository;
            ExamRepository = examRepository;
            _dbContext = dbContext;
        }

        public async Task BeginTransaction()
        {
            _transaction = await _dbContext.Database.BeginTransactionAsync();
        }

        public async Task CommitTransaction()
        {
            await _transaction.CommitAsync();
        }

        public async Task RollBackTransaction()
        {
            await _transaction.RollbackAsync();
        }

        public async Task<int> SaveChanges()
        {
            return await _dbContext.SaveChangesAsync();
        }
    }
}
