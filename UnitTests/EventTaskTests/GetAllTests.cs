using Application.DTOs.Request.EventTask;
using Domain.Entities;
using Domain.Enums;
using FluentAssertions;
using Moq;
using System.ComponentModel.DataAnnotations;

namespace UnitTests.EventTaskTests
{
    public class GetAllTests : EventTaskTests
    {
        [Fact]
        public async Task GetAllTasks_OrganizerNoFilters_CorrectResponse()
        {
            // ARRANGE
            var service = GetService(
                out var mockCommand,
                out var mockQuery,
                out var mockMapper,
                out var mockEventRequest);

            var userId = Guid.NewGuid();
            var filter = new EventTaskFilterRequest();
            var organizerRole = 1;

            // Response
            List<EventTask> queryRespose = [
                new EventTask
                {
                    Id = 1,
                    OrganizerId = userId,
                    EventId = 1,
                    BlueprintId = 5,
                    Name = "Una Tarea",
                    Description = "Una tarea de prueba",
                    DueDate = new DateTime(2026, 1, 20),
                    Status = StatusEnum.EnProgreso,
                    Result = "",
                    CreatedAt = new DateTime(2025, 10, 20, 12, 13, 34),
                    UpdatedAt = new DateTime(2025, 10, 20, 12, 13, 34)
                },
                new EventTask
                {
                    Id = 2,
                    OrganizerId = userId,
                    EventId = 1,
                    BlueprintId = 3,
                    Name = "Otra Tarea",
                    Description = "Otra tarea de prueba",
                    DueDate = new DateTime(2026, 2, 20),
                    Status = StatusEnum.EnProgreso,
                    Result = "",
                    CreatedAt = new DateTime(2025, 3, 20, 15, 54, 37),
                    UpdatedAt = new DateTime(2025, 3, 20, 15, 54, 37)
                },
                new EventTask
                {
                    Id = 3,
                    OrganizerId = Guid.NewGuid(),
                    EventId = 1,
                    BlueprintId = 3,
                    Name = "Otra Tarea",
                    Description = "Otra tarea de prueba",
                    DueDate = new DateTime(2026, 2, 20),
                    Status = StatusEnum.EnProgreso,
                    Result = "",
                    CreatedAt = new DateTime(2025, 3, 20, 15, 54, 37),
                    UpdatedAt = new DateTime(2025, 3, 20, 15, 54, 37)
                },
                new EventTask
                {
                    Id = 4,
                    OrganizerId = Guid.NewGuid(),
                    EventId = 1,
                    BlueprintId = 3,
                    Name = "Otra Tarea",
                    Description = "Otra tarea de prueba",
                    DueDate = new DateTime(2026, 2, 20),
                    Status = StatusEnum.EnProgreso,
                    Result = "",
                    CreatedAt = new DateTime(2025, 3, 20, 15, 54, 37),
                    UpdatedAt = new DateTime(2025, 3, 20, 15, 54, 37)
                }
            ];
            mockQuery.Setup(q => q.GetTasks(It.IsAny<Guid>(), It.IsAny<EventTaskFilterRequest>()))
                .ReturnsAsync(queryRespose.Where(t => t.OrganizerId == userId));

            // ACT
            var result = await service.GetAllTasks(userId, filter, organizerRole);

            // ASSERT
            result.Should().BeEquivalentTo(queryRespose.Where(t => t.OrganizerId == userId),
                options => options.ExcludingMissingMembers());

            result.Should().NotBeEquivalentTo(queryRespose.Where(t => t.OrganizerId != userId),
                options => options.ExcludingMissingMembers());
        }

