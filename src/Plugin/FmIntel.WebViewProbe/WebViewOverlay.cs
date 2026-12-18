using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using BepInEx.Logging;
using Microsoft.Web.WebView2.Core;

namespace FmIntel.WebViewProbe;

internal sealed class WebViewOverlay : IDisposable
{
    private const int Hide = 0;
    private const int ShowWithoutActivation = 4;
    private const string WorkspaceUrl = "http://127.0.0.1:3190/fm-intel";
    private const string WorkspaceOpened = "fm-intel-opened";

    private readonly ManualLogSource _log;
    private readonly LocalServices _services;
    private readonly CancellationTokenSource _shutdown = new();
    private readonly Thread _thread;
    private volatile bool _stopping;
    private nint _host;
    private nint _backdrop;
    private CoreWebView2Controller? _controller;
    private bool _requested;
    private bool _shown;
    private bool _starting;
    private string? _panelToken;
    private ulong? _workspaceNavigation;
    private Rectangle _bounds;
    private int _windowGeneration;

    public WebViewOverlay(ManualLogSource log, LocalServices services)
    {
        _log = log;
        _services = services;
        // WebView2 needs an STA window thread that pumps messages, independently of Unity's input loop.
        _thread = new Thread(Run) { IsBackground = true, Name = "FM Intel WebView" };
        _thread.SetApartmentState(ApartmentState.STA);
        _thread.Start();
    }

    public void Dispose()
    {
        _stopping = true;
        _shutdown.Cancel();
        if (_thread.Join(TimeSpan.FromSeconds(2)))
        {
            _shutdown.Dispose();
        }
    }

    private void Run()
    {
        var context = new OverlaySynchronizationContext();
        SynchronizationContext.SetSynchronizationContext(context);
        using var process = Process.GetCurrentProcess();
        nint parent = 0;
        var wasDown = WindowApi.F7IsDown();
        var nextWindowCheck = 0L;

        try
        {
            while (!_stopping)
            {
                WindowApi.PumpMessages();
                context.RunPending();

                if (!WindowApi.IsWindow(parent) && Environment.TickCount64 >= nextWindowCheck)
                {
                    ResetWindow();
                    process.Refresh();
                    parent = process.MainWindowHandle;
                    nextWindowCheck = Environment.TickCount64 + 250;
                }

                var down = WindowApi.F7IsDown();
                if (down && !wasDown && WindowApi.IsForeground(parent))
                {
                    _requested = !_requested;
                    if (_requested)
                    {
                        if (_host == 0)
                        {
                            _ = InitializeAsync(parent);
                        }
                        else if (_controller?.CoreWebView2 is { Source: WorkspaceUrl } workspace
                            && _workspaceNavigation is null && _panelToken is null)
                        {
                            workspace.PostWebMessageAsString(WorkspaceOpened);
                        }
                    }
                }

                wasDown = down;
                UpdateOverlay(parent);
                Thread.Sleep(15);
            }
        }
        catch (Exception exception)
        {
            _log.LogError($"WebView overlay stopped: {exception}");
        }
        finally
        {
            ResetWindow();
        }
    }

