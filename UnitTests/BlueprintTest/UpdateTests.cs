using Application.DTOs.Request.Blueprint;
using Application.Exceptions;
using Domain.Entities;
using FluentAssertions;
using Moq;
using System.ComponentModel.DataAnnotations;

namespace UnitTests.BlueprintTest
{
    public class UpdateTests : BlueprintTests
    {
        [Fact]
        public async Task UpdateBlueprint_UpdateEventBlueprint_CorrectRespose()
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
            var blueprintId = 1;
            var userRole = 2;
            var request = new UpdateBlueprintRequest
            {
                Name = "Nuevo nombre",
                Description = "Nueva descripción",
                DaysBeforeEvent = 20
            };

            // Mock
            var queryResponse = new EventBlueprint
            {
                Id = blueprintId,
                Name = "Nombre viejo",
                Description = "Descripción vieja",
                AssociatedTypeId = 1,
                DaysBeforeEvent = 14
            };
            mockQuery.Setup(q => q.GetBlueprint(It.Is<int>(id => id == blueprintId)))
                .ReturnsAsync(queryResponse);

            // ACT
            // ASSERT
            var action = () => service.UpdateBlueprint(blueprintId, request, userRole);
            await action.Should().NotThrowAsync<Exception>();
        }
    
        [Fact]
        public async Task UpdateBlueprint_UpdateServiceBlueprint_CorrectRespose()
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
            var blueprintId = 1;
            var userRole = 2;
            var request = new UpdateBlueprintRequest
            {
                Name = "Nuevo nombre",
                Description = "Nueva descripción",
                DaysBeforeEvent = 20
            };

            // Mock
            var queryResponse = new ServiceBlueprint
            {
                Id = blueprintId,
                Name = "Nombre viejo",
                Description = "Descripción vieja",
                AssociatedServiceId = 1,
                DaysBeforeEvent = 14
            };
            mockQuery.Setup(q => q.GetBlueprint(It.Is<int>(id => id == blueprintId)))
                .ReturnsAsync(queryResponse);

            // ACT
            // ASSERT
            var action = () => service.UpdateBlueprint(blueprintId, request, userRole);
            await action.Should().NotThrowAsync<Exception>();
        }
    
    
        [Fact]
        public async Task UpdateBlueprint_InvalidId_ThrowsExceptionNotFound()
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
            var blueprintId = 1;
            var userRole = 2;
            var request = new UpdateBlueprintRequest
            {
                Name = "Nuevo nombre",
                Description = "Nueva descripción",
                DaysBeforeEvent = 20
            };

            // Mock
            mockQuery.Setup(q => q.GetBlueprint(It.Is<int>(id => id == blueprintId)))
                .ReturnsAsync((EventBlueprint?)null);

            // ACT
            // ASSERT
            var action = () => service.UpdateBlueprint(blueprintId, request, userRole);
            await action.Should().ThrowAsync<ExceptionNotFound>();
        }
    
        [Fact]
        public async Task UpdateBlueprint_NotAdmin_ThrowsExceptionForbidden()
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
            var blueprintId = 1;
            var userRole = 1;
            var request = new UpdateBlueprintRequest
            {
                Name = "Nuevo nombre",
                Description = "Nueva descripción",
                DaysBeforeEvent = 20
            };

            // Mock
            var queryResponse = new EventBlueprint
            {
                Id = blueprintId,
                Name = "Nombre viejo",
                Description = "Descripción vieja",
                AssociatedTypeId = 1,
                DaysBeforeEvent = 14
            };
            mockQuery.Setup(q => q.GetBlueprint(It.Is<int>(id => id == blueprintId)))
                .ReturnsAsync(queryResponse);

            // ACT
            // ASSERT
            var action = () => service.UpdateBlueprint(blueprintId, request, userRole);
            await action.Should().ThrowAsync<ExceptionForbidden>();
        }
    

        [Fact]
        public async Task UpdateBlueprint_OnlyName_ValidRequest()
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
            var blueprintId = 1;
            var userRole = 2;
            var request = new UpdateBlueprintRequest
            {
                Name = "Un nuevo nombre",
                Description = null,
                DaysBeforeEvent = null
            };

            // Mock
            var queryResponse = new EventBlueprint
            {
                Id = blueprintId,
                Name = "Nombre viejo",
                Description = "Descripción vieja",
                AssociatedTypeId = 1,
                DaysBeforeEvent = 14
            };
            mockQuery.Setup(q => q.GetBlueprint(It.Is<int>(id => id == blueprintId)))
                .ReturnsAsync(queryResponse);

            // ACT
            var isValid = Validator.TryValidateObject(request, new ValidationContext(request), [], true);

            // ASSERT
            var action = () => service.UpdateBlueprint(blueprintId, request, userRole);
            await action.Should().NotThrowAsync<Exception>();

            isValid.Should().BeTrue();
        }

        [Fact]
        public async Task UpdateBlueprint_OnlyDescription_ValidRequest()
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
            var blueprintId = 1;
            var userRole = 2;
            var request = new UpdateBlueprintRequest
            {
                Name = null,
                Description = "Una nueva descripción",
                DaysBeforeEvent = null
            };

            // Mock
            var queryResponse = new EventBlueprint
            {
                Id = blueprintId,
                Name = "Nombre viejo",
                Description = "Descripción vieja",
                AssociatedTypeId = 1,
                DaysBeforeEvent = 14
            };
            mockQuery.Setup(q => q.GetBlueprint(It.Is<int>(id => id == blueprintId)))
                .ReturnsAsync(queryResponse);

            // ACT
            var isValid = Validator.TryValidateObject(request, new ValidationContext(request), [], true);

            // ASSERT
            var action = () => service.UpdateBlueprint(blueprintId, request, userRole);
            await action.Should().NotThrowAsync<Exception>();

            isValid.Should().BeTrue();
        }
    }
}
