using StudentMath.Domain.Entities;

namespace StudentMath.Application.Interfaces
{
    public interface IXmlExamParser
    {
        List<Student> Parse(string xmlContent);
    }
}
