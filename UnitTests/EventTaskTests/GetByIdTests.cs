using Application.DTOs.Response.EventTask;
using Application.Exceptions;
using Domain.Entities;
using Domain.Enums;
using FluentAssertions;
using Moq;

namespace UnitTests.EventTaskTests
{
    public class GetByIdTests : EventTaskTests
    {
        [Fact]
        public async Task GetEventTaskById_HappyPath_ReturnsTaskResponse()
        {
            // ARRANGE
            // Service
            var service = GetService(
                out _,
                out var mockQuery,
                out var mapper,
                out _);

            // Request
            var organizerId = Guid.NewGuid();
            var taskId = 3;
            var queryResponse = new EventTask
            {
                Id = taskId,
                OrganizerId = organizerId,
                EventId = 1,
                BlueprintId = 5,
                Name = "Una Tarea",
                Description = "Una tarea de prueba",
                DueDate = new DateTime(2026, 1, 20),
                Status = StatusEnum.EnProgreso,
                Result = "",
                CreatedAt = new DateTime(2025, 10, 20, 12, 13, 34),
                UpdatedAt = new DateTime(2025, 10, 20, 12, 13, 34)
            };

            // Mocks
            mockQuery.Setup(q => q.GetEventTaskById(It.Is<int>(id => id == taskId)))
                .ReturnsAsync(queryResponse);

            // Result
            var expectedResult = new EventTaskResponse
            {
                Id = queryResponse.Id,
                EventId = queryResponse.EventId,
                BlueprintId = queryResponse.BlueprintId,
                Name = queryResponse.Name,
                Description = queryResponse.Description,
                DueDate = queryResponse.DueDate,
                Status = queryResponse.Status,
                Result = queryResponse.Result,
                CreatedAt = queryResponse.CreatedAt,
                UpdatedAt = queryResponse.UpdatedAt
            };


            // ACT
            var result = await service.GetEventTaskById(taskId, organizerId);

            // ASSERT
            result.Should().BeEquivalentTo(expectedResult);
            result.Should().BeEquivalentTo(queryResponse, options => options.ExcludingMissingMembers());
            mapper.Should();
        }
    
        [Fact]
        public async Task GetEventTaskById_TaskWithBlueprint_ReturnsTaskResponse()
        {
            // ARRANGE
            // Service
            var service = GetService(
                out _,
                out var mockQuery,
                out var mapper,
                out _);

            // Request
            var organizerId = Guid.NewGuid();
            var taskId = 3;
            var queryResponse = new EventTask
            {
                Id = taskId,
                OrganizerId = organizerId,
                EventId = 1,
                BlueprintId = 5,
                Name = "Una Tarea",
                Description = "Una tarea de prueba",
                DueDate = new DateTime(2026, 1, 20),
                Status = StatusEnum.EnProgreso,
                Result = "",
                CreatedAt = new DateTime(2025, 10, 20, 12, 13, 34),
                UpdatedAt = new DateTime(2025, 10, 20, 12, 13, 34),

                Blueprint = new EventBlueprint {
                    AssociatedTypeId = 1,
                    Name = "Una Tarea",
                    Description = "Una tarea de prueba"
                }
            };

            // Mocks
            mockQuery.Setup(q => q.GetEventTaskById(It.Is<int>(id => id == taskId)))
                .ReturnsAsync(queryResponse);

            // Result
            var expectedResult = new EventTaskResponse
            {
                Id = queryResponse.Id,
                EventId = queryResponse.EventId,
                BlueprintId = queryResponse.BlueprintId,
                Name = queryResponse.Name,
                Description = queryResponse.Description,
                DueDate = queryResponse.DueDate,
                Status = queryResponse.Status,
                Result = queryResponse.Result,
                CreatedAt = queryResponse.CreatedAt,
                UpdatedAt = queryResponse.UpdatedAt
            };


            // ACT
            var result = await service.GetEventTaskById(taskId, organizerId);

            // ASSERT
            result.Should().BeEquivalentTo(expectedResult);
            result.Should().BeEquivalentTo(queryResponse, options => options.ExcludingMissingMembers());
            mapper.Should();
        }
    

