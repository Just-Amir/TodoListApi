using Microsoft.AspNetCore.Mvc;
using Moq;
using TodoList;
using TodoList.Repository;
using TodoList.UnitOfWork;
using TodoListApi.Controllers;

namespace TodoListApi.Tests
{
    public class TodoControllerTests
    {
        [Fact]
        public async Task GetGyId_ReturnOKResult()
        {
            var mockItem = new TodoItem { Id = 1, Title = "test Item" };
            var mockUow = new Mock<IUnitOfWork>();

            mockUow.Setup(repo => repo.TodoList.GetItemById(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(mockItem);

            var controller = new TodoController(mockUow.Object);

            var result = await controller.GetById(1, CancellationToken.None);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnItem = Assert.IsType<TodoItem>(okResult.Value);

            Assert.Equal(1, returnItem.Id);
            Assert.Equal("test Item", returnItem.Title);



        }


        [Fact]
        public async Task Create_ReturnsCreatedAtAction_WhenValid()
        {
            var mockUow = new Mock<IUnitOfWork>();
            var mockRepo = new Mock<ITodoListRepository>();
            mockUow.Setup(u => u.TodoList).Returns(mockRepo.Object);

            var controller = new TodoController(mockUow.Object);
            var newItem = new CreateTodoItemDto {Title = "New Task", IsCompleted = false };

            var result = await controller.Create(newItem,CancellationToken.None);

            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            var returnedItem = Assert.IsType<TodoItem>(createdResult.Value);

            mockUow.Verify(u => u.TodoList.AddAsync(It.Is<TodoItem>(t => t.Title == newItem.Title), It.IsAny<CancellationToken>()), Times.Once);
            mockUow.Verify(u => u.CompleteAsync(It.IsAny<CancellationToken>()), Times.Once);

            Assert.Equal(newItem.Title, returnedItem.Title);
        }

        [Fact]
        public async Task Delete_ReturnsOk_WhenItemExists()
        {
            var mockRepo = new Mock<ITodoListRepository>();
            mockRepo.Setup(r => r.DeleteItem(1)).Returns(true); 

            var mockUow = new Mock<IUnitOfWork>();
            mockUow.Setup(u => u.TodoList).Returns(mockRepo.Object);

            var controller = new TodoController(mockUow.Object);

            var result = await controller.Delete(1, CancellationToken.None);

            Assert.IsType<NoContentResult>(result);

            mockUow.Verify(u => u.CompleteAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Delete_ReturnsNotFound_WhenItemDoesNotExist()
        {
            var mockRepo = new Mock<ITodoListRepository>();
            mockRepo.Setup(r => r.DeleteItem(99)).Returns(false);

            var mockUow = new Mock<IUnitOfWork>();
            mockUow.Setup(u => u.TodoList).Returns(mockRepo.Object);

            var controller = new TodoController(mockUow.Object);

            var result = await controller.Delete(99, CancellationToken.None);

            Assert.IsType<NotFoundResult>(result);

            mockUow.Verify(u => u.CompleteAsync(It.IsAny<CancellationToken>()), Times.Never);
        }



    }
}
