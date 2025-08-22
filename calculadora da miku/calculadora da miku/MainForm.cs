/*
 * Criado por SharpDevelop.
 * Usuário: Alunos
 * Data: 19/08/2025
 * Hora: 21:33
 * 
 * Para alterar este modelo use Ferramentas | Opções | Codificação | Editar Cabeçalhos Padrão.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace calculadora_da_miku
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
	
		
		
		void Button2Click(object sender, EventArgs e)
		{
			double n1, n2, sub;
			n1 = double.Parse(textBox1.Text);
			n2 = double.Parse(textBox2.Text);
			sub = n1 - n2;
			label2.Text = sub.ToString();
		}
		
		void Button3Click(object sender, EventArgs e)
		{
			double n1, n2, mult;
			n1 = double.Parse(textBox1.Text);
			n2 = double.Parse(textBox2.Text);
			mult = n1 * n2;
			label2.Text = mult.ToString();
		}
		
		void Button4Click(object sender, EventArgs e)
		{
			double n1, n2, div;
			n1 = double.Parse(textBox1.Text);
			n2 = double.Parse(textBox2.Text);
			div = n1 / n2;
			label2.Text = div.ToString();
		}
		
		void Button1Click(object sender, EventArgs e)
		{
			double n1, n2, soma;
			n1 = double.Parse(textBox1.Text);
			n2 = double.Parse(textBox2.Text);
			soma = n1 + n2;
			label2.Text = soma.ToString();
		}
		}
	}

