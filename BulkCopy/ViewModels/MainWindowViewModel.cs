using System.Threading.Tasks;
using BulkCopy.Utils;
using CommunityToolkit.Mvvm.Input;
using Prism.Mvvm;

namespace BulkCopy.ViewModels;

public class MainWindowViewModel : BindableBase
{
    private readonly AppVersionInfo appVersionInfo = new ();
    private string baseDirectoryPath;
    private string destDirectoryPath;
    private string sourceFileListText;
    private string executionLog;

    public string Title => appVersionInfo.Title;

    public string BaseDirectoryPath { get => baseDirectoryPath; set => SetProperty(ref baseDirectoryPath, value); }

    public string DestDirectoryPath { get => destDirectoryPath; set => SetProperty(ref destDirectoryPath, value); }

    public string SourceFileListText
    {
        get => sourceFileListText;
        set => SetProperty(ref sourceFileListText, value);
    }

    public string ExecutionLog { get => executionLog; set => SetProperty(ref executionLog, value); }

    public AsyncRelayCommand CopyFilesCommand => new AsyncRelayCommand(() => Task.CompletedTask);
}