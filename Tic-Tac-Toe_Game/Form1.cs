using System;
using System.Drawing;
using System.Windows.Forms;
using Tic_Tac_Toe_Game.Properties;

namespace Tic_Tac_Toe_Game
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        enum enPlayerTurn
        {
            Player1,
            Player2
        }
        enPlayerTurn PlayerTurn;

        enum enWinner
        {
            Player1,
            Player2,
            Draw,
            InProgress
        }


        struct stGameStatus
        {
            public enWinner Winner;
            public short PlayCount;
            public bool GameOver;
        }
        stGameStatus GameStatus;

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Color color = Color.FromArgb(255, 255, 255, 255);
            Pen pen = new Pen(color);
            pen.Width = 10;
            pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
            e.Graphics.DrawLine(pen, 490, 40, 490, 370);
            e.Graphics.DrawLine(pen, 600, 40, 600, 370);
            e.Graphics.DrawLine(pen, 380, 150, 710, 150);
            e.Graphics.DrawLine(pen, 380, 260, 710, 260);
        }

        void ResetBtn(Button btn)
        {
            btn.Image = Resources.question_mark_96;
            btn.Enabled = true;
            btn.BackColor = Color.Black;
            btn.Tag = "?";


        }

        void DisableBtn(Button btn)
        {
            btn.Enabled = false;

        }

        void GameReset()
        {
            ResetBtn(btn1);
            ResetBtn(btn2);
            ResetBtn(btn3);
            ResetBtn(btn4);
            ResetBtn(btn5);
            ResetBtn(btn6);
            ResetBtn(btn7);
            ResetBtn(btn8);
            ResetBtn(btn9);


            PlayerTurn = enPlayerTurn.Player1;
            lblPlayerTurn.Text = "Player 1";
            GameStatus.Winner = enWinner.InProgress;
            lblWinnerName.Text = "In Progress";
            GameStatus.PlayCount = 0;
        }
        void GameStop()
        {
            DisableBtn(btn1);
            DisableBtn(btn2);
            DisableBtn(btn3);
            DisableBtn(btn4);
            DisableBtn(btn5);
            DisableBtn(btn6);
            DisableBtn(btn7);
            DisableBtn(btn8);
            DisableBtn(btn9);

        }
       public void WinningScreen(Button btn)
        {
            if (btn.Tag.ToString()=="X")
            {
                
                GameStatus.Winner = enWinner.Player1;
                lblPlayerTurn.Text = "-----";
                lblWinnerName.Text = "Player 1";
                MessageBox.Show("Game Ended", "Confirm", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (btn.Tag.ToString() == "O")
            {
                GameStatus.Winner = enWinner.Player2;
                lblPlayerTurn.Text = "-----";
                lblWinnerName.Text = "Player 2";
                MessageBox.Show("Game Ended", "Confirm", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        public bool CheckValues(Button btn1, Button btn2, Button btn3)
        {
            if (btn1.Tag.ToString() != "?" && btn1.Tag == btn2.Tag && btn1.Tag == btn3.Tag) 
            {
                btn1.BackColor = Color.Green;
                btn2.BackColor = Color.Green;
                btn3.BackColor = Color.Green;
                WinningScreen(btn1);
                GameStop();
                return true;
            }
            return false;
            
        }

        void CheckWinner()
        {
            if (CheckValues(btn1, btn2, btn3))
                return;
            if (CheckValues(btn1, btn4, btn7))
                return;
            if(CheckValues(btn4, btn5, btn6))
                return;
            if(CheckValues(btn7, btn8, btn9))
                return;
            if(CheckValues(btn2, btn5, btn8))
                return;
            if(CheckValues(btn3, btn6, btn9))
                return;
            if(CheckValues(btn1, btn5, btn9))
                return;
            if(CheckValues(btn3, btn5, btn7))
                return;
        }

        public void ChangeImage(Button btn)
        {
            if (btn.Tag.ToString() == "?")
            {
                switch (PlayerTurn)
                {
                    case enPlayerTurn.Player1:
                        btn.Image = Resources.X;
                        PlayerTurn = enPlayerTurn.Player2;
                        lblPlayerTurn.Text = "Player 2";
                        btn.Tag = "X";
                        GameStatus.PlayCount++;
                        CheckWinner();
                        break;

                    case enPlayerTurn.Player2:
                        btn.Image = Resources.O;
                        PlayerTurn = enPlayerTurn.Player1;
                        lblPlayerTurn.Text = "Player 1";
                        btn.Tag = "O";
                        GameStatus.PlayCount++;
                        CheckWinner();
                        break;

                }
            }
            else
            {
                MessageBox.Show("it is already choosen","Error",MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            if(GameStatus.PlayCount==9 && GameStatus.Winner ==enWinner.InProgress)
            {

                lblPlayerTurn.Text = "GameOver";
                GameStatus.Winner = enWinner.Draw;
                lblWinnerName.Text = "Draw";
                MessageBox.Show("Game Ended", "Confirm", MessageBoxButtons.OK, MessageBoxIcon.Information);  
            }

        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btn_Click(object sender, EventArgs e)
        {
            ChangeImage((Button)sender);
        }

        

        private void btnRestart_Click(object sender, EventArgs e)
        {
            GameReset();
        }
    }
}
