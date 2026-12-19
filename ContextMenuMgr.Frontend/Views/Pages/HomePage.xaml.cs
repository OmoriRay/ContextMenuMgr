using ContextMenuMgr.Frontend.ViewModels;

namespace ContextMenuMgr.Frontend.Views.Pages;

public partial class HomePage : System.Windows.Controls.Page
{
    public HomePage(ShellViewModel shell)
    {
        InitializeComponent();
        DataContext = shell;
    }
}
