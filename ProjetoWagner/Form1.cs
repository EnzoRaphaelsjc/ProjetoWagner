using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

// Namespace do projeto
namespace ProjetoWagner
{
    public partial class Form1 : Form
    {
        // Variáveis do Icosaedro
        private PointF[] verticesBase;
        private PointF[] verticesTransformados;
        private Tuple<int, int>[] arestas;
        private int[][] faces;
        private Color[] coresDasFaces;

        // Variáveis de Transformação
        private float escala = 1.0f;
        private int translacaoX = 0;
        private int translacaoY = 0;
        private int anguloRotacao = 0;

        // Variáveis de Controle
        private bool desenhoHabilitado = false;
        private Color corDaLinha;
        private List<Color> paletaDeCores;
        private int indiceCorSelecionada = 0;

        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            InicializarPaletaDeCores();
            InicializarIcosaedro();
            ConfigurarTrackBars();

            corDaLinha = paletaDeCores[indiceCorSelecionada];
        }

        private void InicializarPaletaDeCores()
        {
            paletaDeCores = new List<Color>
            {
                Color.Black, Color.Gray, Color.DarkRed, Color.Red, Color.Orange, Color.Yellow,
                Color.White, Color.LightGray, Color.Purple, Color.Blue, Color.Green, Color.Lime
            };
        }

        private void panelCores_Paint(object sender, PaintEventArgs e)
        {
            int colunas = 6;
            int tamanhoQuadrado = 25;
            int margem = 4;

            for (int i = 0; i < paletaDeCores.Count; i++)
            {
                int linha = i / colunas;
                int coluna = i % colunas;
                int x = margem + coluna * (tamanhoQuadrado + margem);
                int y = margem + linha * (tamanhoQuadrado + margem);
                Rectangle areaCor = new Rectangle(x, y, tamanhoQuadrado, tamanhoQuadrado);

                using (SolidBrush brush = new SolidBrush(paletaDeCores[i]))
                {
                    e.Graphics.FillRectangle(brush, areaCor);
                }

                if (i == indiceCorSelecionada)
                {
                    using (Pen canetaDestaque = new Pen(Color.White, 3))
                    {
                        e.Graphics.DrawRectangle(canetaDestaque, areaCor);
                    }
                }
                else
                {
                    e.Graphics.DrawRectangle(Pens.Black, areaCor);
                }
            }
        }

        private void panelCores_MouseClick(object sender, MouseEventArgs e)
        {
            int colunas = 6;
            int tamanhoQuadrado = 25;
            int margem = 4;

            for (int i = 0; i < paletaDeCores.Count; i++)
            {
                int linha = i / colunas;
                int coluna = i % colunas;
                int x = margem + coluna * (tamanhoQuadrado + margem);
                int y = margem + linha * (tamanhoQuadrado + margem);
                Rectangle areaCor = new Rectangle(x, y, tamanhoQuadrado, tamanhoQuadrado);

                if (areaCor.Contains(e.Location))
                {
                    indiceCorSelecionada = i;
                    Color corSelecionada = paletaDeCores[i];
                    corDaLinha = cor(corSelecionada.R, corSelecionada.G, corSelecionada.B);
                    panelCores.Invalidate();
                    this.Invalidate();
                    break;
                }
            }
        }

        private void btnDesenhar_Click(object sender, EventArgs e)
        {
            desenhoHabilitado = true;
            AplicarTransformacoesERedesenhar();
        }

        private void Form1_Load(object sender, EventArgs e) { }

        private void ConfigurarTrackBars()
        {
            trackBarEscala.Minimum = 5;
            trackBarEscala.Maximum = 20;
            trackBarEscala.Value = 10;
            trackBarEscala.Scroll += (s, e) => { escala = trackBarEscala.Value / 10.0f; AplicarTransformacoesERedesenhar(); };

            trackBarRotacao.Minimum = 0;
            trackBarRotacao.Maximum = 3;
            trackBarRotacao.Value = 0;
            trackBarRotacao.Scroll += (s, e) => { anguloRotacao = trackBarRotacao.Value; AplicarTransformacoesERedesenhar(); };

            trackBarX.Minimum = -400;
            trackBarX.Maximum = 400;
            trackBarX.Value = 0;
            trackBarX.Scroll += (s, e) => { translacaoX = trackBarX.Value; AplicarTransformacoesERedesenhar(); };

            trackBarY.Minimum = -300;
            trackBarY.Maximum = 300;
            trackBarY.Value = 0;
            trackBarY.Scroll += (s, e) => { translacaoY = trackBarY.Value; AplicarTransformacoesERedesenhar(); };
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            if (!desenhoHabilitado)
            {
                return;
            }

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            for (int i = 0; i < 10; i++)
            {
                if (i >= faces.Length) break;
                Point[] pontosTriangulo = {
                    Point.Round(verticesTransformados[faces[i][0]]),
                    Point.Round(verticesTransformados[faces[i][1]]),
                    Point.Round(verticesTransformados[faces[i][2]])
                };
                preencherPoligono(e, coresDasFaces[i], pontosTriangulo);
            }
            using (Pen canetaAresta = estiloL(null, corDaLinha, 2))
            {
                foreach (var aresta in arestas)
                {
                    Point p1 = Point.Round(verticesTransformados[aresta.Item1]);
                    Point p2 = Point.Round(verticesTransformados[aresta.Item2]);
                    PintaL(p1.X, p1.Y, p2.X, p2.Y, canetaAresta, e);
                }
            }
        }