    private async Task InitializeAsync(nint parent)
    {
        var generation = _windowGeneration;

        try
        {
            _host = WindowApi.CreateHost(parent);
            if (_host == 0)
            {
                throw new InvalidOperationException($"Unable to create the FM child window ({Marshal.GetLastWin32Error()}).");
            }

            _backdrop = WindowApi.CreateBackdrop(parent);
            if (_backdrop == 0)
            {
                _log.LogWarning("Could not create the FM Intel backdrop.");
            }

            var profile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "FMIntel", "WebViewProbe");
            var environment = await CoreWebView2Environment.CreateAsync(userDataFolder: profile);
            if (_stopping || generation != _windowGeneration)
            {
                return;
            }

            var controller = await environment.CreateCoreWebView2ControllerAsync(_host);
            if (_stopping || generation != _windowGeneration)
            {
                controller.Close();
                return;
            }

            _controller = controller;
            controller.IsVisible = false;
            controller.CoreWebView2.Settings.AreDevToolsEnabled = false;
            controller.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;
            controller.CoreWebView2.WebMessageReceived += OnStartupMessage;
            controller.AcceleratorKeyPressed += (_, args) =>
            {
                if (args.VirtualKey == WindowApi.F7)
                {
                    // Edge also uses F7 for caret browsing. The overlay's key polling owns this shortcut.
                    args.Handled = true;
                }
            };
            controller.CoreWebView2.NavigationStarting += (_, args) =>
            {
                if (args.Uri == WorkspaceUrl)
                {
                    _workspaceNavigation = args.NavigationId;
                }
            };
            controller.CoreWebView2.NavigationCompleted += (_, args) =>
            {
                if (_workspaceNavigation != args.NavigationId)
                {
                    return;
                }

                _workspaceNavigation = null;
                if (args.IsSuccess && args.HttpStatusCode < 400)
                {
                    _log.LogInfo($"WebView loaded: {controller.CoreWebView2.DocumentTitle}.");
                }
                else
                {
                    var status = args.HttpStatusCode >= 400 ? $"HTTP {args.HttpStatusCode}" : args.WebErrorStatus.ToString();
                    ShowStartupFailure($"The workspace could not open ({status}). Check the startup logs or retry.");
                }
            };
            _log.LogInfo("WebView2 created inside the Football Manager client window.");
            _ = StartWorkspaceAsync();
        }
        catch (Exception exception)
        {
            _log.LogError($"WebView2 initialization failed: {exception}");
            if (generation == _windowGeneration)
            {
                ResetWindow();
            }
        }
    }

    private async Task StartWorkspaceAsync()
    {
        if (_starting || _controller is null || _stopping)
        {
            return;
        }

        var generation = _windowGeneration;
        _starting = true;
        try
        {
            ShowStartupPanel();
            await _services.StartAsync(_shutdown.Token);
            if (!_stopping && generation == _windowGeneration)
            {
                _panelToken = null;
                _controller?.CoreWebView2.Navigate(WorkspaceUrl);
            }
        }
        catch (OperationCanceledException) when (_stopping)
        {
        }
        catch (Exception exception)
        {
            if (!_stopping && generation == _windowGeneration)
            {
                ShowStartupFailure(exception.Message);
            }
        }
        finally
        {
            if (generation == _windowGeneration)
            {
                _starting = false;
            }
        }
    }

    private void ShowStartupFailure(string message)
    {
        _log.LogWarning(message);
        try
        {
            Directory.CreateDirectory(LocalServices.LogDirectory);
            File.AppendAllText(Path.Combine(LocalServices.LogDirectory, "startup.log"),
                $"{DateTimeOffset.UtcNow:O} WebView: {message}{Environment.NewLine}");
        }
        catch (Exception exception)
        {
            _log.LogWarning($"Could not write the FM Intel startup log: {exception.Message}");
        }
        ShowStartupPanel(message);
    }

    private void ShowStartupPanel(string? message = null)
    {
        _panelToken = Guid.NewGuid().ToString("N");
        _controller?.CoreWebView2.NavigateToString(StartupPanel.Render(_panelToken, message));
    }

    private void OnStartupMessage(object? sender, CoreWebView2WebMessageReceivedEventArgs args)
    {
        // Only the bundled startup page can ask the native host to start services or open Explorer.
        if (_panelToken is null || args.Source != "about:blank")
        {
            return;
        }

        var message = args.TryGetWebMessageAsString();
        if (message == _panelToken + ":retry")
        {
            _ = StartWorkspaceAsync();
        }
        else if (message == _panelToken + ":logs")
        {
            try
            {
                Directory.CreateDirectory(LocalServices.LogDirectory);
                var explorer = new ProcessStartInfo("explorer.exe") { UseShellExecute = true };
                explorer.ArgumentList.Add(LocalServices.LogDirectory);
                Process.Start(explorer)?.Dispose();
            }
            catch (Exception exception)
            {
                _log.LogWarning($"Could not open the FM Intel logs: {exception.Message}");
            }
        }
    }

    private void UpdateOverlay(nint parent)
    {
        if (_controller is null)
        {
            return;
        }

        var client = WindowApi.ClientBounds(parent);
        var visible = _requested && !WindowApi.IsIconic(parent) && client.Width > 0 && client.Height > 0;
        if (visible)
        {
            var bounds = Rectangle.Inflate(client, -client.Width / 12, -client.Height / 12);
            if (bounds != _bounds || !_shown)
            {
                WindowApi.Place(_host, bounds);
                if (_backdrop != 0)
                {
                    WindowApi.Place(_backdrop, client, behind: _host);
                }
                _controller.Bounds = new Rectangle(Point.Empty, bounds.Size);
                _controller.NotifyParentWindowPositionChanged();
                _bounds = bounds;
            }
        }

        if (_shown != visible)
        {
            _controller.IsVisible = visible;
            WindowApi.ShowWindow(_host, visible ? ShowWithoutActivation : Hide);
            if (_backdrop != 0)
            {
                WindowApi.ShowWindow(_backdrop, visible ? ShowWithoutActivation : Hide);
            }
            _shown = visible;
            _log.LogInfo(visible ? "WebView shown." : "WebView hidden.");
        }
    }

    private void ResetWindow()
    {
        _windowGeneration++;
        _controller?.Close();
        _controller = null;
        if (_backdrop != 0)
        {
            WindowApi.DestroyWindow(_backdrop);
            _backdrop = 0;
        }
        if (_host != 0)
        {
            WindowApi.DestroyWindow(_host);
            _host = 0;
        }

        _requested = _shown = _starting = false;
        _panelToken = null;
        _workspaceNavigation = null;
        _bounds = Rectangle.Empty;
    }
}
