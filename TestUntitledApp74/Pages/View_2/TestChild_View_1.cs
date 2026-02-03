using Bunit;
using Microsoft.Extensions.DependencyInjection;
using UntitledApp74.Pages.View_2;

namespace TestUntitledApp74
{
  [Collection("UntitledApp74")]
  public class TestChild_View_1
  {
    [Fact]
    public void ViewIsCreated()
    {
      using var ctx = new TestContext();
      ctx.JSInterop.Mode = JSRuntimeMode.Loose;
      ctx.Services.AddIgniteUIBlazor(
        typeof(IgbButtonModule));
      var componentUnderTest = ctx.RenderComponent<Child_View_1>();
      Assert.NotNull(componentUnderTest);
    }
  }
}
