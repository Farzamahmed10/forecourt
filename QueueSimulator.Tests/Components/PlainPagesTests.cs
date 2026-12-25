using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using QueueSimulator.Web.Pages;
using QueueSimulator.Web.Services;

namespace QueueSimulator.Tests.Components;

// The pages show inputs and results only: no random numbers, lookup tables or formulas.
public class PlainPagesTests
{
 private sealed class NoBrowser:IJSRuntime
 {
  public ValueTask<T> InvokeAsync<T>(string identifier,object?[]? args)=>default;
  public ValueTask<T> InvokeAsync<T>(string identifier,CancellationToken ct,object?[]? args)=>default;
 }

 private static async Task<string> Render<T>() where T:IComponent
 {
  await using var services=new ServiceCollection().AddLogging().AddSingleton<IJSRuntime,NoBrowser>()
   .AddScoped(_=>new HttpClient(new LocalApiHandler()){BaseAddress=new Uri("http://localhost/")})
   .AddScoped<QueueApiClient>().AddScoped<QueueState>().AddScoped<ExportService>().BuildServiceProvider();
  await using var renderer=new HtmlRenderer(services,services.GetRequiredService<ILoggerFactory>());
  return await renderer.Dispatcher.InvokeAsync(async ()=>WebUtility.HtmlDecode((await renderer.RenderComponentAsync<T>()).ToHtmlString()));
 }

 private static void HasNoInternals(string html)
 {
  foreach(var text in new[]{"random number","Ran#","Lookup","Cumulative","Poisson table","R (arrival)","R (service)","R (priority)","ln(","√","÷","Σ","Working","formula"})
   Assert.DoesNotContain(text,html,StringComparison.OrdinalIgnoreCase);
 }

 [Fact]public async Task SimulatorTableHasResultsOnly()
 {
  var html=await Render<Simulator>();
  HasNoInternals(html);
  var table=Regex.Match(html,"<table class=\"numbers sim-table\">.*?</table>",RegexOptions.Singleline).Value;
  var heads=Regex.Matches(Regex.Match(table,"<thead>.*?</thead>",RegexOptions.Singleline).Value,"<th(?: [^>]*)?>(.*?)</th>").Select(m=>m.Groups[1].Value);
  Assert.Equal(["#","Inter-arrival","Arrival","Service","Start","End","Turnaround","Wait","Response","Server idle"],heads);
  // Every row, the sum and the average fill the same ten columns.
  Assert.All(Regex.Matches(table,"<tr.*?</tr>",RegexOptions.Singleline),row=>Assert.Equal(10,Regex.Matches(row.Value,"<t[hd][ >]").Count));
 }

 [Fact]public async Task CalculatorShowsNoFormulas()=>HasNoInternals(await Render<Calculator>());
}