        [Fact]
        public async Task GetEventTaskById_NegativeId_ThrowsExceptionBadRequest()
        {
            // ARRANGE
            // Service
            var service = GetService(
                out _,
                out var mockQuery,
                out _,
                out _);

            // Request
            var organizerId = Guid.NewGuid();
            var taskId = -3;
            var queryResponse = new EventTask
            {
                Id = taskId,
                OrganizerId = organizerId,
                EventId = 1,
                BlueprintId = 5,
                Name = "Una Tarea",
                Description = "Una tarea de prueba",
                DueDate = new DateTime(2026, 1, 20),
                Status = StatusEnum.EnProgreso,
                Result = "",
                CreatedAt = new DateTime(2025, 10, 20, 12, 13, 34),
                UpdatedAt = new DateTime(2025, 10, 20, 12, 13, 34),

            };

            // Mocks
            mockQuery.Setup(q => q.GetEventTaskById(It.Is<int>(id => id == taskId)))
                .ReturnsAsync(queryResponse);

            // Result
            var expectedResult = new EventTaskResponse
            {
                Id = queryResponse.Id,
                EventId = queryResponse.EventId,
                BlueprintId = queryResponse.BlueprintId,
                Name = queryResponse.Name,
                Description = queryResponse.Description,
                DueDate = queryResponse.DueDate,
                Status = queryResponse.Status,
                Result = queryResponse.Result,
                CreatedAt = queryResponse.CreatedAt,
                UpdatedAt = queryResponse.UpdatedAt
            };


            // ACT
            // ASSERT
            var action = () => service.GetEventTaskById(taskId, organizerId);
            await action.Should().ThrowAsync<ExceptionBadRequest>();
        }

        [Fact]
        public async Task GetEventTaskById_TaskNotFound_ThrowsExceptionNotFound()
        {
            // ARRANGE
            // Service
            var service = GetService(
                out _,
                out var mockQuery,
                out _,
                out _);

            // Request
            var organizerId = Guid.NewGuid();
            var taskId = 3;
            EventTask? queryResponse = default;

            // Mocks
            mockQuery.Setup(q => q.GetEventTaskById(It.Is<int>(id => id == taskId)))
                .ReturnsAsync(queryResponse);

            // ACT
            // ASSERT
            var action = () => service.GetEventTaskById(taskId, organizerId);
            await action.Should().ThrowAsync<ExceptionNotFound>();
        }

        [Fact]
        public async Task GetEventTaskById_TaskNotOwned_ThrowsExceptionForbidden()
        {
            // ARRANGE
            // Service
            var service = GetService(
                out _,
                out var mockQuery,
                out _,
                out _);

            // Request
            var organizerId = Guid.NewGuid();
            var otherOrganizerId = Guid.NewGuid();
            var taskId = 3;
            var queryResponse = new EventTask
            {
                Id = taskId,
                OrganizerId = otherOrganizerId,
                EventId = 1,
                BlueprintId = 5,
                Name = "Una Tarea",
                Description = "Una tarea de prueba",
                DueDate = new DateTime(2026, 1, 20),
                Status = StatusEnum.EnProgreso,
                Result = "",
                CreatedAt = new DateTime(2025, 10, 20, 12, 13, 34),
                UpdatedAt = new DateTime(2025, 10, 20, 12, 13, 34),

            };

            // Mocks
            mockQuery.Setup(q => q.GetEventTaskById(It.Is<int>(id => id == taskId)))
                .ReturnsAsync(queryResponse);

            // ACT
            // ASSERT
            var action = () => service.GetEventTaskById(taskId, organizerId);
            await action.Should().ThrowAsync<ExceptionForbidden>();
        }

        [Fact]
        public async Task GetEventTaskById_DbError_ThrowsException()
        {
            // ARRANGE
            // Service
            var service = GetService(
                out _,
                out var mockQuery,
                out _,
                out _);

            // Request
            var organizerId = Guid.NewGuid();
            var otherOrganizerId = Guid.NewGuid();
            var taskId = 3;

            // Mocks
            mockQuery.Setup(q => q.GetEventTaskById(It.Is<int>(id => id == taskId)))
                .ThrowsAsync(new InvalidOperationException("Error en la base de datos"));

            // ACT
            // ASSERT
            var action = () => service.GetEventTaskById(taskId, organizerId);
            await action.Should().ThrowAsync<InvalidOperationException>("Error en la base de datos");
        }
    }
}
