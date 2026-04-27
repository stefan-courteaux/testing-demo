using System;
using TestingDemo.Api.Contracts;

namespace TestingDemo.Services;

public interface IDemoService
{
    DemoResponseContract CreateDemo(DemoRequestContract demoRequest);
    DemoResponseContract? GetDemo(int id);
    IEnumerable<DemoResponseContract> GetAllDemos();
}