        [Fact]
        public async Task GetAllTasks_OrganizerFullFilters_CorrectResponse()
        {
            // ARRANGE
            var service = GetService(
                out var mockCommand,
                out var mockQuery,
                out var mockMapper,
                out var mockEventRequest);

            var userId = Guid.NewGuid();
            var filter = new EventTaskFilterRequest
            {
                EventId = 1,
                DueDateFrom = new DateTime(2026, 1, 10),
                DueDateTo = new DateTime(2026, 3, 20),
                Name = "Tarea",
                Status = StatusEnum.EnProgreso
            };
            var organizerRole = 1;

            // Response
            List<EventTask> queryRespose = [
                new EventTask
                {
                    Id = 1,
                    OrganizerId = userId,
                    EventId = filter.EventId ?? 1,
                    BlueprintId = 5,
                    Name = "Una Tarea",
                    Description = "Una tarea de prueba",
                    DueDate = new DateTime(2026, 1, 20),
                    Status = StatusEnum.EnProgreso,
                    Result = "",
                    CreatedAt = new DateTime(2025, 10, 20, 12, 13, 34),
                    UpdatedAt = new DateTime(2025, 10, 20, 12, 13, 34)
                },
                new EventTask
                {
                    Id = 2,
                    OrganizerId = userId,
                    EventId = filter.EventId ?? 1,
                    BlueprintId = 3,
                    Name = "Otra Tarea",
                    Description = "Otra tarea de prueba",
                    DueDate = new DateTime(2026, 2, 20),
                    Status = StatusEnum.EnProgreso,
                    Result = "",
                    CreatedAt = new DateTime(2025, 3, 20, 15, 54, 37),
                    UpdatedAt = new DateTime(2025, 3, 20, 15, 54, 37)
                },
                new EventTask
                {
                    Id = 6,
                    OrganizerId = userId,
                    EventId = filter.EventId ?? 1,
                    BlueprintId = 3,
                    Name = "Otra Tarea",
                    Description = "Otra tarea de prueba",
                    DueDate = new DateTime(2026, 5, 20),
                    Status = StatusEnum.EnProgreso,
                    Result = "",
                    CreatedAt = new DateTime(2025, 3, 20, 15, 54, 37),
                    UpdatedAt = new DateTime(2025, 3, 20, 15, 54, 37)
                },
                new EventTask
                {
                    Id = 7,
                    OrganizerId = userId,
                    EventId = filter.EventId ?? 1,
                    BlueprintId = 3,
                    Name = "Una no task",
                    Description = "Otra tarea de prueba",
                    DueDate = new DateTime(2026, 2, 20),
                    Status = StatusEnum.EnProgreso,
                    Result = "",
                    CreatedAt = new DateTime(2025, 3, 20, 15, 54, 37),
                    UpdatedAt = new DateTime(2025, 3, 20, 15, 54, 37)
                },
                new EventTask
                {
                    Id = 3,
                    OrganizerId = Guid.NewGuid(),
                    EventId = 1,
                    BlueprintId = 3,
                    Name = "Otra Tarea",
                    Description = "Otra tarea de prueba",
                    DueDate = new DateTime(2026, 2, 20),
                    Status = StatusEnum.EnProgreso,
                    Result = "",
                    CreatedAt = new DateTime(2025, 3, 20, 15, 54, 37),
                    UpdatedAt = new DateTime(2025, 3, 20, 15, 54, 37)
                },
                new EventTask
                {
                    Id = 4,
                    OrganizerId = Guid.NewGuid(),
                    EventId = 1,
                    BlueprintId = 3,
                    Name = "Otra Tarea",
                    Description = "Otra tarea de prueba",
                    DueDate = new DateTime(2026, 2, 20),
                    Status = StatusEnum.EnProgreso,
                    Result = "",
                    CreatedAt = new DateTime(2025, 3, 20, 15, 54, 37),
                    UpdatedAt = new DateTime(2025, 3, 20, 15, 54, 37)
                }
            ];
            mockQuery.Setup(q => q.GetTasks(It.IsAny<Guid>(), It.IsAny<EventTaskFilterRequest>()))
                .ReturnsAsync(queryRespose.Where(t => Filter(filter, t) && t.OrganizerId == userId));
            
            // ACT
            var result = await service.GetAllTasks(userId, filter, organizerRole);

            // ASSERT
            result.Should().BeEquivalentTo(queryRespose.Slice(0, 2),
                options => options.ExcludingMissingMembers());

            result.Should().NotBeEquivalentTo(queryRespose.Slice(2, 4),
                options => options.ExcludingMissingMembers());
        }


