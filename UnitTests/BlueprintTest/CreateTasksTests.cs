using Application.DTOs;
using Application.DTOs.External;
using Application.DTOs.Request.Blueprint;
using Application.DTOs.Response.EventTask;
using Application.Exceptions;
using Domain.Entities;
using FluentAssertions;
using Moq;

namespace UnitTests.BlueprintTest
{
    public class CreateTasksTests : BlueprintTests
    {
        [Fact]
        public async Task CreateTasks_FullEvent_TaskResponseList()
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
            var organizerId = Guid.NewGuid();
            var eventTypeId = 2;
            var request = new TaskByBlueprintRequest { EventId = 1 };

            // Mock
            var requestResponse = new EventResponse
            {
                Id = request.EventId,
                EventDate = new DateTime(2026, 2, 2),
                OrganizerId = organizerId,
                EventType = new IdResponse { Id = eventTypeId },
                Contracts = [
                    new ContractResponse { ServiceId = 1 },
                    new ContractResponse { ServiceId = 2 }
                    ]
            };
            var serviceIds = requestResponse.Contracts
                .Select(c => c.ServiceId)
                .ToList();
            mockEventRequest.Setup(er => er.GetEvent(It.IsAny<int>()))
                .ReturnsAsync(requestResponse);

            List<ServiceBlueprint> queryServiceResponse = [
                new ServiceBlueprint {
                    Id = 1,
                    Name = "Una tarea1",
                    Description = "Una descripción1",
                    DaysBeforeEvent = 40,
                    AssociatedServiceId = 1
                },
                new ServiceBlueprint {
                    Id = 2,
                    Name = "Una tarea2",
                    Description = "Una descripción2",
                    DaysBeforeEvent = 40,
                    AssociatedServiceId = 1
                },
                new ServiceBlueprint {
                    Id = 3,
                    Name = "Una tarea3",
                    Description = "Una descripción3",
                    DaysBeforeEvent = 40,
                    AssociatedServiceId = 2
                },
                new ServiceBlueprint {
                    Id = 4,
                    Name = "Una tarea4",
                    Description = "Una descripción4",
                    DaysBeforeEvent = 40,
                    AssociatedServiceId = 3
                }
                ];
            mockQuery.Setup(q => q.GetServiceBlueprints(It.IsAny<IEnumerable<int>>(), It.IsAny<int>()))
                .ReturnsAsync(queryServiceResponse.Where(b => serviceIds.Contains(b.AssociatedServiceId)).ToList());

            List<EventBlueprint> queryEventResponse = [
                new EventBlueprint {
                    Id = 1,
                    Name = "Una Tarea5",
                    Description = "Una descripción5",
                    DaysBeforeEvent = 40,
                    AssociatedTypeId = eventTypeId
                },
                new EventBlueprint {
                    Id = 2,
                    Name = "Una tarea6",
                    Description = "Una descripción6",
                    DaysBeforeEvent = 40,
                    AssociatedTypeId = eventTypeId
                },
                new EventBlueprint {
                    Id = 3,
                    Name = "Una tarea6",
                    Description = "Una descripción6",
                    DaysBeforeEvent = 40,
                    AssociatedTypeId = eventTypeId + 1
                }
                ];
            mockQuery.Setup(q => q.GetEventBlueprints(It.IsAny<int>(), It.IsAny<int>()))
                .ReturnsAsync(queryEventResponse.Where(b => b.AssociatedTypeId == requestResponse.EventType.Id).ToList());

            // ACT
            var result = await service.CreateTasks(organizerId, request);

            // ASSERT
            foreach (var b in queryServiceResponse.Where(b => serviceIds.Contains(b.AssociatedServiceId)))
                result.Should().ContainEquivalentOf(new CreateEventTaskResponse
                {
                    Description = b.Description,
                    DueDate = requestResponse.EventDate.AddDays(-b.DaysBeforeEvent),
                    EventId = 1,
                    Id = 0,
                    Name = b.Name
                });
            foreach (var b in queryEventResponse.Where(b => b.AssociatedTypeId == eventTypeId))
                result.Should().ContainEquivalentOf(new CreateEventTaskResponse
                {
                    Description = b.Description,
                    DueDate = requestResponse.EventDate.AddDays(-b.DaysBeforeEvent),
                    EventId = 1,
                    Id = 0,
                    Name = b.Name
                });
        }

