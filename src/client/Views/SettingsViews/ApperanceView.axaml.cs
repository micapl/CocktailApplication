using Avalonia.Controls;
using client.ViewModels.SettingsViews;

namespace client.Views.SettingsViews;

public partial class AppearanceView : UserControl
{
    public AppearanceView()
    {
        InitializeComponent();
        DataContext = new AppearanceViewModel();
    }
}