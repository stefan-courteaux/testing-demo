using TestingDemo.Api.Contracts;
using TestingDemo.Services.Models;
using TestingDemo.Storage.StorageModels;

namespace TestingDemo.Services.Mappers;

public static class DemoMappingExtensions
{
    public static DemoResponseContract AsContract(this DemoModel model)
    {
        return new DemoResponseContract
        (
            Id: model.Id ?? throw new IdExpectedMappingException(typeof(DemoModel).FullName!),
            SomeProp: model.SomeProp
        );
    }

    public static DemoStorageModel AsStorageModel(this DemoModel model)
    {
        return new DemoStorageModel
        {
            // storage layer zal id toewijzen bij create operatie en dit veld negeren in dat geval.
            Id = model.Id ?? 0,
            DemoProperty = model.SomeProp
        };
    }

    public static DemoModel AsModel(this DemoRequestContract contract)
    {
        return new DemoModel
        {
            SomeProp = contract.SomeProp
        };
    }
    
        public static DemoModel AsModel(this DemoStorageModel storage)
    {
        return new DemoModel
        {
            Id = storage.Id,
            SomeProp = storage.DemoProperty
        };
    }
}
