using System;
using System.Windows.Forms;
using System.Drawing;
using System.Deployment.Internal;

namespace CampoMinado
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public int tamanhoTabuleiro = 13;
        public int[,,] mapa;
        public int[,] mapaDemarcado;

        public int numeroMarcadores = 0;
        public int numeroBombas = 50;
        public int bombasDemarcadas = 0;
        

        public bool shiftON = false;
        public bool primeiroCLique = false;

        private void Form1_Load(object sender, EventArgs e)
        {
            numeroMarcadores = numeroBombas;

            lblNmrMarcadores.Text = numeroMarcadores.ToString();

            mapa = new int[tamanhoTabuleiro, tamanhoTabuleiro, 2];

            mapaDemarcado = new int[tamanhoTabuleiro, tamanhoTabuleiro];
            this.Focus();

            int Cod = 0;
            
            for (int linha = 0; linha < tamanhoTabuleiro; linha++)
            {
                for (int coluna = 0; coluna < tamanhoTabuleiro; coluna++)
                {
                    Cod++;
                    Button btn = new Button();
                    btn.Width = 43;
                    btn.Height = 43;
                    btn.Left = coluna * btn.Width;
                    btn.Top = linha * btn.Height;

                    btn.Tag = (linha, coluna); // guarda a posição na tag
                    btn.Click += botao_clicado;
                    btn.MouseDown += mouse_click;
                    btn.Name = Cod.ToString();
                    

                    btn.Font = new Font("Arial", 12, FontStyle.Bold);

                    pnlCampo.Controls.Add(btn);
                    btn.TabStop = false;
                }
            }
            this.ActiveControl = null;
            this.Focus();
            
            
        }

        public void GerarBombas(object primBtn, int positionX, int positionY)
        {
            Random random = new Random();
            int[,,] Posicoes = new int[tamanhoTabuleiro, tamanhoTabuleiro, 2];
            for (int i = 0; i < numeroBombas; i++)
            {
                int posX;
                int posY;
                do
                {
                    posX = random.Next(0, tamanhoTabuleiro);
                    posY = random.Next(0, tamanhoTabuleiro);
                } while (posX == positionX && posY == positionY);


                Posicoes[posX, posY, 0] = 1; //marca q tem bomba aqui
            }
            mapa = Posicoes;
            for(int i = 0; i < tamanhoTabuleiro; i++)
            {
                for(int j = 0; j < tamanhoTabuleiro; j++)
                {
                    Console.Write(mapa[i, j, 0] + " ");
                }
                Console.WriteLine();
            }

        }



        private void botao_clicado(object sender, EventArgs e)
        {
            Button botao = sender as Button;
            var posicao = ((int linha, int coluna))botao.Tag;
            Console.WriteLine(botao.Name);

            void Verificando(int linha, int coluna)
            {
                int contador = 0;
                int[,] limitador = new int[2, 2];
                int linhaMax = tamanhoTabuleiro - 1;



                limitador[0, 1] = -1;
                limitador[1, 1] = 2;
                limitador[0, 0] = -1;
                limitador[1, 0] = 2;


                if (posicao.linha == linhaMax || posicao.linha == 0 || posicao.coluna == linhaMax || posicao.coluna == 0)
                {
                    switch (posicao.linha)
                    {
                        case 0:
                            limitador[0, 0] = 0;
                            break;
                        case int n when n == linhaMax:
                            limitador[1, 0] = 1;
                            break;
                        default:
                            limitador[0, 0] = -1;
                            limitador[1, 0] = 2;
                            break;

                    }
                    switch (posicao.coluna)
                    {
                        case 0:
                            limitador[0, 1] = 0;
                            break;
                        case int n when n == linhaMax:

                            limitador[1, 1] = 1;
                            break;
                        default:
                            limitador[0, 1] = -1;
                            limitador[1, 1] = 2;
                            break;
                    }
                }

                for (int i = limitador[0, 0]; i < limitador[1, 0]; i++)
                {
                    for (int j = limitador[0, 1]; j < limitador[1, 1]; j++)
                    {
                        if (mapa[posicao.linha + i, posicao.coluna + j, 0] == 1)
                        {

                        }
                    }
                }

            }
            

            if (!primeiroCLique)
            {
                primeiroCLique = true;
                GerarBombas(botao, posicao.linha, posicao.coluna);
            }
           
            if (botao.Text == "")
            {
                //clickou na bomba
                if (mapa[posicao.linha, posicao.coluna, 0] == 1)
                {

                    botao.Text = "*";
                    MessageBox.Show("Você perdeu!");
                    Reiniciar();
                }

                //clicou onde n tem bomba
                else
                {
                    botao.BackColor = Color.DarkGray;

                    int contador = 0;
                    int[,] limitador = new int[2, 2];
                    int linhaMax = tamanhoTabuleiro - 1;



                    limitador[0, 1] = -1;
                    limitador[1, 1] = 2;
                    limitador[0, 0] = -1;
                    limitador[1, 0] = 2;


                    if (posicao.linha == linhaMax || posicao.linha == 0 || posicao.coluna == linhaMax || posicao.coluna == 0)
                    {
                        switch (posicao.linha)
                        {
                            case 0:
                                limitador[0, 0] = 0;
                                break;
                            case int n when n == linhaMax:
                                limitador[1, 0] = 1;
                                break;
                            default:
                                limitador[0, 0] = -1;
                                limitador[1, 0] = 2;
                                break;

                        }
                        switch (posicao.coluna)
                        {
                            case 0:
                                limitador[0, 1] = 0;
                                break;
                            case int n when n == linhaMax:

                                limitador[1, 1] = 1;
                                break;
                            default:
                                limitador[0, 1] = -1;
                                limitador[1, 1] = 2;
                                break;
                        }
                    }
                    
                    for (int i = limitador[0, 0]; i < limitador[1, 0]; i++)
                    {
                        for (int j = limitador[0, 1]; j < limitador[1, 1]; j++)
                        {
                            if (mapa[posicao.linha + i, posicao.coluna + j, 0] == 1)
                            {
                                contador++;
                                Verificando(posicao.linha, posicao.coluna);
                            }
                        }
                    }

                    


                    botao.Text = contador.ToString();
                }
            }
            this.ActiveControl = null;
            this.Focus();
        }



        private void mouse_click(object sender, MouseEventArgs e)
        {

            
            if (e.Button == MouseButtons.Right)
            {
                Button botao = sender as Button;
                var posicao = ((int linha, int coluna))botao.Tag;

                if (botao.Text == "" && numeroMarcadores > 0)
                {
                    numeroMarcadores--;
                    botao.ForeColor = Color.Red;
                    botao.Text = "|>";
                    mapa[posicao.linha, posicao.coluna, 1] = 1;
                }
                else if (botao.Text == "|>")
                {
                    numeroMarcadores++;
                    bombasDemarcadas--;
                    botao.ForeColor = SystemColors.ControlText;
                    botao.Text = "";
                    mapa[posicao.linha, posicao.coluna, 1] = 0;
                }
            }

            lblNmrMarcadores.Text = numeroMarcadores.ToString();



            //Console.WriteLine("===========");

            //for (int i = 0; i < tamanhoTabuleiro; i++)
            //{
            //    for (int j = 0; j < tamanhoTabuleiro; j++)
            //    {
            //        Console.Write(mapa[i, j, 0] + " ");
            //    }
            //    Console.WriteLine();
            //}

            //Console.WriteLine("------------");

            //for (int i = 0; i < tamanhoTabuleiro; i++)
            //{
            //    for (int j = 0; j < tamanhoTabuleiro; j++)
            //    {
            //        Console.Write(mapa[i, j, 1] + " ");
            //    }
            //    Console.WriteLine();
            //}
            //Console.WriteLine("Bombas demarcadas: " + bombasDemarcadas);
            //Console.WriteLine("===========");


            bool iguais = true;

            for (int i = 0; i < tamanhoTabuleiro; i++)
            {
                for (int j = 0; j < tamanhoTabuleiro; j++)
                {
                    if (mapa[i, j, 0] != mapa[i, j, 1])
                    {
                        iguais = false;
                        break;
                    }
                }
                if (!iguais) break;
            }



            if (iguais && primeiroCLique && numeroMarcadores == 0)
            {
                MessageBox.Show("Você ganhou!");
                Reiniciar();
            }
        }

        private void Reiniciar()
        {
            numeroMarcadores = numeroBombas;
            lblNmrMarcadores.Text = numeroMarcadores.ToString();
            mapa = new int[tamanhoTabuleiro, tamanhoTabuleiro, 2];
            mapaDemarcado = new int[tamanhoTabuleiro, tamanhoTabuleiro];
            primeiroCLique = false;
            foreach (Control controle in pnlCampo.Controls)
            {
                if (controle is Button)
                {
                    Button botao = controle as Button;
                    botao.Text = "";
                    botao.BackColor = SystemColors.Control;
                    botao.ForeColor = SystemColors.ControlText;
                }
            }
        }

        private void form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.ShiftKey)
            {
                shiftON = true;
            }
        }
        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.ShiftKey)
            {
                shiftON = false;
            }
        }

        private void Form1_KeyPress(object sender, KeyPressEventArgs e)
        {
            Console.WriteLine("sla");
        }
    }
}
