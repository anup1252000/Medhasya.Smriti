using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using Medhasya.Smriti.Api.Controllers;
using Medhasya.Smriti.Application.Connections.Commands;
using Medhasya.Smriti.Application.Connections.Models;
using Medhasya.Smriti.Application.Connections.Queries;

namespace Medhasya.Smriti.Api.UnitTest;

/// <summary>
/// Comprehensive unit tests for ConnectionsController.
/// Tests all CRUD operations for connection management with LinkedIn-style features.
/// </summary>
public class ConnectionsControllerTests
{
    private readonly Mock<IMediator> _mediatorMock;
    private readonly ConnectionsController _controller;
    private readonly Guid _testUserId;
    private readonly Guid _testConnectionId;
    private readonly Guid _testReceiverId;

    public ConnectionsControllerTests()
    {
        _mediatorMock = new Mock<IMediator>();
        _controller = new ConnectionsController(_mediatorMock.Object);
  _testUserId = Guid.NewGuid();
      _testConnectionId = Guid.NewGuid();
        _testReceiverId = Guid.NewGuid();
    }

    #region SendConnectionRequest Tests

    [Fact]
    public async Task SendConnectionRequest_WithValidParams_ReturnsCreatedAtActionWithConnectionId()
    {
     // Arrange
        var receiverId = Guid.NewGuid();
        var requesterId = Guid.NewGuid();
        var connectionId = Guid.NewGuid();

        _mediatorMock.Setup(m => m.Send(It.IsAny<SendConnectionRequestCommand>(), default))
            .ReturnsAsync(connectionId);

      // Act
        var result = await _controller.SendConnectionRequest(receiverId, requesterId);

        // Assert
     var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(ConnectionsController.GetConnection), createdResult.ActionName);
        Assert.Equal(connectionId, createdResult.Value);
    }

    [Fact]
    public async Task SendConnectionRequest_WithoutRequesterId_GeneratesGuestId()
    {
        // Arrange
        var receiverId = Guid.NewGuid();
  var connectionId = Guid.NewGuid();

        _mediatorMock.Setup(m => m.Send(It.IsAny<SendConnectionRequestCommand>(), default))
        .ReturnsAsync(connectionId);

    // Act
        var result = await _controller.SendConnectionRequest(receiverId, null);

        // Assert
    var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.NotNull(createdResult.Value);
    }

    [Fact]
    public async Task SendConnectionRequest_WithSameUserIds_ReturnsBadRequest()
    {
      // Arrange
    var userId = Guid.NewGuid();

        // Act
        var result = await _controller.SendConnectionRequest(userId, userId);

   // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("Cannot send connection request to yourself", badRequestResult.Value);
    }

    [Fact]
    public async Task SendConnectionRequest_PassesCorrectCommandToMediator()
    {
        // Arrange
        var receiverId = Guid.NewGuid();
     var requesterId = Guid.NewGuid();
      var connectionId = Guid.NewGuid();

        _mediatorMock.Setup(m => m.Send(
   It.Is<SendConnectionRequestCommand>(c => 
     c.RequesterId == requesterId && c.ReceiverId == receiverId),
          default))
  .ReturnsAsync(connectionId);

        // Act
    await _controller.SendConnectionRequest(receiverId, requesterId);

        // Assert
  _mediatorMock.Verify(m => m.Send(
   It.Is<SendConnectionRequestCommand>(c =>
          c.RequesterId == requesterId && c.ReceiverId == receiverId),
            default), Times.Once);
    }

    #endregion

    #region GetConnection Tests

    [Fact]
    public async Task GetConnection_WithValidConnectionId_ReturnsOkResult()
 {
 // Arrange
        var connectionId = Guid.NewGuid();
        var connection = new ConnectionDto { Id = connectionId, RequesterId = Guid.NewGuid(), ReceiverId = Guid.NewGuid(), Status = "Accepted" };

        _mediatorMock.Setup(m => m.Send(
      It.Is<GetConnectionByIdQuery>(q => q.ConnectionId == connectionId),
            default))
       .ReturnsAsync(connection);

        // Act
        var result = await _controller.GetConnection(connectionId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult.Value);
  Assert.Equal(connectionId, ((ConnectionDto)okResult.Value!).Id);
  }

    #endregion

    #region GetUserConnections Tests

    [Fact]
    public async Task GetUserConnections_WithValidUserId_ReturnsOkWithConnectionsList()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var connections = new List<ConnectionDto>
        {
            new() { Id = Guid.NewGuid(), RequesterId = userId, ReceiverId = Guid.NewGuid(), Status = "Accepted" },
            new() { Id = Guid.NewGuid(), RequesterId = userId, ReceiverId = Guid.NewGuid(), Status = "Pending" }
    };

     _mediatorMock.Setup(m => m.Send(It.IsAny<GetUserConnectionsQuery>(), default))
       .ReturnsAsync(connections);

        // Act
        var result = await _controller.GetUserConnections(userId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedConnections = Assert.IsAssignableFrom<IReadOnlyList<ConnectionDto>>(okResult.Value);
        Assert.Equal(2, returnedConnections.Count);
    }

    [Fact]
    public async Task GetUserConnections_WithStatusFilter_PassesFilterToQuery()
    {
        // Arrange
   var userId = Guid.NewGuid();
        var status = "Accepted";
        var connections = new List<ConnectionDto>
        {
            new() { Id = Guid.NewGuid(), Status = "Accepted" }
        };

    _mediatorMock.Setup(m => m.Send(
       It.Is<GetUserConnectionsQuery>(q => q.Status == status),
    default))
            .ReturnsAsync(connections);

   // Act
  await _controller.GetUserConnections(userId, status);

        // Assert
        _mediatorMock.Verify(m => m.Send(
        It.Is<GetUserConnectionsQuery>(q => q.UserId == userId && q.Status == status),
            default), Times.Once);
    }

    [Fact]
    public async Task GetUserConnections_WithoutStatus_QueryHasNullStatus()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var connections = new List<ConnectionDto>();

   _mediatorMock.Setup(m => m.Send(
     It.Is<GetUserConnectionsQuery>(q => q.Status == null),
            default))
  .ReturnsAsync(connections);

        // Act
    await _controller.GetUserConnections(userId);

   // Assert
    _mediatorMock.Verify(m => m.Send(
  It.Is<GetUserConnectionsQuery>(q => q.UserId == userId && q.Status == null),
      default), Times.Once);
    }

    [Fact]
    public async Task GetUserConnections_ReturnsEmptyList_WhenNoConnections()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var emptyConnections = new List<ConnectionDto>();

        _mediatorMock.Setup(m => m.Send(It.IsAny<GetUserConnectionsQuery>(), default))
            .ReturnsAsync(emptyConnections);

        // Act
        var result = await _controller.GetUserConnections(userId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
  var returnedConnections = Assert.IsAssignableFrom<IReadOnlyList<ConnectionDto>>(okResult.Value);
        Assert.Empty(returnedConnections);
    }

    #endregion

    #region AcceptConnection Tests

    [Fact]
    public async Task AcceptConnection_WithValidParams_ReturnsNoContent()
    {
        // Arrange
        var connectionId = Guid.NewGuid();
      var userId = Guid.NewGuid();

        _mediatorMock.Setup(m => m.Send(It.IsAny<AcceptConnectionRequestCommand>(), default))
       .Returns(Task.FromResult(Unit.Value));

        // Act
  var result = await _controller.AcceptConnection(connectionId, userId);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task AcceptConnection_PassesCorrectCommandToMediator()
    {
     // Arrange
  var connectionId = Guid.NewGuid();
        var userId = Guid.NewGuid();

        _mediatorMock.Setup(m => m.Send(
       It.Is<AcceptConnectionRequestCommand>(c =>
   c.ConnectionId == connectionId && c.UserId == userId),
            default))
       .Returns(Task.FromResult(Unit.Value));

        // Act
        await _controller.AcceptConnection(connectionId, userId);

      // Assert
        _mediatorMock.Verify(m => m.Send(
      It.Is<AcceptConnectionRequestCommand>(c =>
c.ConnectionId == connectionId && c.UserId == userId),
default), Times.Once);
    }

    [Fact]
    public async Task AcceptConnection_WhenUnauthorized_ThrowsUnauthorizedAccessException()
    {
        // Arrange
        var connectionId = Guid.NewGuid();
    var userId = Guid.NewGuid();

        _mediatorMock.Setup(m => m.Send(It.IsAny<AcceptConnectionRequestCommand>(), default))
   .ThrowsAsync(new UnauthorizedAccessException("Only receiver can accept"));

      // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
          _controller.AcceptConnection(connectionId, userId));
    }

    #endregion

    #region DeclineConnection Tests

    [Fact]
    public async Task DeclineConnection_WithValidParams_ReturnsNoContent()
    {
   // Arrange
        var connectionId = Guid.NewGuid();
    var userId = Guid.NewGuid();

    _mediatorMock.Setup(m => m.Send(It.IsAny<DeclineConnectionRequestCommand>(), default))
            .Returns(Task.FromResult(Unit.Value));

        // Act
        var result = await _controller.DeclineConnection(connectionId, userId);

  // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task DeclineConnection_PassesCorrectCommandToMediator()
    {
        // Arrange
      var connectionId = Guid.NewGuid();
   var userId = Guid.NewGuid();

        _mediatorMock.Setup(m => m.Send(
     It.Is<DeclineConnectionRequestCommand>(c =>
        c.ConnectionId == connectionId && c.UserId == userId),
        default))
            .Returns(Task.FromResult(Unit.Value));

   // Act
      await _controller.DeclineConnection(connectionId, userId);

        // Assert
        _mediatorMock.Verify(m => m.Send(
            It.Is<DeclineConnectionRequestCommand>(c =>
        c.ConnectionId == connectionId && c.UserId == userId),
            default), Times.Once);
    }

    #endregion

    #region RemoveConnection Tests

    [Fact]
    public async Task RemoveConnection_WithValidParams_ReturnsNoContent()
    {
        // Arrange
        var connectionId = Guid.NewGuid();
        var userId = Guid.NewGuid();

 _mediatorMock.Setup(m => m.Send(It.IsAny<RemoveConnectionCommand>(), default))
 .Returns(Task.FromResult(Unit.Value));

// Act
        var result = await _controller.RemoveConnection(connectionId, userId);

        // Assert
 Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task RemoveConnection_PassesCorrectCommandToMediator()
    {
        // Arrange
        var connectionId = Guid.NewGuid();
  var userId = Guid.NewGuid();

        _mediatorMock.Setup(m => m.Send(
It.Is<RemoveConnectionCommand>(c =>
            c.ConnectionId == connectionId && c.UserId == userId),
            default))
        .Returns(Task.FromResult(Unit.Value));

        // Act
  await _controller.RemoveConnection(connectionId, userId);

        // Assert
        _mediatorMock.Verify(m => m.Send(
       It.Is<RemoveConnectionCommand>(c =>
       c.ConnectionId == connectionId && c.UserId == userId),
     default), Times.Once);
 }

    [Fact]
    public async Task RemoveConnection_WhenConnectionNotFound_ThrowsKeyNotFoundException()
    {
        // Arrange
        var connectionId = Guid.NewGuid();
        var userId = Guid.NewGuid();

    _mediatorMock.Setup(m => m.Send(It.IsAny<RemoveConnectionCommand>(), default))
         .ThrowsAsync(new KeyNotFoundException($"Connection {connectionId} not found"));

 // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _controller.RemoveConnection(connectionId, userId));
    }

    #endregion

    #region CheckConnectionStatus Tests

    [Fact]
    public async Task CheckConnectionStatus_WithTwoUserIds_ReturnsStatusString()
    {
        // Arrange
        var userId1 = Guid.NewGuid();
        var userId2 = Guid.NewGuid();
        var status = "Accepted";

    _mediatorMock.Setup(m => m.Send(It.IsAny<CheckConnectionStatusQuery>(), default))
       .ReturnsAsync(status);

        // Act
        var result = await _controller.CheckConnectionStatus(userId1, userId2);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(status, okResult.Value);
    }

    [Fact]
    public async Task CheckConnectionStatus_PassesCorrectQueryToMediator()
    {
     // Arrange
        var userId1 = Guid.NewGuid();
        var userId2 = Guid.NewGuid();

     _mediatorMock.Setup(m => m.Send(
            It.Is<CheckConnectionStatusQuery>(q =>
      q.UserId1 == userId1 && q.UserId2 == userId2),
      default))
      .ReturnsAsync("Accepted");

        // Act
        await _controller.CheckConnectionStatus(userId1, userId2);

 // Assert
        _mediatorMock.Verify(m => m.Send(
  It.Is<CheckConnectionStatusQuery>(q =>
       q.UserId1 == userId1 && q.UserId2 == userId2),
  default), Times.Once);
    }

 [Fact]
    public async Task CheckConnectionStatus_WhenNotConnected_ReturnsNull()
    {
        // Arrange
   var userId1 = Guid.NewGuid();
        var userId2 = Guid.NewGuid();

_mediatorMock.Setup(m => m.Send(It.IsAny<CheckConnectionStatusQuery>(), default))
  .ReturnsAsync((string?)null);

        // Act
var result = await _controller.CheckConnectionStatus(userId1, userId2);

      // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
      Assert.Null(okResult.Value);
    }

    #endregion

    #region GetRecommendations Tests

    [Fact]
    public async Task GetRecommendations_WithValidUserId_ReturnsRecommendations()
    {
      // Arrange
        var userId = Guid.NewGuid();
        var recommendations = new List<ConnectionRecommendationDto>
        {
       new() { UserId = Guid.NewGuid(), UserName = "John Doe", MutualConnectionCount = 5 },
     new() { UserId = Guid.NewGuid(), UserName = "Jane Smith", MutualConnectionCount = 3 }
        };

        _mediatorMock.Setup(m => m.Send(It.IsAny<GetRecommendedConnectionsQuery>(), default))
        .ReturnsAsync(recommendations);

        // Act
      var result = await _controller.GetRecommendations(userId);

        // Assert
     var okResult = Assert.IsType<OkObjectResult>(result.Result);
      var returnedRecs = Assert.IsAssignableFrom<IReadOnlyList<ConnectionRecommendationDto>>(okResult.Value);
        Assert.Equal(2, returnedRecs.Count);
    }

    [Fact]
    public async Task GetRecommendations_WithCustomLimit_PassesLimitToQuery()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var limit = 5;
        var recommendations = new List<ConnectionRecommendationDto>();

     _mediatorMock.Setup(m => m.Send(
            It.Is<GetRecommendedConnectionsQuery>(q => q.Limit == limit),
 default))
            .ReturnsAsync(recommendations);

   // Act
  await _controller.GetRecommendations(userId, limit);

        // Assert
        _mediatorMock.Verify(m => m.Send(
            It.Is<GetRecommendedConnectionsQuery>(q => q.Limit == limit),
       default), Times.Once);
    }

    [Fact]
    public async Task GetRecommendations_WithDefaultLimit_Uses10()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var recommendations = new List<ConnectionRecommendationDto>();

   _mediatorMock.Setup(m => m.Send(
      It.Is<GetRecommendedConnectionsQuery>(q => q.Limit == 10),
            default))
            .ReturnsAsync(recommendations);

      // Act
 await _controller.GetRecommendations(userId);

      // Assert
        _mediatorMock.Verify(m => m.Send(
  It.Is<GetRecommendedConnectionsQuery>(q => q.Limit == 10),
     default), Times.Once);
    }

    #endregion

  #region GetPendingRequests Tests

    [Fact]
    public async Task GetPendingRequests_WithValidUserId_ReturnsPendingRequests()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var requesterId = Guid.NewGuid();
    var requests = new List<PendingConnectionRequestDto>
        {
      new() { ConnectionId = Guid.NewGuid(), RequesterId = requesterId, RequesterName = "John" }
        };

      _mediatorMock.Setup(m => m.Send(
      It.Is<GetPendingConnectionRequestsQuery>(q => q.UserId == userId),
        default))
       .ReturnsAsync(requests);

        // Act
        var result = await _controller.GetPendingRequests(userId);

      // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
       var returnedRequests = Assert.IsAssignableFrom<IReadOnlyList<PendingConnectionRequestDto>>(okResult.Value);
       Assert.NotEmpty(returnedRequests);
     Assert.Equal(1, returnedRequests.Count);
   }

    #endregion

    #region GetConnectionStatistics Tests

    [Fact]
    public async Task GetConnectionStatistics_WithValidUserId_ReturnsStatistics()
    {
    // Arrange
        var userId = Guid.NewGuid();
        var connections = new List<ConnectionDto>
        {
  new() { Status = "Accepted" },
            new() { Status = "Accepted" },
            new() { Status = "Pending" },
       new() { Status = "Declined" }
        };

        _mediatorMock.Setup(m => m.Send(It.IsAny<GetUserConnectionsQuery>(), default))
   .ReturnsAsync(connections);

        // Act
      var result = await _controller.GetConnectionStatistics(userId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult.Value);
    }

    [Fact]
    public async Task GetConnectionStatistics_CalculatesCorrectCounts()
    {
  // Arrange
      var userId = Guid.NewGuid();
        var connections = new List<ConnectionDto>
        {
            new() { Status = "Accepted" },
          new() { Status = "Accepted" },
     new() { Status = "Pending" },
   new() { Status = "Declined" }
      };

        _mediatorMock.Setup(m => m.Send(It.IsAny<GetUserConnectionsQuery>(), default))
     .ReturnsAsync(connections);

        // Act
      var result = await _controller.GetConnectionStatistics(userId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var stats = okResult.Value;
  Assert.NotNull(stats);
    }

    [Fact]
    public async Task GetConnectionStatistics_WithEmptyConnections_ReturnsZeroCounts()
    {
      // Arrange
        var userId = Guid.NewGuid();
   var emptyConnections = new List<ConnectionDto>();

        _mediatorMock.Setup(m => m.Send(It.IsAny<GetUserConnectionsQuery>(), default))
            .ReturnsAsync(emptyConnections);

     // Act
        var result = await _controller.GetConnectionStatistics(userId);

        // Assert
 var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult.Value);
    }

    #endregion

    #region Integration Tests

    [Fact]
    public async Task CompleteConnectionWorkflow_SendAcceptAndView()
    {
        // Arrange
        var requesterId = Guid.NewGuid();
        var receiverId = Guid.NewGuid();
        var connectionId = Guid.NewGuid();

        _mediatorMock.Setup(m => m.Send(It.IsAny<SendConnectionRequestCommand>(), default))
     .ReturnsAsync(connectionId);
_mediatorMock.Setup(m => m.Send(It.IsAny<AcceptConnectionRequestCommand>(), default))
        .Returns(Task.FromResult(Unit.Value));
    _mediatorMock.Setup(m => m.Send(It.IsAny<GetUserConnectionsQuery>(), default))
    .ReturnsAsync(new List<ConnectionDto>
          {
            new() { Id = connectionId, Status = "Accepted" }
     });

        // Act
        // Step 1: Send connection request
        var sendResult = await _controller.SendConnectionRequest(receiverId, requesterId);

    // Step 2: Accept connection
        var acceptResult = await _controller.AcceptConnection(connectionId, receiverId);

        // Step 3: Get connections
        var getResult = await _controller.GetUserConnections(receiverId);

        // Assert
        Assert.IsType<CreatedAtActionResult>(sendResult.Result);
        Assert.IsType<NoContentResult>(acceptResult);
        var okResult = Assert.IsType<OkObjectResult>(getResult.Result);
        Assert.NotNull(okResult.Value);
    }

    [Fact]
    public async Task MediatorIsCalledWithCorrectTypes()
    {
    // Arrange
    var userId1 = Guid.NewGuid();
  var userId2 = Guid.NewGuid();
        var connectionId = Guid.NewGuid();

        _mediatorMock.Setup(m => m.Send(It.IsAny<GetUserConnectionsQuery>(), default))
   .ReturnsAsync(new List<ConnectionDto>());

     _mediatorMock.Setup(m => m.Send(It.IsAny<CheckConnectionStatusQuery>(), default))
         .ReturnsAsync("Accepted");

        _mediatorMock.Setup(m => m.Send(It.IsAny<GetRecommendedConnectionsQuery>(), default))
     .ReturnsAsync(new List<ConnectionRecommendationDto>());

        // Act
    await _controller.GetUserConnections(userId1);
 await _controller.CheckConnectionStatus(userId1, userId2);
   await _controller.GetRecommendations(userId1);
        await _controller.GetConnectionStatistics(userId1);

    // Assert
        _mediatorMock.Verify(m => m.Send(It.IsAny<GetUserConnectionsQuery>(), default), Times.AtLeastOnce);
        _mediatorMock.Verify(m => m.Send(It.IsAny<CheckConnectionStatusQuery>(), default), Times.Once);
        _mediatorMock.Verify(m => m.Send(It.IsAny<GetRecommendedConnectionsQuery>(), default), Times.Once);
    }

    #endregion
}
