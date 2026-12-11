using erpeg.Classes;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace erpeg
{
    public partial class MainWindow : Window
    {
        private readonly Dictionary<SFX, string> sfx = [];
        public HashSet<Key> keysDown = [];
        private TimeSpan lastRender = TimeSpan.Zero;
        private readonly GameStateManager gameState = new();
        private readonly AudioEngine audio = new();
        private readonly SoundHandler soundHandler;
        private readonly GameSession gameSession;
        private const int tilesX = 25;
        private const int tilesY = 14;
        public MainWindow()
        {
            InitializeComponent();
            soundHandler = new SoundHandler(gameState, audio);
            gameSession = new(gameState, GameCanvas, sfxType => audio.PlaySfx(sfx[sfxType]));

            Focusable = true;
            Focus();
            KeyDown += OnKeyDown;
            KeyUp += OnKeyUp;
            Deactivated += (_, _) => keysDown.Clear();
            CompositionTarget.Rendering += GameLoop;

        }
        void GameLoop(object? sender, EventArgs e)
        {
            var args = (RenderingEventArgs)e;
            if (args.RenderingTime == lastRender) return; //safeguard so you dont get 2 frames at the same time

            double deltaTime = lastRender == TimeSpan.Zero ? 0 : (args.RenderingTime - lastRender).TotalSeconds;
            lastRender = args.RenderingTime;
            deltaTime = Math.Min(deltaTime, 0.05); //get a minimum for the same reason basically
            //gameSession.Update(deltaTime, keysDown);
        }
        private void OnKeyDown(object sender, KeyEventArgs e) => keysDown.Add(e.Key);
        private void OnKeyUp(object sender, KeyEventArgs e) => keysDown.Remove(e.Key);

        private void Quit_Click(object sender, RoutedEventArgs e) => this.Close();

        private void Options_Click(object sender, RoutedEventArgs e)
        {
            MenuButtons.Visibility = Visibility.Hidden;
            OptionsGrid.Visibility = Visibility.Visible;
        }

        private void Play_Click(object sender, RoutedEventArgs e)
        {

        }
        private void OptReturn_Click(object sender, RoutedEventArgs e)
        {
            MenuButtons.Visibility = Visibility.Visible;
            OptionsGrid.Visibility = Visibility.Hidden;
        }
    }
}