        [Fact]
        public async Task GetAllTasks_AdminNoFilters_CorrectResponse()
        {
            // ARRANGE
            var service = GetService(
                out var mockCommand,
                out var mockQuery,
                out var mockMapper,
                out var mockEventRequest);

            var userId = Guid.NewGuid();
            var filter = new EventTaskFilterRequest();
            var organizerRole = 2;

            // Response
            List<EventTask> queryRespose = [
                new EventTask
                {
                    Id = 1,
                    OrganizerId = userId,
                    EventId = 1,
                    BlueprintId = 5,
                    Name = "Una Tarea",
                    Description = "Una tarea de prueba",
                    DueDate = new DateTime(2026, 1, 20),
                    Status = StatusEnum.EnProgreso,
                    Result = "",
                    CreatedAt = new DateTime(2025, 10, 20, 12, 13, 34),
                    UpdatedAt = new DateTime(2025, 10, 20, 12, 13, 34)
                },
                new EventTask
                {
                    Id = 2,
                    OrganizerId = userId,
                    EventId = 1,
                    BlueprintId = 3,
                    Name = "Otra Tarea",
                    Description = "Otra tarea de prueba",
                    DueDate = new DateTime(2026, 2, 20),
                    Status = StatusEnum.EnProgreso,
                    Result = "",
                    CreatedAt = new DateTime(2025, 3, 20, 15, 54, 37),
                    UpdatedAt = new DateTime(2025, 3, 20, 15, 54, 37)
                },
                new EventTask
                {
                    Id = 3,
                    OrganizerId = Guid.NewGuid(),
                    EventId = 1,
                    BlueprintId = 3,
                    Name = "Otra Tarea",
                    Description = "Otra tarea de prueba",
                    DueDate = new DateTime(2026, 2, 20),
                    Status = StatusEnum.EnProgreso,
                    Result = "",
                    CreatedAt = new DateTime(2025, 3, 20, 15, 54, 37),
                    UpdatedAt = new DateTime(2025, 3, 20, 15, 54, 37)
                },
                new EventTask
                {
                    Id = 4,
                    OrganizerId = Guid.NewGuid(),
                    EventId = 1,
                    BlueprintId = 3,
                    Name = "Otra Tarea",
                    Description = "Otra tarea de prueba",
                    DueDate = new DateTime(2026, 2, 20),
                    Status = StatusEnum.EnProgreso,
                    Result = "",
                    CreatedAt = new DateTime(2025, 3, 20, 15, 54, 37),
                    UpdatedAt = new DateTime(2025, 3, 20, 15, 54, 37)
                }
            ];
            mockQuery.Setup(q => q.GetTasks(It.IsAny<EventTaskFilterRequest>()))
                .ReturnsAsync(queryRespose);

            // ACT
            var result = await service.GetAllTasks(userId, filter, organizerRole);

            // ASSERT
            result.Should().BeEquivalentTo(queryRespose,
                options => options.ExcludingMissingMembers());

            result.Should().NotBeEmpty();
        }


