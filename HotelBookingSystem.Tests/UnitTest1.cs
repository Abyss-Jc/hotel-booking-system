using NUnit.Framework;
using Moq;
using HotelBookingSystem.WinForms.Presenters;
using HotelBookingSystem.WinForms.Views;
using HotelBookingSystem.Application.Interfaces;
using HotelBookingSystem.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using HotelBookingSystem.WinForms.Helpers;

namespace HotelBookingSystem.Tests.Presenters
{
    [TestFixture]
    public class AdminDashboardPresenterTests
    {
        private Mock<IAdminDashboardView> _mockView;
        private Mock<IHotelService> _mockHotelService;
        private Mock<IUserService> _mockUserService;
        // Other service mocks can be added as needed
        private AdminDashboardPresenter _presenter;

        [SetUp]
        public void Setup()
        {
            _mockView = new Mock<IAdminDashboardView>();
            _mockHotelService = new Mock<IHotelService>();
            _mockUserService = new Mock<IUserService>();
            
            // We use real instances of other services if needed, or mock them similarly
            var mockRoomService = new Mock<IRoomService>();
            var mockFloorService = new Mock<IFloorService>();
            var mockAssetService = new Mock<IAssetService>();
            var mockRoomAssetService = new Mock<IRoomAssetService>();
            var mockBookingService = new Mock<IBookingService>();
            var mockFoodOrderService = new Mock<IFoodOrderService>();
            var mockRoomTypeService = new Mock<IRoomTypeService>();
            var mockFoodOptionService = new Mock<IFoodOptionService>();

            _presenter = new AdminDashboardPresenter(
                _mockView.Object,
                _mockHotelService.Object,
                mockRoomService.Object,
                mockFloorService.Object,
                mockAssetService.Object,
                mockRoomAssetService.Object,
                mockBookingService.Object,
                mockFoodOrderService.Object,
                mockRoomTypeService.Object,
                mockFoodOptionService.Object,
                _mockUserService.Object,
                1 // AdminId
            );
        }

        // TEST 1: Verify that loading the dashboard fetches hotels and populates the tree view
        [Test]
        public async Task LoadDashboard_ShouldFetchHotels_AndPopulateTree()
        {
            // Arrange
            var fakeHotels = new List<HotelDto> 
            { 
                new HotelDto { HotelId = 1, Name = "Hotel Test" } 
            };
            
            _mockHotelService.Setup(s => s.GetAllHotelsAsync())
                             .ReturnsAsync(fakeHotels);

            // Act
            // Simulate the view raising the LoadDashboard event
            _mockView.Raise(v => v.LoadDashboard += null, EventArgs.Empty);

            // Assert
            // 1. Was the service called?
            _mockHotelService.Verify(s => s.GetAllHotelsAsync(), Times.Once);
            
            // 2. Was the tree cleared?
            _mockView.Verify(v => v.ClearTreeView(), Times.Once);

            // 3. Was the root node "All Hotels" added?
            _mockView.Verify(v => v.AddNodeTo(null, It.Is<System.Windows.Forms.TreeNode>(n => n.Text == "All Hotels")), Times.Once);
            
            // 4. Was the returned hotel node added?
            // Note: Here we verify that AddNodeTo is called with a parent node (Root) and the child (Hotel)
            // Since it's hard to assert the exact TreeNode instance, we check that it was called for the specific hotel:
            _mockView.Verify(v => v.AddNodeTo(It.IsAny<System.Windows.Forms.TreeNode>(), It.Is<System.Windows.Forms.TreeNode>(n => n.Text == "Hotel Test")), Times.Once);
        }

        // TEST 2: Verify that a user is promoted when selected and confirmed
        [Test]
        public async Task PromoteUser_ShouldCallService_WhenUserSelected_AndConfirmed()
        {
            // Arrange
            var selectedUser = new UserDto { UserId = 5, Username = "Juan", Roles = new List<string> { "User" } };
            
            // Setup the view to return this user when asked
            _mockView.Setup(v => v.SelectedUserInGrid).Returns(selectedUser);
            
            // Configure the view to not show an error and indicate the user is not already admin
            // (Validation logic is in the presenter; assume it passes)
            
            // Act
            // Raise the context menu click event
            _mockView.Raise(v => v.PromoteUserClick += null, EventArgs.Empty);

            // Assert
            // Verify the promotion service was called with ID 5
            _mockUserService.Verify(s => s.PromoteToAdminAsync(5), Times.Once);
            
            // Verify a success message was shown
            _mockView.Verify(v => v.ShowMessage(It.Is<string>(s => s.Contains("promoted"))), Times.Once);
            
            // Verify the users list was reloaded
            _mockUserService.Verify(s => s.GetAllUsersAsync(), Times.Once);
        }
    }
}