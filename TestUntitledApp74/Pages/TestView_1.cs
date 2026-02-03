using Bunit;
using Microsoft.Extensions.DependencyInjection;
using UntitledApp74.Pages;

namespace TestUntitledApp74
{
  [Collection("UntitledApp74")]
  public class TestView_1
  {
    [Fact]
    public void ViewIsCreated()
    {
      using var ctx = new TestContext();
      ctx.JSInterop.Mode = JSRuntimeMode.Loose;
      var componentUnderTest = ctx.RenderComponent<View_1>();
      Assert.NotNull(componentUnderTest);
    }
  }
}
