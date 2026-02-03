using Bunit;
using Microsoft.Extensions.DependencyInjection;
using UntitledApp74.Shared;

namespace TestUntitledApp74
{
  [Collection("UntitledApp74")]
  public class TestView_2
  {
    [Fact]
    public void ViewIsCreated()
    {
      using var ctx = new TestContext();
      ctx.JSInterop.Mode = JSRuntimeMode.Loose;
      ctx.Services.AddIgniteUIBlazor(
        typeof(IgbButtonModule));
      var componentUnderTest = ctx.RenderComponent<View_2>();
      Assert.NotNull(componentUnderTest);
    }
  }
}
