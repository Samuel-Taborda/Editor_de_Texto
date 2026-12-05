
using System.ComponentModel;
using System.Drawing;
using System.IO;

namespace EditordeTexto
{
    public partial class Form1 : Form
    {
        StringReader leitura = null;
        bool negrito = false;
        public Form1()
        {
            InitializeComponent();
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {

        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("Você quer salvar o arquivo?", "Salvar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Salvar();
                Novo();
            }
            else
            {
                Novo();
            }

        }

        private void btn_salvar_Click(object sender, EventArgs e)
        {
            Salvar();
        }

        private void Novo()
        {
            rtb_texto.Text = "";
            rtb_texto.Focus();
        }

        private void Abrir()
        {
            try
            {
                openFileDialog1.Filter = "(*.txt) | *.txt";
                if (openFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    FileStream arquivo = new FileStream(openFileDialog1.FileName, FileMode.OpenOrCreate, FileAccess.Read);
                    StreamReader ler = new StreamReader(arquivo);
                    ler.BaseStream.Seek(0, SeekOrigin.Begin);
                    this.rtb_texto.Text = "";
                    string linha = ler.ReadLine();
                    while (linha != null)
                    {
                        this.rtb_texto.Text = linha + "\n";
                        linha = ler.ReadLine();
                    }

                    ler.Close();
                }
            }
            catch
            {
                MessageBox.Show("ERRO!\n Erro na captaçao de texto", "Erro!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Salvar()
        {
            try
            {
                saveFileDialog1.Filter = ".txt | .txt";
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {

                    FileStream arquivo = new FileStream(saveFileDialog1.FileName, FileMode.OpenOrCreate, FileAccess.Write);

                    StreamWriter cfb_stremWriter = new StreamWriter(arquivo);
                    cfb_stremWriter.Flush();
                    cfb_stremWriter.BaseStream.Seek(0, SeekOrigin.Begin);
                    cfb_stremWriter.Write(rtb_texto.Text);
                    cfb_stremWriter.Flush();
                    cfb_stremWriter.Close();

                }
            }
            catch
            {
                MessageBox.Show("ERRO!", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Copiar()
        {
            if (rtb_texto.SelectionLength > 0)
            {
                rtb_texto.Copy();
            }
            else
            {
                MessageBox.Show("ERRO!\nNenhum texto selecionado!");
            }
        }

        private void Colar()
        {
            rtb_texto.Paste();
        }

        private void Negrito()
        {
            string fonte = null;
            float tamanho = 0;
            fonte = rtb_texto.Font.Name;
            tamanho = rtb_texto.Font.Size;

            if (negrito == false)
            {
                rtb_texto.SelectionFont = new Font(fonte, tamanho, FontStyle.Bold);
                negrito = true;
            }
            else
            {
                rtb_texto.SelectionFont = new Font(fonte, tamanho, FontStyle.Regular);
                negrito = false;
            }
        }

        private void Sublinhado()
        {
            if (rtb_texto.SelectionLength > 0)
            {
                string font = rtb_texto.SelectionFont.Name;
                FontStyle l = rtb_texto.SelectionFont.Style;
                if (l.HasFlag(FontStyle.Underline))
                {
                    rtb_texto.SelectionFont = new Font(font, rtb_texto.Font.Size, (l & ~FontStyle.Underline));
                }
                else
                {
                    rtb_texto.SelectionFont = new Font(font, rtb_texto.Font.Size, FontStyle.Underline | l);
                }
            }
            else
            {
                MessageBox.Show("ERRO!\nNenhum texto selecionado!");
            }
        }

        private void Italico()
        {
            if (rtb_texto.SelectionFont.Style.HasFlag(FontStyle.Italic))
            {
                if (rtb_texto.SelectionFont.Style.HasFlag(FontStyle.Underline))
                {
                    rtb_texto.SelectionFont = new Font(rtb_texto.SelectionFont.Name, rtb_texto.SelectionFont.Size, FontStyle.Regular | FontStyle.Underline);
                }
                else
                {
                    rtb_texto.SelectionFont = new Font(rtb_texto.SelectionFont.Name, rtb_texto.SelectionFont.Size, FontStyle.Regular);
                }
            }
            else
            {
                FontStyle fo = rtb_texto.SelectionFont.Style;
                if (fo.HasFlag(FontStyle.Underline))
                {
                    rtb_texto.SelectionFont = new Font(rtb_texto.SelectionFont.Name, rtb_texto.SelectionFont.Size, FontStyle.Italic | FontStyle.Underline);
                }
                else
                {
                    rtb_texto.SelectionFont = new Font(rtb_texto.SelectionFont.Name, rtb_texto.SelectionFont.Size, FontStyle.Italic);
                }
            }
        }

        private void alinharEsquerda()
        {
            rtb_texto.SelectionAlignment = HorizontalAlignment.Left;
        }

        private void alinharDireita()
        {
            rtb_texto.SelectionAlignment = HorizontalAlignment.Right;
        }

        private void alinharCentro()
        {
            rtb_texto.SelectionAlignment = HorizontalAlignment.Center;
        }

        private void Imprimir()
        {
            printDialog1.Document = printDocument1;
            string texto = this.rtb_texto.Text;
            leitura = new StringReader(texto);
            if (printDialog1.ShowDialog() == DialogResult.OK)
            {
                this.printDocument1.Print();
            }
        }

        private void novoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Novo();
        }

        private void salvarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Salvar();
        }

        private void btn_abrir_Click(object sender, EventArgs e)
        {
            Abrir();
        }

        private void abrirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Abrir();
        }

        private void btn_copiar_Click(object sender, EventArgs e)
        {
            Copiar();
        }

        private void btn_colar_Click(object sender, EventArgs e)
        {
            Colar();
        }

        private void copiarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Copiar();
        }

        private void colarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Colar();
        }

        private void btn_negrito_Click(object sender, EventArgs e)
        {
            Negrito();
        }

        private void negritoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Negrito();
        }

        private void sublinhadoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Sublinhado();
        }

