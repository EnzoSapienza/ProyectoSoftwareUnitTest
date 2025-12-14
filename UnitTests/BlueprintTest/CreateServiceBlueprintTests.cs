using Application.DTOs;
using Application.DTOs.Request.Blueprint;
using Application.Exceptions;
using Domain.Entities;
using FluentAssertions;
using Moq;

namespace UnitTests.BlueprintTest
{
    public class CreateServiceBlueprintTests : BlueprintTests
    {
        [Fact]
        public async Task CreateServiceBlueprint_HappyPath_CorrectResponse()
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

            var userRole = 2;
            var request = new CreateBlueprintRequest
            {
                AssociatedResourceId = 1,
                BlueprintsData = [
                    new BlueprintRequest {
                        Name = "Una tarea",
                        Description = "Es una tarea",
                        DaysBeforeEvent = 40
                    },
                    new BlueprintRequest {
                        Name = "Otra tarea",
                        Description = "Es otra tarea",
                        DaysBeforeEvent = 50
                    },
                    new BlueprintRequest {
                        Name = "Yet Another Task",
                        Description = "Sí lo puse en ingles",
                        DaysBeforeEvent = 30
                    }]
            };

            // Mock
            mockServiceRequest.Setup(r => r.GetServiceById(It.Is<int>(id => id == request.AssociatedResourceId)))
                .ReturnsAsync(new IdResponse { Id = 1 });

            // ACT
            var result = await service.CreateServiceBlueprint(request, userRole);

            // ASSERT
            result.Should().BeEquivalentTo(request.BlueprintsData, options => options.ExcludingMissingMembers());
        }

        [Fact]
        public async Task CreateServiceBlueprint_NotAsmin_ThrowExceptionBadRequest()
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

            var userRole = 1;
            var request = new CreateBlueprintRequest
            {
                AssociatedResourceId = 1,
                BlueprintsData = [
                    new BlueprintRequest {
                        Name = "Una tarea",
                        Description = "Es una tarea",
                        DaysBeforeEvent = 40
                    },
                    new BlueprintRequest {
                        Name = "Otra tarea",
                        Description = "Es otra tarea",
                        DaysBeforeEvent = 50
                    },
                    new BlueprintRequest {
                        Name = "Yet Another Task",
                        Description = "Sí lo puse en ingles",
                        DaysBeforeEvent = 30
                    }]
            };

            // Mock
            mockServiceRequest.Setup(r => r.GetServiceById(It.Is<int>(id => id == request.AssociatedResourceId)))
                .ReturnsAsync(new IdResponse { Id = 1 });

            // ACT
            // ASSERT
            var action = () => service.CreateServiceBlueprint(request, userRole);
            await action.Should().ThrowAsync<ExceptionBadRequest>();
        }

        [Fact]
        public async Task CreateServiceBlueprint_DBError_ThrowException()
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

            var userRole = 2;
            var request = new CreateBlueprintRequest
            {
                AssociatedResourceId = 1,
                BlueprintsData = [
                    new BlueprintRequest {
                        Name = "Una tarea",
                        Description = "Es una tarea",
                        DaysBeforeEvent = 40
                    },
                    new BlueprintRequest {
                        Name = "Otra tarea",
                        Description = "Es otra tarea",
                        DaysBeforeEvent = 50
                    },
                    new BlueprintRequest {
                        Name = "Yet Another Task",
                        Description = "Sí lo puse en ingles",
                        DaysBeforeEvent = 30
                    }]
            };

            // Mock
            mockCommand.Setup(c => c.AddRangeAsync(It.IsAny<IEnumerable<ServiceBlueprint>>()))
                .ThrowsAsync(new InvalidOperationException("Error de la base de datos."));
            mockServiceRequest.Setup(r => r.GetServiceById(It.Is<int>(id => id == request.AssociatedResourceId)))
                .ReturnsAsync(new IdResponse { Id = 1 });

            // ACT
            // ASSERT
            var action = async () => await service.CreateServiceBlueprint(request, userRole);
            await action.Should().ThrowAsync<InvalidOperationException>("Error de la base de datos.");
        }

        [Fact]
        public async Task CreateServiceBlueprint_NotFound_ThrowExceptionNotFound()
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

            var userRole = 2;
            var request = new CreateBlueprintRequest
            {
                AssociatedResourceId = 1,
                BlueprintsData = [
                    new BlueprintRequest {
                        Name = "Una tarea",
                        Description = "Es una tarea",
                        DaysBeforeEvent = 40
                    },
                    new BlueprintRequest {
                        Name = "Otra tarea",
                        Description = "Es otra tarea",
                        DaysBeforeEvent = 50
                    },
                    new BlueprintRequest {
                        Name = "Yet Another Task",
                        Description = "Sí lo puse en ingles",
                        DaysBeforeEvent = 30
                    }]
            };

            // Mock
            mockServiceRequest.Setup(r => r.GetServiceById(It.Is<int>(id => id == request.AssociatedResourceId)))
                .ReturnsAsync((IdResponse?)null);

            // ACT
            // ASSERT
            var action = () => service.CreateServiceBlueprint(request, userRole);
            await action.Should().ThrowAsync<ExceptionNotFound>();
        }
    
    }
}
