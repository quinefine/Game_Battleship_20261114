using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows;
using System.Windows.Shapes;

namespace Game_Battleship
{
    public class Scoreboard
    {

        // File for holding the player scores

        private readonly string filePath = "Scoreboard.txt";
        
        // Field to hold the players currently playing a game

        private List<Player> currentPlayers;

        // Field to hold the players already on the scoreboard

        private List<Player> recordedPlayers;

        // Each player has a Name, WinCount, and LossCount. These will be displayed on the scoreboard
        // The player also has a bool for WonGame

        public void UpdateScoreboard(Player winner, Player loser)
        {
            // This method will be bypassed if both players are CPUs
            if (!(winner is CPUPlayer && loser is CPUPlayer))
            {
                currentPlayers = new List<Player>();

                // Only human players will be added to the scoreboard, and only if they actually entered a name

                if (winner is HumanPlayer && winner.Name != "Player 1" && winner.Name != "Player 2")
                {this.currentPlayers.Add(winner);}

                if (loser is HumanPlayer && loser.Name != "Player 1" && loser.Name != "Player 2")
                {this.currentPlayers.Add(loser);}

                if (File.Exists(filePath))
                {
                    recordedPlayers = ReadScoreboard();

                    using (StreamWriter sw = new StreamWriter(filePath))
                    {
                        // Updates scores if on the recordedPlayers list
                        // Adds the player to the recordedPlayers list if not already on it

                        this.recordedPlayers = CheckUpdateScoreboard(this.recordedPlayers, this.currentPlayers);

                        // Plan is to re-write the text file after collecting the records on it

                        foreach (Player r in recordedPlayers)
                        {
                            sw.WriteLine($"{r.Name},{r.WinCount},{r.LossCount}");
                        }
                    }
                }

                else
                {
                    // If file does not exist then we will create and write the first line to it

                    using (StreamWriter sw = new StreamWriter(filePath, append: true))
                    {
                        foreach (Player c in currentPlayers)
                        {
                            sw.WriteLine($"{c.Name},{c.WinCount},{c.LossCount}");
                        }

                    }
                }
            }
        }

        // Returns the number of recorded wins for a player

        public int RecordedWinCount(string name)
        {
            int wins = 0;

            if (CheckFile())
            {
                List<Player> previousPlayers = ReadScoreboard();

                foreach (Player p in previousPlayers)
                {
                    if (p.Name == name)
                    {
                        wins = p.WinCount;
                    }
                }
            }

            return wins;
        }

        // Checks the scoreboard file to see if it exists/if its empty

        public bool CheckFile()
        {
            bool fileExists = false;
            FileInfo info = new FileInfo(filePath);

            //if the file exists and is not empty
            if (File.Exists(filePath) && info.Length != 0)
            {
                fileExists = true;
            }

            return fileExists;
        }

        // Adds/Updates player scores on the scoreboard 

        private List<Player> CheckUpdateScoreboard(List<Player> existing, List<Player> incoming)
        {
            
            // For every player in the existing file

            foreach (Player i in incoming)
            {
                bool onFile = false;

                // Checking both players in the incoming list

                foreach (Player e in existing)
                {
                    // If the name matches (will add toLower later to catch discrepancies for capitalization)

                    if (i.Name == e.Name)
                    {
                        onFile = true;

                        // If the incoming player won the game, increment the win count

                        if (i.WonGame)
                        {
                            e.WinCount++;
                        }

                        // Else increment the loss count

                        else
                        {
                            e.LossCount++;
                        }
                    }
                }

                // If the incoming name is not already on the existing list then we will add them to the list

                if (!onFile)
                {
                    existing.Add(new Player(i.Name, i.WinCount, i.LossCount));
                }
            }

            return existing;
        }

        // Reads the scoreboard file

        public List<Player> ReadScoreboard()
        {

            using (StreamReader sr = new StreamReader(filePath))
            {

                this.recordedPlayers = new List<Player>();

                while (!sr.EndOfStream)
                {

                    string record = sr.ReadLine();
                    

                    if (!string.IsNullOrWhiteSpace(record))
                    {
                       
                        string[] parts = record.Split(',');

                        string name = parts[0];
                        int wins = int.Parse(parts[1]);
                        int losses = int.Parse(parts[2]);


                        Player local = new Player(name, wins, losses);

                        this.recordedPlayers.Add(local);

                    }
                }

                return this.recordedPlayers;

            }   
        }
    }
}