        [Fact]
        public async Task GetAllTasks_AdminFullFilters_CorrectResponse()
        {
            // ARRANGE
            var service = GetService(
                out var mockCommand,
                out var mockQuery,
                out var mockMapper,
                out var mockEventRequest);

            var userId = Guid.NewGuid();
            var filter = new EventTaskFilterRequest();
            var organizerRole = 2;

            // Response
            List<EventTask> queryRespose = [
                new EventTask
                {
                    Id = 1,
                    OrganizerId = userId,
                    EventId = filter.EventId ?? 1,
                    BlueprintId = 5,
                    Name = "Una Tarea",
                    Description = "Una tarea de prueba",
                    DueDate = new DateTime(2026, 1, 20),
                    Status = StatusEnum.EnProgreso,
                    Result = "",
                    CreatedAt = new DateTime(2025, 10, 20, 12, 13, 34),
                    UpdatedAt = new DateTime(2025, 10, 20, 12, 13, 34)
                },
                new EventTask
                {
                    Id = 2,
                    OrganizerId = userId,
                    EventId = filter.EventId ?? 1,
                    BlueprintId = 3,
                    Name = "Otra Tarea",
                    Description = "Otra tarea de prueba",
                    DueDate = new DateTime(2026, 2, 20),
                    Status = StatusEnum.EnProgreso,
                    Result = "",
                    CreatedAt = new DateTime(2025, 3, 20, 15, 54, 37),
                    UpdatedAt = new DateTime(2025, 3, 20, 15, 54, 37)
                },
                new EventTask
                {
                    Id = 6,
                    OrganizerId = userId,
                    EventId = filter.EventId ?? 1,
                    BlueprintId = 3,
                    Name = "Otra Tarea",
                    Description = "Otra tarea de prueba",
                    DueDate = new DateTime(2026, 5, 20),
                    Status = StatusEnum.EnProgreso,
                    Result = "",
                    CreatedAt = new DateTime(2025, 3, 20, 15, 54, 37),
                    UpdatedAt = new DateTime(2025, 3, 20, 15, 54, 37)
                },
                new EventTask
                {
                    Id = 7,
                    OrganizerId = userId,
                    EventId = filter.EventId ?? 1,
                    BlueprintId = 3,
                    Name = "Una no task",
                    Description = "Otra tarea de prueba",
                    DueDate = new DateTime(2026, 2, 20),
                    Status = StatusEnum.EnProgreso,
                    Result = "",
                    CreatedAt = new DateTime(2025, 3, 20, 15, 54, 37),
                    UpdatedAt = new DateTime(2025, 3, 20, 15, 54, 37)
                },
                new EventTask
                {
                    Id = 3,
                    OrganizerId = Guid.NewGuid(),
                    EventId = 1,
                    BlueprintId = 3,
                    Name = "Otra Tarea",
                    Description = "Otra tarea de prueba",
                    DueDate = new DateTime(2026, 2, 20),
                    Status = StatusEnum.EnProgreso,
                    Result = "",
                    CreatedAt = new DateTime(2025, 3, 20, 15, 54, 37),
                    UpdatedAt = new DateTime(2025, 3, 20, 15, 54, 37)
                },
                new EventTask
                {
                    Id = 4,
                    OrganizerId = Guid.NewGuid(),
                    EventId = 1,
                    BlueprintId = 3,
                    Name = "Otra Tarea",
                    Description = "Otra tarea de prueba",
                    DueDate = new DateTime(2026, 2, 20),
                    Status = StatusEnum.EnProgreso,
                    Result = "",
                    CreatedAt = new DateTime(2025, 3, 20, 15, 54, 37),
                    UpdatedAt = new DateTime(2025, 3, 20, 15, 54, 37)
                }
            ];
            mockQuery.Setup(q => q.GetTasks(It.IsAny<EventTaskFilterRequest>()))
                .ReturnsAsync(queryRespose.Where(t => Filter(filter, t)));

            // ACT
            var result = await service.GetAllTasks(userId, filter, organizerRole);

            // ASSERT
            result.Should().BeEquivalentTo(queryRespose.Where(t => Filter(filter, t)),
                options => options.ExcludingMissingMembers());

            result.Should().NotBeEquivalentTo(queryRespose.Where(t => !Filter(filter, t)),
                options => options.ExcludingMissingMembers());
        }

        [Fact]
        public async Task GetAllTasks_DBError_ThrowException()
        {
            // ARRANGE
            var service = GetService(
                out var mockCommand,
                out var mockQuery,
                out var mockMapper,
                out var mockEventRequest);

            var userId = Guid.NewGuid();
            var filter = new EventTaskFilterRequest();
            var organizerRole = 1;

            // Response
            mockQuery.Setup(q => q.GetTasks(It.IsAny<Guid>(), It.IsAny<EventTaskFilterRequest>()))
                .ThrowsAsync(new InvalidOperationException("Error en la base de datos"));

            // ACT
            var action = () => service.GetAllTasks(userId, filter, organizerRole);

            // ASSERT
            await action.Should().ThrowAsync<InvalidOperationException>("Error en la base de datos");
        }

        

        private static bool Filter(EventTaskFilterRequest filter, EventTask t)
        {

            if (filter.EventId.HasValue && t.EventId != filter.EventId)
                return false;

            if (!string.IsNullOrEmpty(filter.Name) && !t.Name.Contains(filter.Name))
                return false;

            if (filter.DueDateFrom.HasValue && t.DueDate < filter.DueDateFrom)
                return false;

            if (filter.DueDateTo.HasValue && t.DueDate > filter.DueDateTo)
                return false;

            if (filter.Status.HasValue && t.Status != filter.Status)
                return false;

            return true;
        }
    }
}
