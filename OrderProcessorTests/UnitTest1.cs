using Moq;
using PZTesting;
using Xunit;

public class OrderProcessorTests
{
    private readonly Mock<IDatabase> _mockDatabase;
    private readonly Mock<IEmailService> _mockEmailService;
    private readonly OrderProcessor _processor;

    public OrderProcessorTests()
    {
        _mockDatabase = new Mock<IDatabase>();
        _mockEmailService = new Mock<IEmailService>();
        _processor = new OrderProcessor(_mockDatabase.Object, _mockEmailService.Object);
    }

    [Fact]
    public void ProcessOrder_ValidOrder_SavesToDatabase()
    {
        // Arrange
        var order = new Order { Id = 1, CustomerEmail = "test@test.com", TotalAmount = 50 };
        _mockDatabase.Setup(db => db.IsConnected).Returns(true);

        // Act
        var result = _processor.ProcessOrder(order);

        // Assert
        Assert.True(result);
        _mockDatabase.Verify(db => db.Save(order), Times.Once);
    }

    [Fact]
    public void ProcessOrder_ValidOrderHighAmount_SendsEmail()
    {
        // Arrange
        var order = new Order { Id = 1, CustomerEmail = "test@test.com", TotalAmount = 150 };
        _mockDatabase.Setup(db => db.IsConnected).Returns(true);

        // Act
        var result = _processor.ProcessOrder(order);

        // Assert
        Assert.True(result);
        _mockEmailService.Verify(es => es.SendOrderConfirmation("test@test.com", 1), Times.Once);
    }

    [Fact]
    public void ProcessOrder_ValidOrderLowAmount_DoesNotSendEmail()
    {
        // Arrange
        var order = new Order { Id = 1, CustomerEmail = "test@test.com", TotalAmount = 50 };
        _mockDatabase.Setup(db => db.IsConnected).Returns(true);

        // Act
        var result = _processor.ProcessOrder(order);

        // Assert
        Assert.True(result);
        _mockEmailService.Verify(es => es.SendOrderConfirmation(It.IsAny<string>(), It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public void ProcessOrder_DatabaseNotConnected_ConnectsToDatabase()
    {
        // Arrange
        var order = new Order { Id = 1, CustomerEmail = "test@test.com", TotalAmount = 50 };
        _mockDatabase.Setup(db => db.IsConnected).Returns(false);

        // Act
        var result = _processor.ProcessOrder(order);

        // Assert
        Assert.True(result);
        _mockDatabase.Verify(db => db.Connect(), Times.Once);
    }

    [Fact]
    public void ProcessOrder_NullOrder_ThrowsArgumentNullException()
    {
        // Arrange
        Order order = null;

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => _processor.ProcessOrder(order));
    }

    [Fact]
    public void ProcessOrder_ZeroAmount_ReturnsFalse()
    {
        // Arrange
        var order = new Order { Id = 1, CustomerEmail = "test@test.com", TotalAmount = 0 };
        _mockDatabase.Setup(db => db.IsConnected).Returns(true);

        // Act
        var result = _processor.ProcessOrder(order);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void ProcessOrder_NegativeAmount_ReturnsFalse()
    {
        // Arrange
        var order = new Order { Id = 1, CustomerEmail = "test@test.com", TotalAmount = -10 };
        _mockDatabase.Setup(db => db.IsConnected).Returns(true);

        // Act
        var result = _processor.ProcessOrder(order);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void ProcessOrder_DatabaseSaveFails_ReturnsFalse()
    {
        // Arrange
        var order = new Order { Id = 1, CustomerEmail = "test@test.com", TotalAmount = 50 };
        _mockDatabase.Setup(db => db.IsConnected).Returns(true);
        _mockDatabase.Setup(db => db.Save(order)).Throws(new Exception("Database error"));

        // Act
        var result = _processor.ProcessOrder(order);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void ProcessOrder_SuccessfulProcessing_SetsIsProcessedToTrue()
    {
        // Arrange
        var order = new Order { Id = 1, CustomerEmail = "test@test.com", TotalAmount = 50 };
        _mockDatabase.Setup(db => db.IsConnected).Returns(true);

        // Act
        var result = _processor.ProcessOrder(order);

        // Assert
        Assert.True(result);
        Assert.True(order.IsProcessed);
    }

    
}