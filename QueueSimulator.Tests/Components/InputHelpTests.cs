using QueueSimulator.Web.Components;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace QueueSimulator.Tests.Components;

// The help line under each input.
public class InputHelpTests
{
 [Theory][InlineData(true)][InlineData(false)]
 public async Task EveryProcessFormExplainsItsInputs(bool arrival)
 {
  using var services=new ServiceCollection().AddLogging().BuildServiceProvider();await using var renderer=new HtmlRenderer(services,services.GetRequiredService<ILoggerFactory>());
  var html=await renderer.Dispatcher.InvokeAsync(async ()=>(await renderer.RenderComponentAsync<SimProcessCard>(ParameterView.FromDictionary(new Dictionary<string,object?>{{nameof(SimProcessCard.Process),new SimulationProcessDto{Distribution=DistributionKind.Exponential,Mean=5}},{nameof(SimProcessCard.Arrival),arrival}}))).ToHtmlString());
  Assert.Contains("field-help",html);Assert.DoesNotContain("per minute",html);Assert.DoesNotContain("rate ",html);
  Assert.Contains(arrival?"Average time between two arrivals":"Average time one server spends",html);
 }
}
