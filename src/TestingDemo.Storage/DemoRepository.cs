using TestingDemo.Storage.StorageModels;
using TestingDemo.Storage.Interfaces;

namespace TestingDemo.Storage;

public class DemoRepository : IDemoRepository
{
    public DemoStorageModel Create(DemoStorageModel demoStorageModel)
    {
        return new DemoStorageModel
        {
            Id = 1,
            DemoProperty = demoStorageModel.DemoProperty
        };
    }

    public DemoStorageModel? Read(int id)
    {
        if (id == 1)
            return new DemoStorageModel
            {
                Id = 1,
                DemoProperty = "SomeValue"
            };
        else
            return null;
    }
}