        [Fact]
        public async Task CreateTasks_EventWithoutContracts_TaskResponseList()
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
            var organizerId = Guid.NewGuid();
            var eventTypeId = 2;
            var request = new TaskByBlueprintRequest { EventId = 1 };

            // Mock
            var requestResponse = new EventResponse
            {
                Id = request.EventId,
                EventDate = new DateTime(2026, 2, 2),
                OrganizerId = organizerId,
                EventType = new IdResponse { Id = eventTypeId },
                Contracts = []
            };
            var serviceIds = requestResponse.Contracts.Select(c => c.ServiceId);
            mockEventRequest.Setup(er => er.GetEvent(It.IsAny<int>()))
                .ReturnsAsync(requestResponse);

            List<ServiceBlueprint> queryServiceResponse = [
                new ServiceBlueprint {
                    Id = 1,
                    Name = "Una tarea1",
                    Description = "Una descripción1",
                    DaysBeforeEvent = 40,
                    AssociatedServiceId = 1
                },
                new ServiceBlueprint {
                    Id = 2,
                    Name = "Una tarea2",
                    Description = "Una descripción2",
                    DaysBeforeEvent = 40,
                    AssociatedServiceId = 1
                },
                new ServiceBlueprint {
                    Id = 3,
                    Name = "Una tarea3",
                    Description = "Una descripción3",
                    DaysBeforeEvent = 40,
                    AssociatedServiceId = 2
                },
                new ServiceBlueprint {
                    Id = 4,
                    Name = "Una tarea4",
                    Description = "Una descripción4",
                    DaysBeforeEvent = 40,
                    AssociatedServiceId = 3
                }
                ];
            mockQuery.Setup(q => q.GetServiceBlueprints(It.IsAny<IEnumerable<int>>(), It.IsAny<int>()))
                .ReturnsAsync(queryServiceResponse.Where(b => serviceIds.Contains(b.AssociatedServiceId)).ToList());

            List<EventBlueprint> queryEventResponse = [
                new EventBlueprint {
                    Id = 1,
                    Name = "Una Tarea5",
                    Description = "Una descripción5",
                    DaysBeforeEvent = 40,
                    AssociatedTypeId = eventTypeId
                },
                new EventBlueprint {
                    Id = 2,
                    Name = "Una tarea6",
                    Description = "Una descripción6",
                    DaysBeforeEvent = 40,
                    AssociatedTypeId = eventTypeId
                },
                new EventBlueprint {
                    Id = 3,
                    Name = "Una tarea6",
                    Description = "Una descripción6",
                    DaysBeforeEvent = 40,
                    AssociatedTypeId = eventTypeId + 1
                }
                ];
            mockQuery.Setup(q => q.GetEventBlueprints(It.IsAny<int>(), It.IsAny<int>()))
                .ReturnsAsync(queryEventResponse.Where(b => b.AssociatedTypeId == requestResponse.EventType.Id).ToList());

            // ACT
            var result = await service.CreateTasks(organizerId, request);

