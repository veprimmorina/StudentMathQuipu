using Microsoft.Extensions.Options;
using StudentMath.Application.Interfaces;
using StudentMath.Infrastructure.Xml;
using System.Xml;
using System.Xml.Schema;

public sealed class XmlSchemaValidator : IXmlSchemaValidator
{
    private readonly XmlSchemaSet _schemas;

    public XmlSchemaValidator(IOptions<XmlSchemaOptions> options)
    {
        var relativePath = options.Value.ExamSchemaPath;

        if (string.IsNullOrWhiteSpace(relativePath))
            throw new InvalidOperationException("ExamSchemaPath is not configured.");

        var schemaPath = Path.Combine(AppContext.BaseDirectory, relativePath);

        if (!File.Exists(schemaPath))
            throw new FileNotFoundException(
                $"XML schema file not found at '{schemaPath}'.");

        _schemas = new XmlSchemaSet();
        _schemas.Add(null, schemaPath);
    }

    public void Validate(string xmlContent)
    {
        var settings = new XmlReaderSettings
        {
            ValidationType = ValidationType.Schema,
            Schemas = _schemas
        };

        settings.ValidationEventHandler += (_, e) =>
        {
            if (e.Severity == XmlSeverityType.Error)
                throw new XmlSchemaValidationException(e.Message);
        };

        using var reader = XmlReader.Create(
            new StringReader(xmlContent),
            settings);

        while (reader.Read()) { }
    }
}
