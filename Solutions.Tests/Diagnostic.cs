using Xunit;
using Solutions;
using System.Reflection;

namespace Solutions
{
    public class SetupDiagnosticTest
    {
        [Fact]
        public void Confirm_Testing_Library_Present()
        {
            Assert.True(true);
        }

        [Fact]
        public void Can_Tests_Access_Solutions()
        {
            string result = DiagnosticHelper.GetStatus();
            Assert.Equal("Connected", result);
        }
    }
}
