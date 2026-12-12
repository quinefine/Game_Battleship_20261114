using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Game_Battleship
{
    public class Board
    {

        public Board()
        {
        }

        // Creates an array to hold the coordinates on the board

        private int[,] coordinates = new int[10, 10];

        // Creates 2 lists to hold each players list of selectable ship buttons

        private readonly List<Button> PlayerOneShipButtons = new List<Button>();
        private readonly List<Button> PlayerTwoShipButtons = new List<Button>();


        public void SetCoordinates(int row, int col, int value)
        {
            coordinates[row, col] = value;
        }

        public int GetCoordinateValue(int row, int col)
        {
            return coordinates[row, col];
        }

        public int[,] Coordinates
        {
            get { return this.coordinates; }
        }

        //Show team coordinate Labels array

        private Tile[,] tiles = new Tile[10, 10];
        public void addTile(Tile tile)
        {
            tiles[tile.AlphabetToNumber(tile.YLocation) - 1, int.Parse(tile.XLocation) - 1] = tile;
        }
        public Tile getTile(int x, int y)
        {
            return tiles[x, y];
        }

        public Tile[,] Tiles
        {
            get { return this.tiles; }
        }
        private Label[,] labels = new Label[2, 10];
        private Label title;

        public void setTitle(Label titl)
        {
            title = titl;
        }

        public Label getTitle()
        {
            return title;
        }
        public void addLabel(Label label, bool isNumber, int num)
        {
            if (isNumber)
            {
                labels[0, num] = label;
            }
            else
            {
                labels[1, num] = label;
            }
        }
        public Label getLabel(bool isNumber, int num)
        {
            if (isNumber)
            {
                return labels[0, num];
            }
            else
            {
                return labels[1, num];
            }
        }
        // Allows the user to place ships on the board


        //Randomizes ship locations on a player's board

        public void changeVisibilty()
        {
            foreach (Tile tile in tiles)
            {
                if (tile.Visibility == Visibility.Hidden)
                {
                    tile.Visibility = Visibility.Visible;
                }
                else
                {
                    tile.Visibility = Visibility.Hidden;
                }
            }
            foreach (Label label in labels)
            {
                if (label.Visibility == Visibility.Hidden)
                {
                    label.Visibility = Visibility.Visible;
                }
                else
                {
                    label.Visibility = Visibility.Hidden;
                }
            }
            if (title.Visibility == Visibility.Hidden)
            {
                title.Visibility = Visibility.Visible;
            }
            else
            {
                title.Visibility = Visibility.Hidden;
            }
        }
    }
}
