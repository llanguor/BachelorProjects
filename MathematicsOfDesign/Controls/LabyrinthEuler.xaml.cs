using MathematicsOfDesign.ViewModel.Pages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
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
    /// <summary>
    /// Interaction logic for LabyrinthEuler.xaml
    /// </summary>
    public partial class LabyrinthEuler : UserControl
    {

        #region Fields and Properties


        System.Windows.Threading.DispatcherTimer _labyrinthTimer = new();

        Random _random = new Random();

        public ObservableCollection<ObservableCollection<bool>> Cells { get; }

        #endregion


        #region Constructors

        public LabyrinthEuler()
        {
            InitializeComponent();
            Cells = new();
            fillCells();

            _labyrinthTimer.Interval = new TimeSpan(0, 0, 2);
            _labyrinthTimer.Tick += _labyrinthTimer_IncreaseHeight_Tick;
        }


        #endregion


        #region Methods

        private void _labyrinthTimer_IncreaseHeight_Tick(object? sender, EventArgs e)
        {
            ++VerticalSize;
        }

        public void StartGame()
        {
            _labyrinthTimer?.Start();
        }


        private void fillCells()
        {
            Cells.Clear();
            initCells();
            arrangeValuesInCells();
        }

        private void initCells()
        {
            var row = new ObservableCollection<bool>();
            for (int j = 0; j < HorizontalSize; j++)
            {
                row.Add(true);
            }
            Cells.Add(row);
        }

        private void arrangeValuesInCells()
        {
            for (int c = Cells.Count; c < VerticalSize; c+=2)
            {
                int start = c - 1;
                int center = c;
                int end = c + 1;

                var row = new ObservableCollection<bool>();
                for (int j = 0; j < HorizontalSize; j++)
                {
                    row.Add(j == 0 || j == HorizontalSize - 1);
                }
                Cells.Add(row);

                row = new ObservableCollection<bool>();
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

        public void Move(int dx, int dy)
        {
            int newX = PlayerX + dx;
            int newY = PlayerY + dy;

            if (newX >= 0 && newX < HorizontalSize && newY >= 0 && newY < VerticalSize)
            {
                PlayerX = newX;
                PlayerY = newY;
            }
        }


        #endregion


        #region DependencyProperties

        public int StartRowToShow
        {
            get =>
                (int)GetValue(StartRowToShowProperty);

            set =>
                SetValue(StartRowToShowProperty, value);
        }

        public static readonly DependencyProperty StartRowToShowProperty =
            DependencyProperty.Register(
                nameof(StartRowToShow),
                typeof(int),
                typeof(LabyrinthEuler),
                new FrameworkPropertyMetadata(
                    0,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));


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

        private static object CoerceSize(DependencyObject d, object baseValue)
        {
            int value = (int)baseValue;
            if (value % 2 == 0)
                ++value;

            if (value < 3) return 3;
            if (value > 1000) return 1000;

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

            labyrinth.fillCells();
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
                labyrinth.PlayerX = 1;
                labyrinth.PlayerY = 1;
                labyrinth.fillCells();
            }
            else
            {
                labyrinth.arrangeValuesInCells();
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

            if (lab.Cells[lab.PlayerY][newX])
                return lab.PlayerX;
            else
                return newX;
        }

        private static object CoercePlayerY(DependencyObject d, object baseValue)
        {
            var lab = (LabyrinthEuler)d;
            int newY = (int)baseValue;

            if (lab.Cells[newY][lab.PlayerX])
                return lab.PlayerY;
            else
                return newY; 
        }

        #endregion



    }
}
