using System;

namespace TestingDemo.Services.Mappers;

public class MappingException(string message) : Exception(message) { }
public class IdExpectedMappingException(string message) : MappingException(message){}
