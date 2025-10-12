using DistributedSystems.LaboratoryWork.Nuget.Command;
using MathematicsOfDesign.ViewModel.Pages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Printing.IndexedProperties;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MathematicsOfDesign.Controls
{
    public partial class LabyrinthEuler : UserControl
    {

        #region Fields

        Random _random = new();

        System.Windows.Threading.DispatcherTimer _labyrinthTimer = new();

        #endregion


        #region Properties

        public ObservableCollection<List<bool>> Cells { get; }

        #endregion


        #region Constructors

        public LabyrinthEuler()
        {
            InitializeComponent();
            Cells = new();
            FillCells();

            _labyrinthTimer.Interval = new TimeSpan(0, 0, 0, 0, 2000);
            _labyrinthTimer.Tick += _labyrinthTimer_IncreaseHeight_Tick;
            OnMoveLeftCommand = new RelayCommand(_ => Move(-1, 0));
            OnMoveRightCommand = new RelayCommand(_ => Move(1, 0));
            OnMoveUpCommand = new RelayCommand(_ => Move(0, -1));
            OnMoveDownCommand = new RelayCommand(_ => Move(0, 1));
        }


        #endregion


        #region Events

        private void _labyrinthTimer_IncreaseHeight_Tick(object? sender, EventArgs e)
        {
            MoveCells(1);
            if (PlayerY - 2 < 0)
            {
                EndGame();
            }
            else
            {
                PlayerY -= 2;
            }
        }

        #endregion


        #region Methods

        private void MoveCells(int count)
        {
            for(int i = 0; i < count * 2 && Cells.Count > 3; i++)
            {
                Cells.RemoveAt(0);
                ++LabyrinthHeight;
            }
            
            ArrangeValuesInCells();
        }

        public void StartNewGame()
        {
            if (IsGameStarted)
                EndGame();

            LabyrinthHeight = 0;
            PlayerY = 1;
            PlayerX = 1;
            Points = 0;

            FillCells();
            IsPlayerVisible = true;
            IsGameStarted = true;
        }

        public void EndGame()
        {
            PauseGame();
            IsPlayerVisible = false;
            EndGameCommand.Execute(this);
        }

        public void PauseGame()
        {
            IsGameStarted = false;
            _labyrinthTimer.Stop();
        }

        public void UnPauseGame()
        {
            IsGameStarted = true;
            _labyrinthTimer.Start();
        }

        private void FillCells()
        {
            Cells.Clear();
            InitCells();
            ArrangeValuesInCells();
        }

        private void InitCells()
        {
            var row = new List<bool>();
            for (int j = 0; j < HorizontalSize; j++)
            {
                row.Add(true);
            }
            Cells.Add(row);
        }

        private void ArrangeValuesInCells()
        {
            for (int c = Cells.Count; c < VerticalSize; c+=2)
            {
                int start = c - 1;
                int center = c;
                int end = c + 1;

                var row = new List<bool>();
                for (int j = 0; j < HorizontalSize; j++)
                {
                    row.Add(j == 0 || j == HorizontalSize - 1);
                }
                Cells.Add(row);

                row = new List<bool>();
                for (int j = 0; j < HorizontalSize; j++)
                {
                    row.Add(true);
                }
                Cells.Add(row);

                for (int i = 2; i < HorizontalSize - 2; ++i)
                {
                    if (Cells[start][i] == false)
                        continue;

                    Cells[center][i] = _random.Next(5) == 0;
                    if (Cells[center][i])
                        ++i;
                }

                int spaceStartIndex = 1, newExitIndex;
                for (int i = 1; i < HorizontalSize; ++i)
                {
                    if (Cells[center][i])
                    {
                        newExitIndex = _random.Next(spaceStartIndex, i);
                        Cells[end][newExitIndex] = false;

                        ++i;
                        spaceStartIndex = i;
                        continue;
                    }
                }
            }
        }

        private void Move(int dx, int dy)
        {
            PlayerX += dx;
            PlayerY += dy;
        }

        #endregion


        #region DependencyProperties

        public Brush BorderColor
        {
            get => (Brush)GetValue(BorderColorProperty);
            set => SetValue(BorderColorProperty, value);
        }

        public static readonly DependencyProperty BorderColorProperty =
            DependencyProperty.Register(
                nameof(BorderColor),
                typeof(Brush),
                typeof(LabyrinthEuler),
                new FrameworkPropertyMetadata(
                    new SolidColorBrush(Color.FromRgb(40, 10, 42))));

        public int Points
        {
            get =>
                (int)GetValue(PointsProperty);

            set =>
                SetValue(PointsProperty, value);
        }

        public static readonly DependencyProperty PointsProperty =
            DependencyProperty.Register(
                nameof(Points),
                typeof(int),
                typeof(LabyrinthEuler),
                 new FrameworkPropertyMetadata(0));

        public bool IsPlayerVisible
        {
            get =>
                (bool)GetValue(IsPlayerVisibleProperty);

            set =>
                SetValue(IsPlayerVisibleProperty, value);
        }

        public static readonly DependencyProperty IsPlayerVisibleProperty =
            DependencyProperty.Register(
                nameof(IsPlayerVisible),
                typeof(bool),
                typeof(LabyrinthEuler),
                 new FrameworkPropertyMetadata(true));

        public bool IsGameStarted
        {
            get =>
                (bool)GetValue(IsGameStartedProperty);

            set =>
                SetValue(IsGameStartedProperty, value);
        }

        public static readonly DependencyProperty IsGameStartedProperty =
            DependencyProperty.Register(
                nameof(IsGameStarted),
                typeof(bool),
                typeof(LabyrinthEuler),
                 new FrameworkPropertyMetadata(false));

        public int VerticalSize
        {
            get =>
                (int)GetValue(VerticalSizeProperty);

            set =>
                SetValue(VerticalSizeProperty, value);
        }

        public static readonly DependencyProperty VerticalSizeProperty =
            DependencyProperty.Register(
                nameof(VerticalSize),
                typeof(int),
                typeof(LabyrinthEuler),
                new FrameworkPropertyMetadata(
                    30,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    VerticalSizePropertyChangedCallback,
                    CoerceSize));

        public int HorizontalSize
        {
            get =>
                (int)GetValue(HorizontalSizeProperty);

            set =>
                SetValue(HorizontalSizeProperty, value);
        }

        public static readonly DependencyProperty HorizontalSizeProperty =
            DependencyProperty.Register(
                nameof(HorizontalSize),
                typeof(int),
                typeof(LabyrinthEuler),
                new FrameworkPropertyMetadata(
                    30,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    HorizontalSizePropertyChangedCallback,
                    CoerceSize));

        public int LabyrinthHeight
        {
            get =>
                (int)GetValue(LabyrinthHeightProperty);

            set =>
                SetValue(LabyrinthHeightProperty, value);
        }

        public static readonly DependencyProperty LabyrinthHeightProperty =
            DependencyProperty.Register(
                nameof(LabyrinthHeight),
                typeof(int),
                typeof(LabyrinthEuler),
                new FrameworkPropertyMetadata(0));


        private static object CoerceSize(DependencyObject d, object baseValue)
        {

            if (d is not LabyrinthEuler labyrinth)
            {
                throw new ArgumentException("Method can only be called from LabyrinthEuler");
            }

            labyrinth.PauseGame();

            int value = (int)baseValue;
            if (value % 2 == 0)
                ++value;

            if (value < 3) 
                return 3;

            if (value > 1000) 
                return 1000;

            return value;
        }


        private static void HorizontalSizePropertyChangedCallback(
            DependencyObject dependencyObject,
            DependencyPropertyChangedEventArgs eventArgs)
        {
            if (dependencyObject is not LabyrinthEuler labyrinth)
            {
                throw new ArgumentException("Method can only be called from LabyrinthEuler");
            }

            labyrinth.StartNewGame();
        }

        private static void VerticalSizePropertyChangedCallback(
           DependencyObject dependencyObject,
           DependencyPropertyChangedEventArgs eventArgs)
        {
            if (dependencyObject is not LabyrinthEuler labyrinth)
            {
                throw new ArgumentException("Method can only be called from LabyrinthEuler");
            }

            if ((int)eventArgs.NewValue <= (int)eventArgs.OldValue)
            {
                labyrinth.StartNewGame();
            }
            else
            {
                labyrinth.UnPauseGame();
                labyrinth.ArrangeValuesInCells();
            }
        }

        public int PlayerX
        {
            get =>
                (int)GetValue(PlayerXProperty);

            set =>
                SetValue(PlayerXProperty, value);
        }

        public static readonly DependencyProperty PlayerXProperty =
            DependencyProperty.Register(
                nameof(PlayerX),
                typeof(int),
                typeof(LabyrinthEuler),
                new FrameworkPropertyMetadata(
                    1,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    null,
                    CoercePlayerX));

        public int PlayerY
        {
            get =>
                (int)GetValue(PlayerYProperty);

            set =>
                SetValue(PlayerYProperty, value);
        }

        public static readonly DependencyProperty PlayerYProperty =
            DependencyProperty.Register(
                nameof(PlayerY),
                typeof(int),
                typeof(LabyrinthEuler),
                new FrameworkPropertyMetadata(
                    1,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    null,
                    CoercePlayerY));

        private static object CoercePlayerX(DependencyObject d, object baseValue)
        {
            var lab = (LabyrinthEuler)d;
            int newX = (int)baseValue;

            if (newX <= 0 ||
                newX >= lab.HorizontalSize ||
                lab.Cells[lab.PlayerY][newX])
            {
                return lab.PlayerX;
            }
            else
            {
                return newX;
            }    
        }


        private static object CoercePlayerY(DependencyObject d, object baseValue)
        {
            var lab = (LabyrinthEuler)d;
            int newY = (int)baseValue;

            if (!lab._labyrinthTimer.IsEnabled && lab.PlayerY == 1 && newY == 2)
            {
                lab._labyrinthTimer.Start();
            }

            if (newY >= lab.Cells.Count - 1)
            {
                lab.MoveCells(2);
                lab.Points += 30;
                return lab.PlayerY - 4;
            }

            if (newY < 0 ||
                newY >= lab.VerticalSize ||
                lab.Cells[newY][lab.PlayerX])
            {
                return lab.PlayerY;
            }
            else
            {
                if(newY > lab.PlayerY) 
                {
                    lab.Points += 1;
                }
                
                return newY;
            }
        }

        #endregion


        #region DependencyProperties Commands

        public ICommand EndGameCommand
        {
            get =>
                (ICommand)GetValue(EndGameCommandProperty);

            set =>
                SetValue(EndGameCommandProperty, value);
        }

        public static readonly DependencyProperty EndGameCommandProperty
            = DependencyProperty.Register(
                nameof(EndGameCommand),
                typeof(ICommand),
                typeof(LabyrinthEuler));

        public ICommand OnMoveLeftCommand
        {
            get =>
                (ICommand)GetValue(OnMoveLeftCommandProperty);

            set =>
                SetValue(OnMoveLeftCommandProperty, value);
        }

        public static readonly DependencyProperty OnMoveLeftCommandProperty
            = DependencyProperty.Register(
                nameof(OnMoveLeftCommand),
                typeof(ICommand),
                typeof(LabyrinthEuler));

        public ICommand OnMoveRightCommand
        {
            get =>
                (ICommand)GetValue(OnMoveRightCommandProperty);

            set =>
                SetValue(OnMoveRightCommandProperty, value);
        }

        public static readonly DependencyProperty OnMoveRightCommandProperty
            = DependencyProperty.Register(
                nameof(OnMoveRightCommand),
                typeof(ICommand),
                typeof(LabyrinthEuler));

        public ICommand OnMoveUpCommand
        {
            get =>
                (ICommand)GetValue(OnMoveUpCommandProperty);

            set =>
                SetValue(OnMoveUpCommandProperty, value);
        }

        public static readonly DependencyProperty OnMoveUpCommandProperty
            = DependencyProperty.Register(
                nameof(OnMoveUpCommand),
                typeof(ICommand),
                typeof(LabyrinthEuler));

        public ICommand OnMoveDownCommand
        {
            get =>
                (ICommand)GetValue(OnMoveDownCommandProperty);

            set =>
                SetValue(OnMoveDownCommandProperty, value);
        }

        public static readonly DependencyProperty OnMoveDownCommandProperty
            = DependencyProperty.Register(
                nameof(OnMoveDownCommand),
                typeof(ICommand),
                typeof(LabyrinthEuler));

        #endregion



    }
}
