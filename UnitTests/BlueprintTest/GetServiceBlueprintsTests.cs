using Application.Exceptions;
using Domain.Entities;
using FluentAssertions;
using Moq;

namespace UnitTests.BlueprintTest
{
    public class GetServiceBlueprintsTests : BlueprintTests
    {
        [Fact]
        public async Task GetServiceBlueprints_HappyPath_CorrectResponse()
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
            var serviceId = 2;

            // Mock
            List<ServiceBlueprint> queryResponse = [
                new ServiceBlueprint {
                    Id = 1,
                    AssociatedServiceId = serviceId,
                    Name = "Un nombre1",
                    Description = "Una descripción1",
                    DaysBeforeEvent = 20
                },
                new ServiceBlueprint {
                    Id = 2,
                    AssociatedServiceId = serviceId,
                    Name = "Un nombre2",
                    Description = "Una descripción2",
                    DaysBeforeEvent = 30
                },
                new ServiceBlueprint {
                    Id = 3,
                    AssociatedServiceId = serviceId + 1,
                    Name = "Un nombre3",
                    Description = "Una descripción3",
                    DaysBeforeEvent = 40
                }];
            mockQuery.Setup(q => q.GetServiceBlueprints(It.Is<int>(id => id == serviceId), It.IsAny<int>()))
                .ReturnsAsync(queryResponse);

            // ACT
            var result = await service.GetServiceBlueprints(serviceId);

            // ASSERT
            result.Should().BeEquivalentTo(queryResponse, options => options.ExcludingMissingMembers());
        }

        [Fact]
        public async Task GetServiceBlueprints_InvalidId_ThrowsExceptionBadRequest()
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
            var serviceId = -2;

            // Mock
            List<ServiceBlueprint> queryResponse = [
                new ServiceBlueprint {
                    Id = 1,
                    AssociatedServiceId = serviceId,
                    Name = "Un nombre1",
                    Description = "Una descripción1",
                    DaysBeforeEvent = 20
                },
                new ServiceBlueprint {
                    Id = 2,
                    AssociatedServiceId = serviceId,
                    Name = "Un nombre2",
                    Description = "Una descripción2",
                    DaysBeforeEvent = 30
                },
                new ServiceBlueprint {
                    Id = 3,
                    AssociatedServiceId = serviceId + 1,
                    Name = "Un nombre3",
                    Description = "Una descripción3",
                    DaysBeforeEvent = 40
                }];
            mockQuery.Setup(q => q.GetServiceBlueprints(It.Is<int>(id => id == serviceId), It.IsAny<int>()))
                .ReturnsAsync(queryResponse);

            // ACT
            // ASSERT
            var action = () => service.GetServiceBlueprints(serviceId);
            await action.Should().ThrowAsync<ExceptionBadRequest>();

        }


        [Fact]
        public async Task GetServiceBlueprints_DBError_ThrowsException()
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
            var serviceId = 2;

            // Mock
            mockQuery.Setup(q => q.GetServiceBlueprints(It.Is<int>(id => id == serviceId), It.IsAny<int>()))
                .ThrowsAsync(new InvalidOperationException());

            // ACT
            // ASSERT
            var action = () => service.GetServiceBlueprints(serviceId);
            await action.Should().ThrowAsync<InvalidOperationException>();
        }

    }
}
