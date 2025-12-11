using HotelBookingSystem.Application.DTOs;
using HotelBookingSystem.WinForms.Helpers;

namespace HotelBookingSystem.WinForms.Views;

public interface IAdminDashboardView
{
    event EventHandler LoadDashboard;
    event TreeViewEventHandler? NodeSelected;
    event TreeViewCancelEventHandler? NodeExpanded;

    void ClearTreeView();
    void AddRootNode(TreeNode node);
    void AddNodeTo(TreeNode? parentNode, TreeNode childNode);
    void ClearChildren(TreeNode parentNode);
    void UpdateNodeTag(TreeNode node, NodeData newData);
    
    void UpdateActionPanel(string title, object? data, List<DashboardAction> actions);
    void UpdateCreatorPanel(string title, object? data);
    void HideActionPanel();
    void ShowError(string message);
    string PromptForInput(string title, string message);
    
    bool ConfirmAction(string title, string message);
    
    void ShowMessage(string message);
}