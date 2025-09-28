using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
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
    public partial class LabyrinthDFS : UserControl
    {
        #region Constructors

        public LabyrinthDFS()
        {
            InitializeComponent();
            Cells = new();
            fillCells();
        }

        #endregion


        #region Fields and Properties

        Random _random = new Random();

        public ObservableCollection<ObservableCollection<bool>> Cells
        {
            get;
        }

        #endregion


        #region Methods

        private void fillCells()
        {
            Cells.Clear();
            initCells();
            arrangeValuesInCells();
        }

        private void initCells()
        {
            for (int i = 0; i < VerticalSize; ++i)
            {
                var row = new ObservableCollection<bool>();
                for (int j = 0; j < HorizontalSize; j++)
                {
                    row.Add(i % 2 == 0 || j % 2 == 0);
                }
                Cells.Add(row);
            }
        }

        private void arrangeValuesInCells()
        {
            List<(int i, int j)> avalaibleNeighbours = new();
            Stack<(int i, int j)> stack = new();
            int iRoomSize = VerticalSize / 2;
            int jRoomSize = HorizontalSize / 2;
            bool[,] visitedRooms = new bool[iRoomSize, jRoomSize];

            (int i, int j) currentRoom = (0, 0);
            visitedRooms[currentRoom.i, currentRoom.j] = true;


            do
            {
                avalaibleNeighbours.Clear();

                if (currentRoom.i > 0 && !visitedRooms[currentRoom.i - 1, currentRoom.j])
                    avalaibleNeighbours.Add((currentRoom.i - 1, currentRoom.j));
                if (currentRoom.j > 0 && !visitedRooms[currentRoom.i, currentRoom.j - 1])
                    avalaibleNeighbours.Add((currentRoom.i, currentRoom.j - 1));
                if (currentRoom.i < iRoomSize - 1 && !visitedRooms[currentRoom.i + 1, currentRoom.j])
                    avalaibleNeighbours.Add((currentRoom.i + 1, currentRoom.j));
                if (currentRoom.j < jRoomSize - 1 && !visitedRooms[currentRoom.i, currentRoom.j + 1])
                    avalaibleNeighbours.Add((currentRoom.i, currentRoom.j + 1));

                if (avalaibleNeighbours.Count > 0)
                {
                    var nextNeighbourId = _random.Next(0, avalaibleNeighbours.Count);
                    var nextRoom = avalaibleNeighbours[nextNeighbourId];
                    (int i, int j) wallToRemove = (
                        (nextRoom.i * 2 + 1 + currentRoom.i * 2 + 1) / 2,
                        (nextRoom.j * 2 + 1 + currentRoom.j * 2 + 1) / 2);

                    Cells[wallToRemove.i][wallToRemove.j] = false;

                    visitedRooms[nextRoom.i, nextRoom.j] = true;
                    stack.Push(nextRoom);
                    currentRoom = nextRoom;
                    continue;
                }
                else
                {
                    currentRoom = stack.Pop();
                }
            }
            while (stack.Count > 0);

        }

        #endregion


        #region DependencyProperties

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
                typeof(LabyrinthDFS),
                new FrameworkPropertyMetadata(
                    30,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    PropertyChangedCallback,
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
                typeof(LabyrinthDFS),
                new FrameworkPropertyMetadata(
                    30,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    PropertyChangedCallback,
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


        private static void PropertyChangedCallback(
            DependencyObject dependencyObject,
            DependencyPropertyChangedEventArgs eventArgs)
        {
            if (dependencyObject is not LabyrinthDFS labyrinth)
            {
                throw new ArgumentException("Method can only be called from LabyrinthDFS");
            }

            labyrinth.fillCells();
        }

        #endregion

    }
}
