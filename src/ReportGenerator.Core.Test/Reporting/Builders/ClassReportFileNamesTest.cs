using System;
using System.IO;
using System.Linq;
using NSubstitute;
using Palmmedia.ReportGenerator.Core.Parser.Analysis;
using Palmmedia.ReportGenerator.Core.Reporting;
using Palmmedia.ReportGenerator.Core.Reporting.Builders;
using Xunit;

namespace Palmmedia.ReportGenerator.Core.Test.Reporting.Builders
{
    public class ClassReportFileNamesTest : IDisposable
    {
        private readonly string directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());

        public ClassReportFileNamesTest()
        {
            Directory.CreateDirectory(this.directory);
        }

        public void Dispose()
        {
            Directory.Delete(this.directory, true);
        }

        [Fact]
        public void HtmlReportBuilder_SameShortClassNames_UniqueFileNames()
        {
            this.CreateClassReports(new HtmlReportBuilder());

            this.AssertClassReports(
                ".html",
                "FileNames_Endpoint.html",
                "FileNames_Endpoint.2.html",
                "FileNames_endpoint.3.html",
                "FileNames_Request.html");
        }

        [Fact]
        public void XmlReportBuilder_SameShortClassNames_UniqueFileNames()
        {
            this.CreateClassReports(new XmlReportBuilder());

            this.AssertClassReports(
                ".xml",
                "FileNames_Endpoint.xml",
                "FileNames_Endpoint2.xml",
                "FileNames_endpoint3.xml",
                "FileNames_Request.xml");
        }

        private void CreateClassReports(IReportBuilder reportBuilder)
        {
            var reportConfiguration = Substitute.For<IReportConfiguration>();
            reportConfiguration.TargetDirectory.Returns(this.directory);
            reportBuilder.ReportContext = new ReportContext(reportConfiguration, new Settings());

            var assembly = new Assembly("FileNames");

            // The first class is requested again to verify that it keeps its file name
            foreach (var name in new[] { "A.Endpoint", "B.Endpoint", "C.endpoint", "C.Request", "A.Endpoint" })
            {
                reportBuilder.CreateClassReport(new Class(name, assembly), Enumerable.Empty<FileAnalysis>());
            }
        }

        private void AssertClassReports(string extension, params string[] expected)
        {
            var actual = Directory.EnumerateFiles(this.directory, "FileNames_*" + extension).Select(Path.GetFileName);

            Assert.Equal(expected.OrderBy(f => f, StringComparer.Ordinal), actual.OrderBy(f => f, StringComparer.Ordinal));
        }
    }
}