        private void btn_sublinhado_Click(object sender, EventArgs e)
        {
            Sublinhado();
        }

        private void btn_italico_Click(object sender, EventArgs e)
        {
            Italico();
        }

        private void itálicoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Italico();
        }

        private void btn_esqurerda_Click(object sender, EventArgs e)
        {
            alinharEsquerda();
        }

        private void btn_centro_Click(object sender, EventArgs e)
        {
            alinharCentro();
        }

        private void btn_direita_Click(object sender, EventArgs e)
        {
            alinharDireita();
        }

        private void centralizarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            alinharCentro();
        }

        private void esquerdaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            alinharEsquerda();
        }

        private void direitaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            alinharDireita();
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            double linhasPagina = 0;
            float posY = 0;
            int cont = 0;
            float margemEsquerda = e.MarginBounds.Left - 50;
            float margemSuperior = e.MarginBounds.Top - 50;
            if (margemEsquerda < 5)
            {
                margemEsquerda = 20;
            }
            if (margemSuperior < 5)
            {
                margemSuperior = 20;
            }
            Font fonte = this.rtb_texto.Font;
            SolidBrush pincel = new SolidBrush(Color.Black);
            linhasPagina = e.MarginBounds.Height / fonte.GetHeight(e.Graphics);
            string linha = leitura.ReadLine();
            while (cont < linhasPagina)
            {
                posY = (margemSuperior + (cont * fonte.GetHeight(e.Graphics)));
                e.Graphics.DrawString(linha, fonte, pincel, margemEsquerda, posY, new StringFormat());
                cont++;
                linha = leitura.ReadLine();
            }
            if (linha != null)
            {
                e.HasMorePages = true;
            }
            else
            {
                e.HasMorePages = false;
            }
            pincel.Dispose();
        }

        private void imprimirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Imprimir();
        }
    }
}