        private void InicializarIcosaedro()
        {
            verticesBase = new PointF[12];
            verticesTransformados = new PointF[12];

            // <<< ALTERAÇÃO AQUI: O centro agora é no meio horizontal e no topo vertical.
            PointF centro = new PointF(this.ClientSize.Width / 2f, 200f);

            float raioExterno = 150f;
            float raioInterno = raioExterno / 2f;
            for (int i = 0; i < 6; i++)
            {
                float angulo = (float)(Math.PI / 2 + i * Math.PI / 3);
                verticesBase[i] = new PointF(centro.X + raioExterno * (float)Math.Cos(angulo), centro.Y - raioExterno * (float)Math.Sin(angulo));
            }
            for (int i = 0; i < 6; i++)
            {
                float angulo = (float)(Math.PI / 2 + i * Math.PI / 3 + Math.PI / 6);
                verticesBase[i + 6] = new PointF(centro.X + raioInterno * (float)Math.Cos(angulo), centro.Y - raioInterno * (float)Math.Sin(angulo));
            }
            arestas = new Tuple<int, int>[]
            {
                new Tuple<int, int>(0, 1), new Tuple<int, int>(1, 2), new Tuple<int, int>(2, 3), new Tuple<int, int>(3, 4), new Tuple<int, int>(4, 5), new Tuple<int, int>(5, 0),
                new Tuple<int, int>(7, 9), new Tuple<int, int>(9, 11), new Tuple<int, int>(11, 7), new Tuple<int, int>(6, 8), new Tuple<int, int>(8, 10), new Tuple<int, int>(10, 6),
                new Tuple<int, int>(0, 6), new Tuple<int, int>(0, 7), new Tuple<int, int>(0, 11), new Tuple<int, int>(1, 7), new Tuple<int, int>(1, 8), new Tuple<int, int>(1, 9),
                new Tuple<int, int>(2, 9), new Tuple<int, int>(2, 10),new Tuple<int, int>(2, 8), new Tuple<int, int>(3, 10),new Tuple<int, int>(3, 11),new Tuple<int, int>(3, 9),
                new Tuple<int, int>(4, 11),new Tuple<int, int>(4, 6), new Tuple<int, int>(4, 10), new Tuple<int, int>(5, 6), new Tuple<int, int>(5, 7), new Tuple<int, int>(5, 11)
            };
            faces = new int[][]
            {
                new int[] {7, 9, 11}, new int[] {6, 8, 10}, new int[] {0, 6, 7}, new int[] {0, 7, 5}, new int[] {5, 7, 11}, new int[] {1, 7, 8}, new int[] {1, 8, 9}, new int[] {2, 8, 9},
                new int[] {2, 9, 10},new int[] {3, 9, 10},new int[] {3, 10, 11}, new int[] {4, 10, 11},new int[] {4, 11, 6},new int[] {5, 11, 6}, new int[] {0, 1, 7}, new int[] {1, 2, 9}, new int[] {2, 3, 9},
                new int[] {3, 4, 11},new int[] {4, 5, 11},new int[] {5, 0, 7}
            };
            coresDasFaces = new Color[]
            {
                Color.FromArgb(100, Color.Crimson), Color.FromArgb(100, Color.RoyalBlue), Color.FromArgb(100, Color.SeaGreen), Color.FromArgb(100, Color.Gold), Color.FromArgb(100, Color.DarkOrchid), Color.FromArgb(100, Color.SlateGray),
                Color.FromArgb(100, Color.Tomato), Color.FromArgb(100, Color.Turquoise), Color.FromArgb(100, Color.Orange), Color.FromArgb(100, Color.HotPink)
            };
        }
        private void AplicarTransformacoes()
        {
            // <<< ALTERAÇÃO AQUI: O pivô para as transformações também foi atualizado.
            PointF centro = new PointF(this.ClientSize.Width / 2f, 200f);

            for (int i = 0; i < verticesBase.Length; i++)
            {
                PointF p = verticesBase[i];
                p.X = centro.X + (p.X - centro.X) * escala;
                p.Y = centro.Y + (p.Y - centro.Y) * escala;
                float xRotacionado = p.X - centro.X;
                float yRotacionado = p.Y - centro.Y;
                float tempX = xRotacionado;
                if (anguloRotacao == 1) { xRotacionado = -yRotacionado; yRotacionado = tempX; }
                else if (anguloRotacao == 2) { xRotacionado = -xRotacionado; yRotacionado = -yRotacionado; }
                else if (anguloRotacao == 3) { xRotacionado = yRotacionado; yRotacionado = -tempX; }
                p.X = centro.X + xRotacionado;
                p.Y = centro.Y + yRotacionado;
                p.X += translacaoX;
                p.Y += translacaoY;
                verticesTransformados[i] = p;
            }
        }
        private void AplicarTransformacoesERedesenhar()
        {
            AplicarTransformacoes();
            this.Invalidate();
        }

        #region Primitivas Gráficas Necessárias

        // PRIMITIVA COR
        private Color cor(int r, int g, int b)
        {
            return Color.FromArgb(r, g, b);
        }

        // PRIMITIVA ESTILO LINHA
        private Pen estiloL(float[] estilo, Color cor, int esp)
        {
            Pen caneta = new Pen(cor, esp);
            if (estilo != null && estilo.Length > 0)
                caneta.DashPattern = estilo;
            return caneta;
        }

        // PRIMITIVA LINHA
        private void PintaL(int x1, int y1, int x2, int y2, Pen estilo, PaintEventArgs e)
        {
            e.Graphics.DrawLine(estilo, x1, y1, x2, y2);
        }

        // PRIMITIVA POLIGONO (PREENCHER)
        private void preencherPoligono(PaintEventArgs e, Color cor, Point[] pontos)
        {
            using (SolidBrush fundo = new SolidBrush(cor))
            {
                e.Graphics.FillPolygon(fundo, pontos);
            }
        }

        #endregion
    }
}