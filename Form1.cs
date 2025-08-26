using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Xo_Game.Properties;

namespace Xo_Game
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Color White = Color.FromArgb(255, 255, 255);
            Pen WhitePen = new Pen(White);
            WhitePen.Width = 5;
            WhitePen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            WhitePen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
            e.Graphics.DrawLine(WhitePen, 300, 120, 590, 120);
            e.Graphics.DrawLine(WhitePen, 300, 222, 590, 222);
            e.Graphics.DrawLine(WhitePen, 400, 20, 400, 320);
            e.Graphics.DrawLine(WhitePen, 488, 20, 488, 320);

        }
        enum enPlayer { Player1, Player2 };
         enum enWinner { Player1,Player2,Draw,GameInProgress};
        private struct stGameStatus
        {
            public int PlayCount;
            public bool GameOver;
            public enWinner Winner;
           
        }
        private stGameStatus GameStatus = new stGameStatus();
        private enPlayer PlayerTurn = enPlayer.Player1;

        private  void ResetButton(Button btn)
        {
            btn.Tag = "?";
            btn.Image=Resources.question_mark_96;
            btn.BackColor=Color.Transparent;    


        }
        private void ResetGame()
        {
            ResetButton(button1);
            ResetButton(button2);
            ResetButton(button3);
            ResetButton(button4);
            ResetButton(button5);
            ResetButton(button6);
            ResetButton(button7);
            ResetButton(button8);
            ResetButton(button9);
            
            GameStatus.PlayCount = 0;
            GameStatus.GameOver = false;
            GameStatus.Winner = enWinner.GameInProgress;
            PlayerTurn = enPlayer.Player1;
            lblTurn.Text = "Player 1";
            lblWinner.Text="In Progress";


        }
        void EndGame()
        {
            lblTurn.Text = "Game Over";
            if (GameStatus.Winner == enWinner.Player1)
            {
                lblWinner.Text = "Player 1";
            }
            else if (GameStatus.Winner == enWinner.Player2)
            {
                lblWinner.Text = "Player 2";
            }
            else
            {
                lblWinner.Text = "Draw";
            }
            MessageBox.Show("Game Over","Game Over",MessageBoxButtons.OK,MessageBoxIcon.Information);
        }
        void ChangeImage(Button btn)
        {
            if (btn.Tag == "?")
            {
                if (PlayerTurn == enPlayer.Player1)
                {

                    btn.Image = Resources.X;
                    PlayerTurn = enPlayer.Player2;
                    lblTurn.Text = "Player 2";
                    btn.Tag = "X";

                }
                else
                {

                    btn.Image = Resources.O;
                    PlayerTurn = enPlayer.Player1;
                    lblTurn.Text = "Player 1";
                    btn.Tag = "O";

                }
                GameStatus.PlayCount++;
                CheckForWinner();
                return;
            }
            else
            {
                MessageBox.Show("Invalid Move", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }
        void button_Click(object sender, EventArgs e)
        {
            if (GameStatus.GameOver == true)
            {
                MessageBox.Show("Game Over. Please reset the game to play again.", "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            Button btn = (Button)sender;
            ChangeImage(btn);
        }
        private bool CheckValues(Button btn1,Button btn2, Button btn3)
        {
            if (btn1.Tag.ToString() == btn2.Tag.ToString() && btn2.Tag.ToString() == btn3.Tag.ToString() && btn1.Tag.ToString() != "?")
            {
                 if (btn1.Tag == "X")
                {
                    GameStatus.Winner = enWinner.Player1;
                }
                else
                {
                    GameStatus.Winner = enWinner.Player2;
                }
                btn1.BackColor = Color.Lime;
                btn2.BackColor = Color.Lime;
                btn3.BackColor = Color.Lime;
                GameStatus.GameOver = true;
                EndGame();
                return true;
            }
            return false;

        }
        void CheckForWinner()
        {
            if (CheckValues(button1, button2, button3)) return;
            if (CheckValues(button4, button5, button6)) return;
            if (CheckValues (button7, button8, button9)) return;
            if (CheckValues(button1, button4, button7)) return;
            if (CheckValues(button2, button5, button8)) return;
            if (CheckValues(button3, button6, button9)) return;
            if (CheckValues(button1, button5, button9)) return;
            if (CheckValues(button3, button5, button7)) return;
            if (GameStatus.PlayCount == 9)
            {
                GameStatus.Winner = enWinner.Draw;
                GameStatus.GameOver = true;
                EndGame();
                return;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button10_Click(object sender, EventArgs e)
        {
            ResetGame();
        }
    }
}
