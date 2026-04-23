using System;
using System.Collections.Generic;

namespace AppJogodaVelha
{
    public partial class MainPage : ContentPage
    {
        string vez = "X";
        bool JogoAcabou = false;

        public MainPage()
        {
            InitializeComponent();
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            if (JogoAcabou) return;

            Button btn = (Button)sender;

            if (!btn.IsEnabled) return;

            btn.Text = "X";
            btn.IsEnabled = false;
            vez = "O";

            if (VerificarVitoria("X"))
            {
                JogoAcabou = true;
                await DisplayAlertAsync("Vitória", "Você ganhou!", "OK");
                Resetar();
                return;
            }

            if (Empate())
            {
                await DisplayAlertAsync("Empate", "O jogo empatou!", "OK");
                Resetar();
                return;
            }

            // IA joga
            JogadaIA();

            if (VerificarVitoria("O"))
            {
                JogoAcabou = true;
                await DisplayAlertAsync("Fim de jogo", "A IA ganhou!", "OK");
                Resetar();
                return;
            }

            if (Empate())
            {
                await DisplayAlertAsync("Empate", "O jogo empatou!", "OK");
                Resetar();
                return;
            }

            vez = "X";
        }

        //ia funcionamento 
        private void JogadaIA()
        {
         
            if (TentarJogada("O")) return;

           
            if (TentarJogada("X")) return;

       
            if (btn21.IsEnabled)
            {
                Marcar(btn21);
                return;
            }

            
            Button[] cantos = { btn10, btn12, btn30, btn32 };
            foreach (var b in cantos)
            {
                if (b.IsEnabled)
                {
                    Marcar(b);
                    return;
                }
            }

            
            List<Button> livres = GetLivres();
            if (livres.Count == 0) return;

            Random rnd = new Random();
            Marcar(livres[rnd.Next(livres.Count)]);
        }

        private bool TentarJogada(string jogador)
        {
            foreach (var b in GetLivres())
            {
                b.Text = jogador;

                if (VerificarVitoria(jogador))
                {
                    b.Text = "O";
                    b.IsEnabled = false;
                    return true;
                }

                b.Text = "";
            }

            return false;
        }

        private void Marcar(Button b)
        {
            b.Text = "O";
            b.IsEnabled = false;
        }

        private List<Button> GetLivres()
        {
            List<Button> livres = new List<Button>();

            if (btn10.IsEnabled) livres.Add(btn10);
            if (btn11.IsEnabled) livres.Add(btn11);
            if (btn12.IsEnabled) livres.Add(btn12);
            if (btn20.IsEnabled) livres.Add(btn20);
            if (btn21.IsEnabled) livres.Add(btn21);
            if (btn22.IsEnabled) livres.Add(btn22);
            if (btn30.IsEnabled) livres.Add(btn30);
            if (btn31.IsEnabled) livres.Add(btn31);
            if (btn32.IsEnabled) livres.Add(btn32);

            return livres;
        }

        // verificase se alguém ganhou
        private bool VerificarVitoria(string j)
        {
            return
                (btn10.Text == j && btn11.Text == j && btn12.Text == j) ||
                (btn20.Text == j && btn21.Text == j && btn22.Text == j) ||
                (btn30.Text == j && btn31.Text == j && btn32.Text == j) ||
                (btn10.Text == j && btn20.Text == j && btn30.Text == j) ||
                (btn11.Text == j && btn21.Text == j && btn31.Text == j) ||
                (btn12.Text == j && btn22.Text == j && btn32.Text == j) ||
                (btn10.Text == j && btn21.Text == j && btn32.Text == j) ||
                (btn12.Text == j && btn21.Text == j && btn30.Text == j);
        }
        // verifica se deu velha

        private bool Empate()
        {
            return !btn10.IsEnabled && !btn11.IsEnabled && !btn12.IsEnabled &&
                   !btn20.IsEnabled && !btn21.IsEnabled && !btn22.IsEnabled &&
                   !btn30.IsEnabled && !btn31.IsEnabled && !btn32.IsEnabled;
        }

     
        private void Resetar()
        {
            Button[] todos = { btn10, btn11, btn12, btn20, btn21, btn22, btn30, btn31, btn32 };

            foreach (var b in todos)
            {
                b.Text = "";
                b.IsEnabled = true;
            }

            vez = "X";
            JogoAcabou = false;
        }
    }
}



