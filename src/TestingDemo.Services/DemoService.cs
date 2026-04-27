using TestingDemo.Api.Contracts;
using TestingDemo.Services.Mappers;
using TestingDemo.Storage.Interfaces;

namespace TestingDemo.Services;

public class DemoService(IDemoRepository repository) : IDemoService
{
    public DemoResponseContract CreateDemo(DemoRequestContract demoRequest)
    {
        var model = demoRequest.AsModel();

        var someLogicResult = model.GetDuplicatedPropValue();
        Console.WriteLine(someLogicResult);

        var toCreate = model.AsStorageModel();
        var created = repository.Create(toCreate);

        return created.AsModel().AsContract();
    }

    public IEnumerable<DemoResponseContract> GetAllDemos()
    {
        throw new NotImplementedException();
    }

    public DemoResponseContract? GetDemo(int id)
    {
        return repository.Read(id)?.AsModel().AsContract();
    }
}
