namespace TestingDemo.Services.Models;

public class DemoModel
{
    public int? Id { get; set; }
    public required string SomeProp { get; set; }

    public string GetDuplicatedPropValue() => SomeProp + SomeProp;

}
