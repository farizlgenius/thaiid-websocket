using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Input;
using Fleck;
using ThaiIdLibrary;
using System.Windows.Media;

namespace WebSocket
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private NotifyIcon _trayIcon;
        private string[] _readerList;
        ThaiId lib = null;
        private bool isAuto = true;
        WebSocketServer server;
        public MainWindow()
        {
            InitializeComponent();
            CreateTrayIcon();
            lib = new ThaiId();
            _readerList = lib.listReaders();
            comboBoxListReader.ItemsSource = _readerList;
            comboBoxListReader.SelectedIndex = 0;
        }

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            DragMove();

        }

        private void CreateTrayIcon()
        {
            _trayIcon = new NotifyIcon()
            {
                Icon = new Icon("tray.ico"),
                Visible = true,
                Text = "Socket Setting",
                ContextMenuStrip = new ContextMenuStrip()
            };
            _trayIcon.ContextMenuStrip.Items.Add("Show", null, (s, e) => ShowWindow());
            _trayIcon.ContextMenuStrip.Items.Add("Exit", null, (s, e) => ExitApp());

            _trayIcon.DoubleClick += (s, e) => ShowWindow();

        }

        private void ShowWindow()
        {
            this.Show();
            this.WindowState = WindowState.Normal;
            this.Activate();
        }

        private void ExitApp()
        {
            _trayIcon.Visible = false;
            Close();
        }

        protected override void OnStateChanged(EventArgs e)
        {
            base.OnStateChanged(e);
            if (WindowState == WindowState.Minimized)
            {
                Hide(); // hide window, keep tray icon
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            _trayIcon.Dispose();
            base.OnClosed(e);
        }

        private void btnStart_Click(object sender, RoutedEventArgs e)
        {
            string? reader = comboBoxListReader.SelectedItem as string;
            string port = textBoxPort.Text.Trim();
            string data = "";
            
            // Thaiid
            if (reader != null && lib.isReaderConnected(reader)) 
            {
                btnStop.IsEnabled = true;
                btnStart.IsEnabled = false;
                comboBoxListReader.IsEnabled = false;
                textBoxPort.IsEnabled = false;
                server = new WebSocketServer($"ws://127.0.0.1:{port}");
                textBlockConsole.Text = $"Server started @:127.0.0.1:{port}";
                textBlockConsole.Foreground = System.Windows.Media.Brushes.White;
                server.Start(ws =>
                {

                    string path = ws.ConnectionInfo.Path;
                    Debug.WriteLine(path);

                    ws.OnOpen = () =>
                    {
                        lib.StartContinueReadThaiIDData();
                        isAuto = true;
                        while (isAuto)
                        {
                            data = lib.ContinueReadThaiIDData(reader);
                            Debug.WriteLine(data);
                            ws.Send(data);

                        }


                    };
                    ws.OnClose = () =>
                    {
                        isAuto = false;
                        lib.StopContinueReadThaiIDData();
                        Debug.WriteLine("Close");
                        ws.Send("Close");
                    };


                });
            }
            else
            {
                textBlockConsole.Text = "No Selected reader or Selected reader is detached";
                textBlockConsole.Foreground = System.Windows.Media.Brushes.Red;
            }

            // Osmond
            

        }

        private void btnStop_Click(object sender, RoutedEventArgs e)
        {
            textBlockConsole.Text = "Server stopped.";
            btnStop.IsEnabled = false;
            btnStart.IsEnabled = true;
            comboBoxListReader.IsEnabled = true;
            textBoxPort.IsEnabled = true;
            isAuto = false;
            Debug.WriteLine("Stop");
            lib.StopContinueReadThaiIDData();
            server.Dispose();
            

        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            _readerList = lib.listReaders();
            comboBoxListReader.ItemsSource = _readerList;
            comboBoxListReader.SelectedIndex = 0;

        }
    }
}