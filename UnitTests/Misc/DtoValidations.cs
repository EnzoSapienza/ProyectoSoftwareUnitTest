using Application.DTOs;
using Application.DTOs.Request.Blueprint;
using Application.DTOs.Request.EventTask;
using FluentAssertions;
using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;

namespace UnitTests.Misc
{
    public class DtoValidations
    {
        [Fact]
        public void WhiteSpace_ValueIsNotString_ReturnsSuccess()
        {
            // ARRANGE
            var attribute = new NotWhiteSpaceAttribute();
            var value = 123;

            var context = new ValidationContext(new object())
            {
                MemberName = "Test"
            };

            // ACT
            var result = attribute.GetValidationResult(value, context);

            // ASSERT
            result.Should().Be(ValidationResult.Success);
        }

        [Fact]
        public void WhiteSpace_StringWhitespace_WithNullNames_UsesFallbacks()
        {
            // ARRANGE
            var attribute = new NotWhiteSpaceAttribute();
            var value = "   "; // whitespace → entra al if

            var context = new ValidationContext(new object())
            {
                MemberName = null
            };

            // ACT
            var result = attribute.GetValidationResult(value, context);

            // ASSERT
            result.Should().NotBeNull();
            result.Should().NotBe(ValidationResult.Success);
        }

        [Fact]
        public Task TaskFilter_GoodFilter_CorrectValidation()
        {
            // ARRANGE
            var filter = new EventTaskFilterRequest
            {
                DueDateFrom = new DateTime(2026, 1, 10),
                DueDateTo = new DateTime(2026, 3, 20),
            };

            // ACT
            var isValid = Validator.TryValidateObject(filter, new ValidationContext(filter), [], true);

            // ASSERT
            isValid.Should().BeTrue();
            return Task.CompletedTask;
        }

        [Fact]
        public Task TaskFilter_BadFilter_ThrowsExceptionBadRequest()
        {
            // ARRANGE
            var filter = new EventTaskFilterRequest
            {
                DueDateFrom = new DateTime(2026, 3, 20),
                DueDateTo = new DateTime(2026, 1, 10)
            };

            // ACT
            var isValid = Validator.TryValidateObject(filter, new ValidationContext(filter), [], true);

            // ASSERT
            isValid.Should().BeFalse();
            return Task.CompletedTask;
        }

        [Fact]
        public Task TaskFilter_HalfFilter_CorrectResponse()
        {
            // ARRANGE
            var filter = new EventTaskFilterRequest
            {
                DueDateFrom = new DateTime(2026, 3, 20)
            };

            // ACT
            var isValid = Validator.TryValidateObject(filter, new ValidationContext(filter), [], true);

            // ASSERT
            isValid.Should().BeTrue();
            return Task.CompletedTask;
        }

        
        [Fact]
        public Task UpdateTask_EmptyRequest_ThrowsExceptionBadRequest()
        {
            // ARRANGE
            var taskUpdate = new EventTaskUpdate
            {
                Name = null,
                Description = null,
                Result = null,
                DueDate = null,
                Status = null,
                GoogleTaskId = null
            };

            // ACT
            var isValid = Validator.TryValidateObject(taskUpdate, new ValidationContext(taskUpdate), [], true);

            // ASSERT
            isValid.Should().BeFalse();
            return Task.CompletedTask;
        }


        [Fact]
        public Task UpdateBlueprint_EmptyRequest_ThrowsExceptionBadRequest()
        {
            // ARRANGE
            var blueprintUpdate = new UpdateBlueprintRequest
            {
                Name = null,
                Description = null,
                DaysBeforeEvent = null
            };

            // ACT
            var isValid = Validator.TryValidateObject(blueprintUpdate, new ValidationContext(blueprintUpdate), [], true);

            // ASSERT
            isValid.Should().BeFalse();
            return Task.CompletedTask;
        }
    }
}
