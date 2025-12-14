using Application.DTOs.Request.EventTask;
using Application.DTOs.Response.EventTask;
using Application.Interfaces;
using Application.Interfaces.IHttpApi;
using Application.Interfaces.IMappers;
using Application.Mappers;
using Application.UseCases;
using Domain.Entities;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTests.EventTaskTests
{
    public abstract class EventTaskTests
    {
        protected virtual IEventTaskService GetService(
            out Mock<IEventTaskCommand> mockCommand,
            out Mock<IEventTaskQuery> mockQuery,
            out Mock<IEventTaskMapper> mockMapper,
            out Mock<IEventRequest> mockEventRequest)
        {
            mockCommand = new Mock<IEventTaskCommand>();
            mockQuery = new Mock<IEventTaskQuery>();
            mockEventRequest = new Mock<IEventRequest>();

            mockMapper = new Mock<EventTaskMapper>(new BlueprintMapper()) 
                { CallBase = true }
                .As<IEventTaskMapper>();

            return new EventTaskService(
                mockCommand.Object,
                mockQuery.Object,
                mockMapper.Object,
                mockEventRequest.Object);
        }
    }
}
