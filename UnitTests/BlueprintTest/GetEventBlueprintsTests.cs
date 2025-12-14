using Application.Exceptions;
using Domain.Entities;
using FluentAssertions;
using Moq;

namespace UnitTests.BlueprintTest
{
    public class GetEventBlueprintsTests : BlueprintTests
    {
        [Fact]
        public async Task GetEventBlueprints_HappyPath_CorrectResponse()
        {
            // ARRANGE
            var service = GetService(
                out var mockQuery,
                out var mockCommand,
                out var mockMapper,
                out var mockTaskCommand,
                out var mockTaskMapper,
                out var mockEventRequest,
                out var mockServiceRequest);

            // Request
            var eventTypeId = 2;

            // Mock
            List<EventBlueprint> queryResponse = [
                new EventBlueprint {
                    Id = 1,
                    AssociatedTypeId = eventTypeId,
                    Name = "Un nombre1",
                    Description = "Una descripción1",
                    DaysBeforeEvent = 20
                },
                new EventBlueprint {
                    Id = 2,
                    AssociatedTypeId = eventTypeId,
                    Name = "Un nombre2",
                    Description = "Una descripción2",
                    DaysBeforeEvent = 30
                },
                new EventBlueprint {
                    Id = 3,
                    AssociatedTypeId = eventTypeId + 1,
                    Name = "Un nombre3",
                    Description = "Una descripción3",
                    DaysBeforeEvent = 40
                }];
            mockQuery.Setup(q => q.GetEventBlueprints(It.Is<int>(id => id == eventTypeId), It.IsAny<int>()))
                .ReturnsAsync(queryResponse);

            // ACT
            var result = await service.GetEventBlueprints(eventTypeId);

            // ASSERT
            result.Should().BeEquivalentTo(queryResponse, options => options.ExcludingMissingMembers());
        }
    
        [Fact]
        public async Task GetEventBlueprints_InvalidId_ThrowsExceptionBadRequest()
        {
            // ARRANGE
            var service = GetService(
                out var mockQuery,
                out var mockCommand,
                out var mockMapper,
                out var mockTaskCommand,
                out var mockTaskMapper,
                out var mockEventRequest,
                out var mockServiceRequest);

            // Request
            var eventTypeId = -2;

            // Mock
            List<EventBlueprint> queryResponse = [
                new EventBlueprint {
                    Id = 1,
                    AssociatedTypeId = eventTypeId,
                    Name = "Un nombre1",
                    Description = "Una descripción1",
                    DaysBeforeEvent = 20
                },
                new EventBlueprint {
                    Id = 2,
                    AssociatedTypeId = eventTypeId,
                    Name = "Un nombre2",
                    Description = "Una descripción2",
                    DaysBeforeEvent = 30
                },
                new EventBlueprint {
                    Id = 3,
                    AssociatedTypeId = eventTypeId + 1,
                    Name = "Un nombre3",
                    Description = "Una descripción3",
                    DaysBeforeEvent = 40
                }];
            mockQuery.Setup(q => q.GetEventBlueprints(It.Is<int>(id => id == eventTypeId), It.IsAny<int>()))
                .ReturnsAsync(queryResponse);

            // ACT
            // ASSERT
            var action = () => service.GetEventBlueprints(eventTypeId);
            await action.Should().ThrowAsync<ExceptionBadRequest>();

        }
    
    
        [Fact]
        public async Task GetEventBlueprints_DBError_ThrowsException()
        {
            // ARRANGE
            var service = GetService(
                out var mockQuery,
                out var mockCommand,
                out var mockMapper,
                out var mockTaskCommand,
                out var mockTaskMapper,
                out var mockEventRequest,
                out var mockServiceRequest);

            // Request
            var eventTypeId = 2;

            // Mock
            mockQuery.Setup(q => q.GetEventBlueprints(It.Is<int>(id => id == eventTypeId), It.IsAny<int>()))
                .ThrowsAsync(new InvalidOperationException());

            // ACT
            // ASSERT
            var action = () => service.GetEventBlueprints(eventTypeId);
            await action.Should().ThrowAsync<InvalidOperationException>();
        }
    
    }
}
