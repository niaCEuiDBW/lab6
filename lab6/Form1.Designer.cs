namespace lab6
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            txtRows = new TextBox();
            txtCols = new TextBox();
            btnCreate = new Button();
            btnCalc = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(109, 15);
            label1.TabIndex = 0;
            label1.Text = "Количество строк:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(233, 9);
            label2.Name = "label2";
            label2.Size = new Size(130, 15);
            label2.TabIndex = 1;
            label2.Text = "Количество столбцов:";
            // 
            // txtRows
            // 
            txtRows.Location = new Point(127, 6);
            txtRows.Name = "txtRows";
            txtRows.Size = new Size(100, 23);
            txtRows.TabIndex = 2;
            txtRows.Text = "4";
            txtRows.TextChanged += textBox1_TextChanged;
            // 
            // txtCols
            // 
            txtCols.Location = new Point(369, 6);
            txtCols.Name = "txtCols";
            txtCols.Size = new Size(100, 23);
            txtCols.TabIndex = 3;
            txtCols.Text = "5";
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(233, 109);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(75, 23);
            btnCreate.TabIndex = 4;
            btnCreate.Text = "button1";
            btnCreate.UseVisualStyleBackColor = true;
            // 
            // btnCalc
            // 
            btnCalc.Location = new Point(394, 139);
            btnCalc.Name = "btnCalc";
            btnCalc.Size = new Size(75, 23);
            btnCalc.TabIndex = 5;
            btnCalc.Text = "button2";
            btnCalc.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCalc);
            Controls.Add(btnCreate);
            Controls.Add(txtCols);
            Controls.Add(txtRows);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtRows;
        private TextBox txtCols;
        private Button btnCreate;
        private Button btnCalc;
    }
}
