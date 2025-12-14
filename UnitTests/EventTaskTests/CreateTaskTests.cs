using Application.DTOs;
using Application.DTOs.External;
using Application.DTOs.Request.EventTask;
using Application.Exceptions;
using Application.Interfaces;
using Application.Interfaces.IHttpApi;
using Application.Interfaces.IMappers;
using Application.Mappers;
using Application.UseCases;
using Domain.Entities;
using FluentAssertions;
using Moq;
using System.ComponentModel.DataAnnotations;

namespace UnitTests.EventTaskTests
{
    public class CreateTaskTests : EventTaskTests
    {
        [Fact]
        public async Task CreateEventTask_CorrectCreation_ReturnsCreateResponse()
        {
            // ARRANGE
            // Service
            var service = GetService(
                out var mockCommand,
                out _,
                out _,
                out var mockEventRequest);

            // Request
            var organizerId = Guid.NewGuid();
            var taskId = 1;
            var eventId = 1;

            var request = new EventTaskRequest
            {
                EventId = eventId,
                Name = "Una Tarea",
                Description = "Una tarea de prueba",
                DueDate = DateTime.Now.AddDays(20)
            };

            // Mock setup
            var eventResponse = new EventResponse
            {
                Id = eventId,
                OrganizerId = organizerId,
                EventDate = DateTime.Now.AddDays(90),
                EventType = new IdResponse { Id = 1 },
                Contracts = []
            };
            mockEventRequest
                .Setup(r => r.GetEvent(It.IsAny<int>()))
                .ReturnsAsync(eventResponse);

            mockCommand.Setup(c => c.InsertEventTask(It.IsAny<EventTask>()))
                .Callback<EventTask>(et =>
                {
                    et.Id = taskId;
                });

            // ACT
            var result = await service.CreateEventTask(organizerId, request);
            var isValid = Validator.TryValidateObject(request, new ValidationContext(request), [], true);

            // ASSERT
            result.Id.Should().Be(taskId);
            result.EventId.Should().Be(request.EventId);
            result.Name.Should().Be(request.Name);
            result.Description.Should().Be(request.Description);
            result.DueDate.Should().Be(request.DueDate);

            isValid.Should().BeTrue();
        }

        [Fact]
        public async Task CreateEventTask_DateSoonerThanNow_ThrowsExceptionBadRequest()
        {
            // ARRANGE
            // Service
            var service = GetService(
                out _,
                out _,
                out _,
                out _);

            // Request
            var organizerId = Guid.NewGuid();
            var eventId = 1;
            var request = new EventTaskRequest()
            {
                EventId = eventId,
                Name = "Una Tarea",
                Description = "Una tarea de prueba",
                DueDate = DateTime.Now.AddDays(-1)
            };

            // ACT
            // ASSERT
            var action = () => service.CreateEventTask(organizerId, request);
            await action.Should().ThrowAsync<ExceptionBadRequest>();
        }

        [Fact]
        public async Task CreateEventTask_EventNotFound_ThrowsExceptionNotFound()
        {
            // ARRANGE
            // Service
            var service = GetService(
                out _,
                out _,
                out _,
                out var mockEventRequest);

            // Request
            var organizerId = Guid.NewGuid();
            var eventId = 1;
            var request = new EventTaskRequest()
            {
                EventId = eventId,
                Name = "Una Tarea",
                Description = "Una tarea de prueba",
                DueDate = DateTime.Now.AddDays(40)
            };

            // Mock setup
            mockEventRequest
                .Setup(r => r.GetEvent(It.IsAny<int>()))
                .ReturnsAsync((EventResponse?)null);

            // ACT
            // ASSERT
            var action = () => service.CreateEventTask(organizerId, request);
            await action.Should().ThrowAsync<ExceptionNotFound>();

            mockEventRequest.Verify(r => r.GetEvent(It.IsAny<int>()), Times.Once);
        }

        [Fact]
        public async Task CreateEventTask_EventNotOwned_ThrowsExceptionForbidden()
        {
            // ARRANGE
            // Service
            var service = GetService(
                out _,
                out _,
                out _,
                out var mockEventRequest);

            // Request
            var organizerId = Guid.NewGuid();
            var eventId = 1;
            var request = new EventTaskRequest()
            {
                EventId = eventId,
                Name = "Una Tarea",
                Description = "Una tarea de prueba",
                DueDate = DateTime.Now.AddDays(40)
            };

            // Mock setup
            var eventResponse = new EventResponse
            {
                OrganizerId = Guid.NewGuid(),
                EventDate = DateTime.Now.AddDays(90),
                EventType = new IdResponse { Id = 1 },
                Contracts = []
            };

            mockEventRequest
                .Setup(r => r.GetEvent(eventId))
                .ReturnsAsync(eventResponse);

            // ACT
            // ASSERT
            var action = () => service.CreateEventTask(organizerId, request);
            await action.Should().ThrowAsync<ExceptionForbidden>();
        }

        [Fact]
        public async Task CreateEventTask_DataBaseError_ThrowsException()
        {
            // ARRANGE
            // Service
            var service = GetService(
                out var mockCommand,
                out _,
                out _,
                out var mockEventRequest);

            // Request
            var organizerId = Guid.NewGuid();
            var eventId = 1;

            var request = new EventTaskRequest
            {
                EventId = eventId,
                Name = "Una Tarea",
                Description = "Una tarea de prueba",
                DueDate = DateTime.Now.AddDays(20)
            };

            // Mock setup
            var eventResponse = new EventResponse
            {
                Id = eventId,
                OrganizerId = organizerId,
                EventDate = DateTime.Now.AddDays(90),
                EventType = new IdResponse { Id = 1 },
                Contracts = []
            };
            mockEventRequest
                .Setup(r => r.GetEvent(eventId))
                .ReturnsAsync(eventResponse);

            mockCommand.Setup(c => c.InsertEventTask(It.IsAny<EventTask>()))
                .Callback<EventTask>(et => throw new Exception());

            // ACT
            // ASSERT
            var action = () => service.CreateEventTask(organizerId, request);
            await action.Should().ThrowAsync<Exception>();
        }
    }
}
