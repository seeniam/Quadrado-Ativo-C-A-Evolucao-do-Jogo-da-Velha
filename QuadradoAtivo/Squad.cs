using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Tictactoe
{
    public partial class Squad : Form
    {
        AlAtiveSquad Game;
        public Squad()
        {
            InitializeComponent();
            Game = new AlAtiveSquad();
        }
        //O - ☻
        // X - ▲
        private void cell1_Click(object sender, EventArgs e)
        {
            var myButton = (Button)sender;
            myButton.Enabled = false;
            bool xWin = false;

            string n;
            lblTurn.Text = (Game.getAttacker() == AlAtiveSquad.Player.X) ? n = "▲": n ="*";
           
            lblTurn.Text = n;

            myButton.Text = (Game.getAttacker() == AlAtiveSquad.Player.X) ? "*" : "▲";
           
            Game.setValueOnBoard(int.Parse(myButton.Name.Replace("cell", "")) - 1);
            if (Game.HasWinner(Game.getBoard()))
            {                  
                getIndexes(Game.getIndices());
                lblTurn.Text = (Game.getAttacker() == AlAtiveSquad.Player.X) ? n = "▲" : n = "*" ;
                //lblWin.Text = "Venceu";
                if (MessageBox.Show(this, lblTurn.Text + " VENCEU O JOGO !", "Quadrado Ativo", MessageBoxButtons.OK) == System.Windows.Forms.DialogResult.OK)
                {
                    xWin = (Game.getAttacker() == AlAtiveSquad.Player.X) ? true : false;
                    if (xWin)
                    {
                        txtX.Text = (int.Parse(txtX.Text) + 1).ToString();
                    }
                    else
                    {
                        txtO.Text = (int.Parse(txtO.Text) + 1).ToString();
                    }
                    Game.InitBoard();
                    ResetButton();
                    HabilitaBotao(true);
                }
                Game.clearIndices();
                lblWin.Text = "";
            }
            else if (Game.isDraw(Game.getBoard()))
            {
                MessageBox.Show("Reiniciar Jogo!");
                Game.InitBoard();
                ResetButton();
                HabilitaBotao(true);
            }
            Game.getNextAttacker();
        }



        private void Form1_Load(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, "Jogador ▲ , deseja iniciar o jogo ?", "Iniciar", MessageBoxButtons.YesNo) == System.Windows.Forms.DialogResult.Yes)
            {
                Game.setAttacker(AlAtiveSquad.Player.O);
            }
            else
            {
                Game.setAttacker(AlAtiveSquad.Player.X);
            }
            //txtTurn.Text = Game.getAttacker().ToString() + " , sua vez de JOGAR!";
            string n;
            lblTurn.Text = (Game.getAttacker() == AlAtiveSquad.Player.X) ? n = "*" : n = "▲";


        }

        private void btnResetar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, "Deseja resetar o jogo ?", "Quadrado Ativo", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                txtX.Text = "0";
                txtO.Text = "0";
                Form1_Load(sender, e);
                ResetButton();
                Game.InitBoard();
                HabilitaBotao(true);
            }
        }

        private void ResetButton()
        {
            foreach (Button btn in this.Controls.OfType<Button>())
            {
                if (btn.Text != "&Resetar")
                {
                    btn.Text = "";
                }
            }
        }

        private void HabilitaBotao(bool wen)
        {
            foreach (Button btn in this.Controls.OfType<Button>())
            {
                if (btn.Enabled == false)
                {
                    btn.Enabled = wen;
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ResetButton();
        }

        private void getIndexes(List<int> indexes)
        {
            int ctr = 16;
            foreach (Button btn in this.Controls.OfType<Button>())
            {
                if (btn.Name != "btnResetar")
                {
                    ctr--;
                    foreach (int index in indexes)
                    {
                        if (index == ctr)
                        {
                            btn.Enabled = (btn.Enabled == false) ? true : true;
                            btn.ForeColor = Color.Green;
                        }
                    }
                }
                else {
                    ctr++;
                }

            }
        }


    }
}