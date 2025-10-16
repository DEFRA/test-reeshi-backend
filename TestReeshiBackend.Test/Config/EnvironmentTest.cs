using Microsoft.AspNetCore.Builder;

namespace TestReeshiBackend.Test.Config;

public class EnvironmentTest
{

   [Fact]
   public void IsNotDevModeByDefault()
   { 
       var builder = WebApplication.CreateEmptyBuilder(new WebApplicationOptions());
       var isDev = TestReeshiBackend.Config.Environment.IsDevMode(builder);
       Assert.False(isDev);
   }
}
