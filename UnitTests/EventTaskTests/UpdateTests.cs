using Application.DTOs.Request.EventTask;
using Domain.Entities;
using Domain.Enums;
using FluentAssertions;
using Moq;
using System.ComponentModel.DataAnnotations;

namespace UnitTests.EventTaskTests
{
    public class UpdateTests : EventTaskTests
    {
        [Fact]
        public async Task Update_HappyPath_ReturnsUpdateResponse()
        {
            // ARRANGE
            var service = GetService(
                out _,
                out var mockQuery,
                out var mockMapper,
                out _);

            // Request
            var taskId = 2;
            var taskUpdate = new EventTaskUpdate
            {
                Name = "Nuevo nombre",
                Description = "Nueva descripción",
                DueDate = new DateTime(2026, 3, 3, 3, 3, 3),
                Status = StatusEnum.Completada,
                Result = "Un resultado",
                GoogleTaskId = "Un GoogleId"
            };

            // Mock setup
            var queryResult = new EventTask
            {
                Id = taskId,
                Name = "Una Tarea",
                OrganizerId = Guid.NewGuid(),
                EventId = 3,
                DueDate = new DateTime(2026, 2, 2, 2, 2, 2),
                Status = StatusEnum.Pendiente,
                Result = "",
                CreatedAt = new DateTime(2025, 12, 12),
                UpdatedAt = new DateTime(2025, 12, 12)
            };
            mockQuery.Setup(q => q.GetById(It.Is<int>(id => id == taskId)))
                .ReturnsAsync(queryResult);

            var updatedTask = new EventTask
            {
                Id = queryResult.Id,
                Name = taskUpdate.Name ?? queryResult.Name,
                OrganizerId = queryResult.OrganizerId,
                EventId = queryResult.EventId,
                Description = taskUpdate.Description ?? queryResult.Description,
                DueDate = taskUpdate.DueDate ?? queryResult.DueDate,
                Status = taskUpdate.Status ?? queryResult.Status,
                Result = taskUpdate.Result ?? queryResult.Result,
                GoogleTaskId = taskUpdate.GoogleTaskId ?? queryResult.GoogleTaskId,
                CreatedAt = queryResult.CreatedAt,
                UpdatedAt = new DateTime(2025, 12, 13)
            };

            // ACT
            var isValid = Validator.TryValidateObject(taskUpdate, new ValidationContext(taskUpdate), [], true);
            var result = await service.Update(taskId, taskUpdate);

            // ASSERT
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(updatedTask, options => options
                .ExcludingMissingMembers()
                .Excluding(t => t.UpdatedAt));
            result.Should().BeEquivalentTo(taskUpdate, options => options.ExcludingMissingMembers());

            isValid.Should().BeTrue();
        }
        

        [Fact]
        public async Task Update_EmptyUpdate_ReturnsUpdateResponse()
        {
            // ARRANGE
            var service = GetService(
                out _,
                out var mockQuery,
                out var mockMapper,
                out _);

            // Request
            var taskId = 2;
            var taskUpdate = new EventTaskUpdate();

            // Mock setup
            var queryResult = new EventTask
            {
                Id = taskId,
                Name = "Una Tarea",
                OrganizerId = Guid.NewGuid(),
                EventId = 3,
                DueDate = new DateTime(2026, 2, 2, 2, 2, 2),
                Status = StatusEnum.Pendiente,
                Result = "",
                CreatedAt = new DateTime(2025, 12, 12),
                UpdatedAt = new DateTime(2025, 12, 12)
            };
            mockQuery.Setup(q => q.GetById(It.Is<int>(id => id == taskId)))
                .ReturnsAsync(queryResult);

            var updatedTask = new EventTask
            {
                Id = queryResult.Id,
                Name = queryResult.Name,
                OrganizerId = queryResult.OrganizerId,
                EventId = queryResult.EventId,
                Description = queryResult.Description,
                DueDate = queryResult.DueDate,
                Status = queryResult.Status,
                Result = queryResult.Result,
                GoogleTaskId = queryResult.GoogleTaskId,
                CreatedAt = queryResult.CreatedAt,
                UpdatedAt = new DateTime(2025, 12, 13)
            };

            // ACT
            var isValid = Validator.TryValidateObject(taskUpdate, new ValidationContext(taskUpdate), [], true);
            var result = await service.Update(taskId, taskUpdate);

            // ASSERT
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(updatedTask, options => options
                .ExcludingMissingMembers()
                .Excluding(t => t.UpdatedAt));

            isValid.Should().BeFalse();
        }


        [Fact]
        public async Task Update_TaskNotFound_ThrowsExceptionNotFound()
        {
            // ARRANGE
            var service = GetService(
                out _,
                out var mockQuery,
                out var mockMapper,
                out _);

            // Request
            var taskId = 2;
            var taskUpdate = new EventTaskUpdate
            {
                Name = "Nuevo nombre",
                Description = "Nueva descripción",
                DueDate = new DateTime(2026, 3, 3, 3, 3, 3),
                Status = StatusEnum.Completada,
                Result = "Un resultado",
                GoogleTaskId = "Un GoogleId"
            };

            // Mock setup
            EventTask? queryResult = null;
            mockQuery.Setup(q => q.GetById(It.Is<int>(id => id == taskId)))
                .ReturnsAsync(queryResult);

            // ACT
            // ASSERT
            var action = () => service.Update(taskId, taskUpdate);
            await action.Should().ThrowAsync<KeyNotFoundException>();
        }


        [Fact]
        public async Task Update_DBError_ThrowsException()
        {
            // ARRANGE
            var service = GetService(
                out _,
                out var mockQuery,
                out var mockMapper,
                out _);

            // Request
            var taskId = 2;
            var taskUpdate = new EventTaskUpdate
            {
                Name = "Nuevo nombre",
                Description = "Nueva descripción",
                DueDate = new DateTime(2026, 3, 3, 3, 3, 3),
                Status = StatusEnum.Completada,
                Result = "Un resultado",
                GoogleTaskId = "Un GoogleId"
            };

            // Mock setup
            var queryResult = new EventTask
            {
                Id = taskId,
                Name = "Una Tarea",
                OrganizerId = Guid.NewGuid(),
                EventId = 3,
                DueDate = new DateTime(2026, 2, 2, 2, 2, 2),
                Status = StatusEnum.Pendiente,
                Result = "",
                CreatedAt = new DateTime(2025, 12, 12),
                UpdatedAt = new DateTime(2025, 12, 12)
            };
            mockQuery.Setup(q => q.GetById(It.Is<int>(id => id == taskId)))
                .ThrowsAsync(new InvalidOperationException("Error en la base de datos"));

            // ACT
            // ASSERT
            var action = () => service.Update(taskId, taskUpdate);
            await action.Should().ThrowAsync<InvalidOperationException>("Error en la base de datos");
        }

    }
}
