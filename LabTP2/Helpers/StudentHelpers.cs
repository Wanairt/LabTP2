using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text.Encodings.Web;

namespace LabTP2.Helpers
{
    public static class StudentHelpers
    {
        public static HtmlString FormatStudentCard(this IHtmlHelper html, string firstName, string lastName, double gpa)
        {
            string htmlString = $@"
                <div class='student-card-external' style='border: 2px solid blue; padding: 10px; margin: 10px 0; border-radius: 8px; background-color: #e8f4ff;'>
                    <h4>ВНЕШНИЙ МЕТОД</h4>
                    <p><strong>Студент:</strong> {HtmlEncoder.Default.Encode(firstName)} {HtmlEncoder.Default.Encode(lastName)}</p>
                    <p><strong>Средний балл:</strong> {gpa}</p>
                </div>
            ";
            return new HtmlString(htmlString);
        }
    }
}