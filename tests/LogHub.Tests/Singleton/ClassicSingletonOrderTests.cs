using LogHub.Config;
using Xunit;

namespace LogHub.Tests.Singleton
{
    public class ClassicSingletonOrderTests
    {
        [Fact]
        public void A_SetMaxBytes_LeavesStateInSingleton()
        {
            ClassicConfigService.Instance().SetValue("max-bytes", "1024");
            Assert.Equal("1024", ClassicConfigService.Instance().GetValue("max-bytes"));
        }

        [Fact(Skip = "Зависит от порядка")]
        public void B_FreshStart_HasNoMaxBytes()
        {
            Assert.Null(ClassicConfigService.Instance().GetValue("max-bytes"));
        }
    }
}