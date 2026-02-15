using BulkCopy.Utils;
using Prism.Mvvm;

namespace BulkCopy.ViewModels;

public class MainWindowViewModel : BindableBase
{
    private readonly AppVersionInfo appVersionInfo = new ();

    public string Title => appVersionInfo.Title;
}