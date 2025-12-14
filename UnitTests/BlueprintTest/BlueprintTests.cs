using Application.Interfaces;
using Application.Interfaces.IHttpApi;
using Application.Interfaces.IMappers;
using Application.Mappers;
using Application.UseCases;
using Moq;

namespace UnitTests.BlueprintTest
{
    public abstract class BlueprintTests
    {
        protected virtual IBlueprintService GetService(
            out Mock<IBlueprintQuery> mockQuery, 
            out Mock<IBlueprintCommand> mockCommand, 
            out Mock<IBlueprintMapper> mockMapper, 
            out Mock<IEventTaskCommand> mockTaskCommand, 
            out Mock<IEventTaskMapper> mockTaskMapper, 
            out Mock<IEventRequest> mockEventRequest, 
            out Mock<IServiceRequest> mockServiceRequest)
        {
            mockQuery = new Mock<IBlueprintQuery>();
            mockCommand = new Mock<IBlueprintCommand>();
            mockTaskCommand = new Mock<IEventTaskCommand>();
            mockEventRequest = new Mock<IEventRequest>();
            mockServiceRequest = new Mock<IServiceRequest>();

            mockMapper = new Mock<BlueprintMapper>()
                { CallBase = true }
                .As<IBlueprintMapper>();
            mockTaskMapper = new Mock<EventTaskMapper>(mockMapper.Object)
                { CallBase = true }
                .As<IEventTaskMapper>();

            return new BlueprintService(
                mockQuery.Object,
                mockCommand.Object,
                mockMapper.Object,
                mockTaskCommand.Object,
                mockTaskMapper.Object,
                mockEventRequest.Object,
                mockServiceRequest.Object);
        }
    }
}
