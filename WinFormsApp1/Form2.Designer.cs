namespace WinFormsApp1
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridViewLivros;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            dataGridViewLivros = new DataGridView();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewLivros).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewLivros
            // 
            dataGridViewLivros.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewLivros.Location = new Point(12, 12);
            dataGridViewLivros.Name = "dataGridViewLivros";
            dataGridViewLivros.Size = new Size(776, 426);
            dataGridViewLivros.TabIndex = 0;
            dataGridViewLivros.CellContentClick += dataGridViewLivros_CellContentClick;
            // 
            // button1
            // 
            button1.Location = new Point(690, 389);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 1;
            button1.Text = "Voltar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(dataGridViewLivros);
            Name = "Form2";
            Text = "Form2";
            ((System.ComponentModel.ISupportInitialize)dataGridViewLivros).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button button1;
    }
}
