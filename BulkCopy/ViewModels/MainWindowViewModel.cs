using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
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
    private bool allowOverwrite = true;

    public MainWindowViewModel()
    {
        CopyFilesCommand = new AsyncRelayCommand(CopyFilesAsync);
    }

    public string Title => appVersionInfo.Title;

    public string BaseDirectoryPath { get => baseDirectoryPath; set => SetProperty(ref baseDirectoryPath, value); }

    public string DestDirectoryPath { get => destDirectoryPath; set => SetProperty(ref destDirectoryPath, value); }

    public string SourceFileListText
    {
        get => sourceFileListText;
        set => SetProperty(ref sourceFileListText, value);
    }

    public string ExecutionLog { get => executionLog; set => SetProperty(ref executionLog, value); }

    public bool AllowOverwrite { get => allowOverwrite; set => SetProperty(ref allowOverwrite, value); }

    public AsyncRelayCommand CopyFilesCommand { get; }

    private async Task CopyFilesAsync()
    {
        var log = new StringBuilder();
        var successCount = 0;
        var failCount = 0;

        log.AppendLine("=== BulkCopy Execution Log ===");
        log.AppendLine($"Base Directory : {BaseDirectoryPath}");
        log.AppendLine($"Dest Directory : {DestDirectoryPath}");
        log.AppendLine($"Start Time     : {DateTime.Now}");
        log.AppendLine();

        try
        {
            if (string.IsNullOrWhiteSpace(BaseDirectoryPath) || string.IsNullOrWhiteSpace(DestDirectoryPath))
            {
                log.AppendLine("ERROR: Base or Dest directory is not specified.");
                ExecutionLog = log.ToString();
                return;
            }

            if (!Directory.Exists(BaseDirectoryPath))
            {
                log.AppendLine("ERROR: Base directory does not exist.");
                ExecutionLog = log.ToString();
                return;
            }

            if (!Directory.Exists(DestDirectoryPath))
            {
                Directory.CreateDirectory(DestDirectoryPath);
                log.AppendLine("Dest directory did not exist. Created automatically.");
            }

            var files = SourceFileListText?
                            .Split(new[] { "\r\n", "\n", }, StringSplitOptions.RemoveEmptyEntries)
                            .Select(f => f.Trim())
                            .Where(f => !string.IsNullOrWhiteSpace(f))
                            .Distinct()
                            .ToList()
                        ?? new List<string>();

            foreach (var fileName in files)
            {
                var sourcePath = Path.Combine(BaseDirectoryPath, fileName);
                var destPath = Path.Combine(DestDirectoryPath, fileName);

                try
                {
                    if (!File.Exists(sourcePath))
                    {
                        log.AppendLine($"[NOT FOUND] {fileName}");
                        failCount++;
                        continue;
                    }

                    await Task.Run(() =>
                    {
                        File.Copy(sourcePath, destPath, AllowOverwrite);
                    });

                    log.AppendLine($"[COPIED] {fileName}");
                    successCount++;
                }
                catch (Exception ex)
                {
                    log.AppendLine($"[FAILED] {fileName} - {ex.Message}");
                    failCount++;
                }
            }

            log.AppendLine();
            log.AppendLine($"Completed.");
            log.AppendLine($"Copied : {successCount}");
            log.AppendLine($"Failed : {failCount}");
            log.AppendLine($"End Time : {DateTime.Now}");
        }
        catch (Exception ex)
        {
            log.AppendLine("FATAL ERROR:");
            log.AppendLine(ex.ToString());
        }

        ExecutionLog = log.ToString();
    }
}