            // ASSERT
            foreach (var b in queryServiceResponse)
                result.Should().NotContainEquivalentOf(new CreateEventTaskResponse
                {
                    Description = b.Description,
                    DueDate = requestResponse.EventDate.AddDays(-b.DaysBeforeEvent),
                    EventId = 1,
                    Id = 0,
                    Name = b.Name
                });
            foreach (var b in queryEventResponse.Where(b => b.AssociatedTypeId == eventTypeId))
                result.Should().ContainEquivalentOf(new CreateEventTaskResponse
                {
                    Description = b.Description,
                    DueDate = requestResponse.EventDate.AddDays(-b.DaysBeforeEvent),
                    EventId = 1,
                    Id = 0,
                    Name = b.Name
                });
        }

        [Fact]
        public async Task CreateTasks_FailedEventFetch_ThrowsExceptionNotFound()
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
            var organizerId = Guid.NewGuid();
            var eventTypeId = 2;
            var request = new TaskByBlueprintRequest { EventId = 1 };

            // Mock
            mockEventRequest.Setup(er => er.GetEvent(It.IsAny<int>()))
                .ReturnsAsync((EventResponse?)null);

            List<ServiceBlueprint> queryServiceResponse = [
                new ServiceBlueprint {
                    Id = 1,
                    Name = "Una Tarea",
                    Description = "Una descripción",
                    DaysBeforeEvent = 40,
                    AssociatedServiceId = 1
                },
                new ServiceBlueprint {
                    Id = 2,
                    Name = "Otra Tarea",
                    Description = "Otra descripción",
                    DaysBeforeEvent = 40,
                    AssociatedServiceId = 1
                },
                new ServiceBlueprint {
                    Id = 3,
                    Name = "Nadie lee esto",
                    Description = "No?",
                    DaysBeforeEvent = 40,
                    AssociatedServiceId = 2
                },
                new ServiceBlueprint {
                    Id = 4,
                    Name = "¿No hay una mejor forma de hacer esto?",
                    Description = "Seguro que Google instancia todo automaticamente",
                    DaysBeforeEvent = 40,
                    AssociatedServiceId = 3
                }
                ];
            mockQuery.Setup(q => q.GetServiceBlueprints(It.IsAny<IEnumerable<int>>(), It.IsAny<int>()))
                .ReturnsAsync(queryServiceResponse);

            List<EventBlueprint> queryEventResponse = [
                new EventBlueprint {
                    Id = 1,
                    Name = "Una Tarea",
                    Description = "Una descripción",
                    DaysBeforeEvent = 40,
                    AssociatedTypeId = eventTypeId
                },
                new EventBlueprint {
                    Id = 2,
                    Name = "Otra Tarea",
                    Description = "Otra descripción",
                    DaysBeforeEvent = 40,
                    AssociatedTypeId = eventTypeId
                },
                new EventBlueprint {
                    Id = 3,
                    Name = "Nadie lee esto",
                    Description = "No?",
                    DaysBeforeEvent = 40,
                    AssociatedTypeId = eventTypeId + 1
                }
                ];
            mockQuery.Setup(q => q.GetEventBlueprints(It.IsAny<int>(), It.IsAny<int>()))
                .ReturnsAsync(queryEventResponse);

            // ACT
            // ASSERT
            var action = () => service.CreateTasks(organizerId, request);
            await action.Should().ThrowAsync<ExceptionNotFound>();
        }

        [Fact]
        public async Task CreateTasks_EventNotOwned_ThrowsExceptionForbidden()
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
            var organizerId = Guid.NewGuid();
            var eventTypeId = 2;
            var request = new TaskByBlueprintRequest { EventId = 1 };

            // Mock
            var requestResponse = new EventResponse
            {
                Id = request.EventId,
                EventDate = new DateTime(2026, 2, 2),
                OrganizerId = organizerId,
                EventType = new IdResponse { Id = eventTypeId },
                Contracts = [
                    new ContractResponse { ServiceId = 1 },
                    new ContractResponse { ServiceId = 2 }
                    ]
            };
            var serviceIds = requestResponse.Contracts.Select(c => c.ServiceId);
            mockEventRequest.Setup(er => er.GetEvent(It.IsAny<int>()))
                .ReturnsAsync(requestResponse);

            List<ServiceBlueprint> queryServiceResponse = [
                new ServiceBlueprint {
                    Id = 1,
                    Name = "Una Tarea",
                    Description = "Una descripción",
                    DaysBeforeEvent = 40,
                    AssociatedServiceId = 1
                },
                new ServiceBlueprint {
                    Id = 2,
                    Name = "Otra Tarea",
                    Description = "Otra descripción",
                    DaysBeforeEvent = 40,
                    AssociatedServiceId = 1
                },
                new ServiceBlueprint {
                    Id = 3,
                    Name = "Nadie lee esto",
                    Description = "No?",
                    DaysBeforeEvent = 40,
                    AssociatedServiceId = 2
                },
                new ServiceBlueprint {
                    Id = 4,
                    Name = "¿No hay una mejor forma de hacer esto?",
                    Description = "Seguro que Google instancia todo automaticamente",
                    DaysBeforeEvent = 40,
                    AssociatedServiceId = 3
                }
                ];
            mockQuery.Setup(q => q.GetServiceBlueprints(It.IsAny<IEnumerable<int>>(), It.IsAny<int>()))
                .ReturnsAsync(queryServiceResponse.Where(b => serviceIds.Contains(b.AssociatedServiceId)).ToList());

            List<EventBlueprint> queryEventResponse = [
                new EventBlueprint {
                    Id = 1,
                    Name = "Una Tarea",
                    Description = "Una descripción",
                    DaysBeforeEvent = 40,
                    AssociatedTypeId = eventTypeId
                },
                new EventBlueprint {
                    Id = 2,
                    Name = "Otra Tarea",
                    Description = "Otra descripción",
                    DaysBeforeEvent = 40,
                    AssociatedTypeId = eventTypeId
                },
                new EventBlueprint {
                    Id = 3,
                    Name = "Nadie lee esto",
                    Description = "No?",
                    DaysBeforeEvent = 40,
                    AssociatedTypeId = eventTypeId + 1
                }
                ];
            mockQuery.Setup(q => q.GetEventBlueprints(It.IsAny<int>(), It.IsAny<int>()))
                .ReturnsAsync(queryEventResponse.Where(b => b.AssociatedTypeId == requestResponse.EventType.Id).ToList());

            // ACT
            // ASSERT
            var action = () => service.CreateTasks(Guid.NewGuid(), request);
            await action.Should().ThrowAsync<ExceptionBadRequest>();
        }

        [Fact]
        public async Task CreateTasks_DBError_ThrowsException()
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
            var organizerId = Guid.NewGuid();
            var eventTypeId = 2;
            var request = new TaskByBlueprintRequest { EventId = 1 };

            // Mock
            var requestResponse = new EventResponse
            {
                Id = request.EventId,
                EventDate = new DateTime(2026, 2, 2),
                OrganizerId = organizerId,
                EventType = new IdResponse { Id = eventTypeId },
                Contracts = [
                    new ContractResponse { ServiceId = 1 },
                    new ContractResponse { ServiceId = 2 }
                    ]
            };
            var serviceIds = requestResponse.Contracts.Select(c => c.ServiceId);
            mockEventRequest.Setup(er => er.GetEvent(It.IsAny<int>()))
                .ReturnsAsync(requestResponse);

            List<ServiceBlueprint> queryServiceResponse = [
                new ServiceBlueprint {
                    Id = 1,
                    Name = "Una Tarea",
                    Description = "Una descripción",
                    DaysBeforeEvent = 40,
                    AssociatedServiceId = 1
                },
                new ServiceBlueprint {
                    Id = 2,
                    Name = "Otra Tarea",
                    Description = "Otra descripción",
                    DaysBeforeEvent = 40,
                    AssociatedServiceId = 1
                },
                new ServiceBlueprint {
                    Id = 3,
                    Name = "Nadie lee esto",
                    Description = "No?",
                    DaysBeforeEvent = 40,
                    AssociatedServiceId = 2
                },
                new ServiceBlueprint {
                    Id = 4,
                    Name = "¿No hay una mejor forma de hacer esto?",
                    Description = "Seguro que Google instancia todo automaticamente",
                    DaysBeforeEvent = 40,
                    AssociatedServiceId = 3
                }
                ];
            mockQuery.Setup(q => q.GetServiceBlueprints(It.IsAny<IEnumerable<int>>(), It.IsAny<int>()))
                .ThrowsAsync(new InvalidOperationException("Error al buscar los ServiceBlueprint"));

            List<EventBlueprint> queryEventResponse = [
                new EventBlueprint {
                    Id = 1,
                    Name = "Una Tarea",
                    Description = "Una descripción",
                    DaysBeforeEvent = 40,
                    AssociatedTypeId = eventTypeId
                },
                new EventBlueprint {
                    Id = 2,
                    Name = "Otra Tarea",
                    Description = "Otra descripción",
                    DaysBeforeEvent = 40,
                    AssociatedTypeId = eventTypeId
                },
                new EventBlueprint {
                    Id = 3,
                    Name = "Nadie lee esto",
                    Description = "No?",
                    DaysBeforeEvent = 40,
                    AssociatedTypeId = eventTypeId + 1
                }
                ];
            mockQuery.Setup(q => q.GetEventBlueprints(It.IsAny<int>(), It.IsAny<int>()))
                .ThrowsAsync(new InvalidOperationException("Error al buscar los EventBlueprint"));

            // ACT
            // ASSERT
            var action = () => service.CreateTasks(organizerId, request);
            await action.Should().ThrowAsync<InvalidOperationException>();
        }

    }
}
