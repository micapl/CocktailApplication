using Avalonia.Controls;
using client.ViewModels.SettingsViewModels;

namespace client.Views;

public partial class SettingsView : UserControl
{
    public SettingsView()
    {
        InitializeComponent();
        DataContext ??= new SettingsViewModel();
    }
}