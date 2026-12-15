using System.Globalization;
using Aspose.Words;
using Aspose.Words.Markup;
using EmployeeAccounting.Application.Interfaces;
using EmployeeAccounting.Domain.Entities;

namespace EmployeeAccounting.Infrastructure.Documents;

public class AsposeEmployeeDocumentGenerator : IEmployeeDocumentGenerator
{
    private const double MaxPhotoWidthPoints = 115.0;
    private const double MaxPhotoHeightPoints = 145.0;

    public byte[] Generate(Employee employee, byte[] templateContent)
    {
        using var inputStream = new MemoryStream(templateContent);
        var document = new Document(inputStream);

        var fieldValues = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["Surname"] = employee.Surname,
            ["Name"] = employee.Name,
            ["MiddleName"] = employee.MiddleName,
            ["BirthDate"] = employee.BirthDate == default
                ? "—"
                : employee.BirthDate.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture),
            ["BirthPlace"] = OrDash(employee.BirthPlace?.Name),
            ["Phone"] = OrDash(employee.Phone),
            ["Email"] = OrDash(employee.Email),
            ["CurrentAddress"] = OrDash(employee.CurrentAddress),
            ["Post"] = OrDash(employee.Post?.Name),
            ["Department"] = OrDash(employee.Department?.Name),
            ["Salary"] = employee.Salary.ToString("N2", new CultureInfo("ru-RU")) + " руб.",
            ["Status"] = employee.IsDismissed ? "Уволен" : "Работает",
            ["EtcInformation"] = OrDash(employee.EtcInformation)
        };

        var controls = document.GetChildNodes(NodeType.StructuredDocumentTag, true)
            .OfType<StructuredDocumentTag>()
            .ToList();

        foreach (var sdt in controls)
        {
            if (sdt.Tag == "Photo")
            {
                FillPhoto(document, sdt, employee.Photo);
                continue;
            }

            if (fieldValues.TryGetValue(sdt.Tag, out var value))
            {
                FillText(document, sdt, value);
            }
        }

        using var outputStream = new MemoryStream();
        document.Save(outputStream, SaveFormat.Docx);
        return outputStream.ToArray();
    }

    private static void FillPhoto(Document document, StructuredDocumentTag sdt, byte[]? photo)
    {
        sdt.IsShowingPlaceholderText = false;
        sdt.RemoveAllChildren();

        var paragraph = new Paragraph(document);
        paragraph.ParagraphFormat.Alignment = ParagraphAlignment.Center;
        sdt.AppendChild(paragraph);

        var builder = new DocumentBuilder(document);
        builder.MoveTo(paragraph);

        if (photo is { Length: > 0 })
        {
            var shape = builder.InsertImage(photo);
            shape.AspectRatioLocked = true;
            if (shape.Width > 0 && shape.Height > 0)
            {
                var scale = Math.Min(1.0, Math.Min(MaxPhotoWidthPoints / shape.Width, MaxPhotoHeightPoints / shape.Height));
                shape.Width *= scale;
                shape.Height *= scale;
            }
        }
        else
        {
            builder.Write("Фотография отсутствует");
        }
    }

    private static void FillText(Document document, StructuredDocumentTag sdt, string value)
    {
        sdt.IsShowingPlaceholderText = false;
        sdt.RemoveAllChildren();

        if (sdt.Level == MarkupLevel.Inline)
        {
            sdt.AppendChild(new Run(document, value));
            return;
        }

        var paragraph = new Paragraph(document);
        paragraph.AppendChild(new Run(document, value));
        sdt.AppendChild(paragraph);
    }

    private static string OrDash(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? "—" : value.Trim();
    }
}
