using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace Game_Battleship
{
    public class Game
    {

        // Game constructor

        public Game(string gameState)
        {
            this.gameState = gameState;
            this.Scoreboard = new Scoreboard();
        }

        // Field for holding the first player

        private Player playerOne;

        // Field for holding the second player

        private Player playerTwo;

        // Field for holding the scoreboard

        private Scoreboard scoreboard;

        // Field for holding the game's state

        private string gameState;

        // Sets the game state
        
        public void setGameState(string state)
        {
            this.gameState = state;
        }

        // Gets the game state

        public string getGameState()
        {
            return gameState;
        }

        // Gets the first player

        public Player PlayerOne
        {
            get { return this.playerOne; } 
            set { this.playerOne = value; }
        }

        // Gets the second player

        public Player PlayerTwo
        {
            get { return this.playerTwo; }
            set { this.playerTwo = value; }
        }

        // Gets the scoreboard

        public Scoreboard Scoreboard
        {
            get { return this.scoreboard; }
            set { this.scoreboard = value; }
        }

        // Changes the game's state

        public void SwitchTurn()
        {
            switch (gameState)
            {
                case "Player 1 attacking":
                    gameState = "Inbetween 1";
                    break;

                case "Inbetween 1":
                    gameState = "Player 2 attacking";
                    break;

                case "Player 2 attacking":
                    gameState = "Inbetween 2";
                    break;

                case "Inbetween 2":
                    gameState = "Player 1 attacking";
                    break;

            }
        }

        // Resolves the player who is placing ships right now, null in every other phase

        public Player PlacingPlayer()
        {
            if (gameState == "Player 1 placing")
            {
                return PlayerOne;
            }

            if (gameState == "Player 2 placing")
            {
                return PlayerTwo;
            }

            return null;
        }

        // Check's the opponent matchup

        public bool IsHumanVsCpu()
        {
            return (PlayerOne is HumanPlayer && PlayerTwo is CPUPlayer)
                || (PlayerOne is CPUPlayer && PlayerTwo is HumanPlayer);
        }

        public bool IsKioskMode()
        {
            return PlayerOne is CPUPlayer && PlayerTwo is CPUPlayer;
        }

        public void ConcedeGame()
        {
            if (IsHumanVsCpu())
            {

                if (PlayerOne is HumanPlayer)
                {
                    EndGame(playerTwo, playerOne);
                }

                else
                {
                    EndGame(playerOne, playerTwo);
                }
            }

            else if (gameState == "Player 2 attacking")
            {
                EndGame(PlayerOne, PlayerTwo);
            }

            else
            {
                EndGame(PlayerTwo, PlayerOne);
            }

        }

        // Shows the end game screen

        public void EndGame(Player winner, Player loser)
        {
            
            if (gameState == "GameOver")
                return;

            winner.MarkWinner();

            winner.WinCount++;
            loser.LossCount++;

            gameState = "GameOver";

            // Changed to && limits changeVisibility toggle to human vs human

            if (PlayerOne is HumanPlayer && PlayerTwo is HumanPlayer)
            {
                if (winner == playerOne)
                {
                    playerTwo.OceanBoard.changeVisibilty();
                    playerTwo.TargetBoard.changeVisibilty();
                }
                else
                {
                    playerOne.OceanBoard.changeVisibilty();
                    playerOne.TargetBoard.changeVisibilty();
                }
            }

            MessageBox.Show($"{winner.Name} wins!!!");

            Scoreboard.UpdateScoreboard(winner, loser);

        }
    }
}
