using TestingDemo.Storage.StorageModels;

namespace TestingDemo.Storage.Interfaces;

public interface IDemoRepository
{
    DemoStorageModel Create(DemoStorageModel demoDAO);
    DemoStorageModel? Read(int id);
}
