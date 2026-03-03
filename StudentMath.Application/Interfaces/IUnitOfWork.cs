using StudentMath.Domain.Entities;

namespace StudentMath.Application.Interfaces
{
    public interface IUnitOfWork 
    {
        IStudentRepository studentRepository { get; }
        IGenericRepository<Exam> ExamRepository { get; }
        Task<int> SaveChanges();
        Task BeginTransaction();
        Task CommitTransaction();
        Task RollBackTransaction();
    }
}
