using StudentMath.Application.DTO.XML;

namespace StudentMath.Application.Interfaces
{
    public interface IXmlExamParser
    {
        TeacherXmlDto Parse(string xmlContent);
    }
}
