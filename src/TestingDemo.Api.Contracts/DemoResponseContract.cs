using System.ComponentModel.DataAnnotations;

namespace TestingDemo.Api.Contracts;

public record class DemoResponseContract
(
    int Id,
    string SomeProp
);
