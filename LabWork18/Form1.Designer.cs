namespace Lab18_Variant13
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblArrayInput = new System.Windows.Forms.Label();
            this.txtArrayInput = new System.Windows.Forms.TextBox();
            this.btnSolveArray = new System.Windows.Forms.Button();
            this.txtArrayResult = new System.Windows.Forms.TextBox();
            this.lblRows = new System.Windows.Forms.Label();
            this.lblCols = new System.Windows.Forms.Label();
            this.txtRows = new System.Windows.Forms.TextBox();
            this.txtCols = new System.Windows.Forms.TextBox();
            this.lblMatrixInput = new System.Windows.Forms.Label();
            this.txtMatrixInput = new System.Windows.Forms.TextBox();
            this.btnCreateMatrix = new System.Windows.Forms.Button();
            this.txtMatrixResult = new System.Windows.Forms.TextBox();
            this.lblThirdColRows = new System.Windows.Forms.Label();
            this.txtThirdColRow1 = new System.Windows.Forms.TextBox();
            this.txtThirdColRow2 = new System.Windows.Forms.TextBox();
            this.btnSumThirdColumn = new System.Windows.Forms.Button();
            this.lblSecondRowCols = new System.Windows.Forms.Label();
            this.txtSecondRowCol1 = new System.Windows.Forms.TextBox();
            this.txtSecondRowCol2 = new System.Windows.Forms.TextBox();
            this.btnProductSecondRow = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblArrayInput
            // 
            this.lblArrayInput.AutoSize = true;
            this.lblArrayInput.Location = new System.Drawing.Point(12, 9);
            this.lblArrayInput.Name = "lblArrayInput";
            this.lblArrayInput.Size = new System.Drawing.Size(246, 16);
            this.lblArrayInput.TabIndex = 0;
            this.lblArrayInput.Text = "1) Одновимірний масив (через пробіл):";
            // 
            // txtArrayInput
            // 
            this.txtArrayInput.Location = new System.Drawing.Point(15, 28);
            this.txtArrayInput.Multiline = true;
            this.txtArrayInput.Name = "txtArrayInput";
            this.txtArrayInput.Size = new System.Drawing.Size(520, 50);
            this.txtArrayInput.TabIndex = 1;
            // 
            // btnSolveArray
            // 
            this.btnSolveArray.Location = new System.Drawing.Point(15, 84);
            this.btnSolveArray.Name = "btnSolveArray";
            this.btnSolveArray.Size = new System.Drawing.Size(160, 30);
            this.btnSolveArray.TabIndex = 2;
            this.btnSolveArray.Text = "Обчислити";
            this.btnSolveArray.UseVisualStyleBackColor = true;
            this.btnSolveArray.Click += new System.EventHandler(this.btnSolveArray_Click);
            // 
            // txtArrayResult
            // 
            this.txtArrayResult.Location = new System.Drawing.Point(15, 120);
            this.txtArrayResult.Multiline = true;
            this.txtArrayResult.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtArrayResult.Name = "txtArrayResult";
            this.txtArrayResult.Size = new System.Drawing.Size(520, 180);
            this.txtArrayResult.TabIndex = 3;
            // 
            // lblRows
            // 
            this.lblRows.AutoSize = true;
            this.lblRows.Location = new System.Drawing.Point(12, 320);
            this.lblRows.Name = "lblRows";
            this.lblRows.Size = new System.Drawing.Size(53, 16);
            this.lblRows.TabIndex = 4;
            this.lblRows.Text = "Рядки:";
            // 
            // lblCols
            // 
            this.lblCols.AutoSize = true;
            this.lblCols.Location = new System.Drawing.Point(140, 320);
            this.lblCols.Name = "lblCols";
            this.lblCols.Size = new System.Drawing.Size(71, 16);
            this.lblCols.TabIndex = 5;
            this.lblCols.Text = "Стовпці:";
            // 
            // txtRows
            // 
            this.txtRows.Location = new System.Drawing.Point(71, 317);
            this.txtRows.Name = "txtRows";
            this.txtRows.Size = new System.Drawing.Size(50, 22);
            this.txtRows.TabIndex = 6;
            // 
            // txtCols
            // 
            this.txtCols.Location = new System.Drawing.Point(217, 317);
            this.txtCols.Name = "txtCols";
            this.txtCols.Size = new System.Drawing.Size(50, 22);
            this.txtCols.TabIndex = 7;
            // 
            // lblMatrixInput
            // 
            this.lblMatrixInput.AutoSize = true;
            this.lblMatrixInput.Location = new System.Drawing.Point(12, 351);
            this.lblMatrixInput.Name = "lblMatrixInput";
            this.lblMatrixInput.Size = new System.Drawing.Size(244, 16);
            this.lblMatrixInput.TabIndex = 8;
            this.lblMatrixInput.Text = "2) Двовимірний масив (через пробіл):";
            // 
            // txtMatrixInput
            // 
            this.txtMatrixInput.Location = new System.Drawing.Point(15, 370);
            this.txtMatrixInput.Multiline = true;
            this.txtMatrixInput.Name = "txtMatrixInput";
            this.txtMatrixInput.Size = new System.Drawing.Size(520, 60);
            this.txtMatrixInput.TabIndex = 9;
            // 
            // btnCreateMatrix
            // 
            this.btnCreateMatrix.Location = new System.Drawing.Point(15, 436);
            this.btnCreateMatrix.Name = "btnCreateMatrix";
            this.btnCreateMatrix.Size = new System.Drawing.Size(160, 30);
            this.btnCreateMatrix.TabIndex = 10;
            this.btnCreateMatrix.Text = "Створити масив";
            this.btnCreateMatrix.UseVisualStyleBackColor = true;
            this.btnCreateMatrix.Click += new System.EventHandler(this.btnCreateMatrix_Click);
            // 
            // txtMatrixResult
            // 
            this.txtMatrixResult.Location = new System.Drawing.Point(15, 472);
            this.txtMatrixResult.Multiline = true;
            this.txtMatrixResult.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtMatrixResult.Name = "txtMatrixResult";
            this.txtMatrixResult.Size = new System.Drawing.Size(520, 140);
            this.txtMatrixResult.TabIndex = 11;
            // 
            // lblThirdColRows
            // 
            this.lblThirdColRows.AutoSize = true;
            this.lblThirdColRows.Location = new System.Drawing.Point(560, 370);
            this.lblThirdColRows.Name = "lblThirdColRows";
            this.lblThirdColRows.Size = new System.Drawing.Size(163, 16);
            this.lblThirdColRows.TabIndex = 12;
            this.lblThirdColRows.Text = "2 рядки для 3-го стовпця:";
            // 
            // txtThirdColRow1
            // 
            this.txtThirdColRow1.Location = new System.Drawing.Point(563, 389);
            this.txtThirdColRow1.Name = "txtThirdColRow1";
            this.txtThirdColRow1.Size = new System.Drawing.Size(60, 22);
            this.txtThirdColRow1.TabIndex = 13;
            // 
            // txtThirdColRow2
            // 
            this.txtThirdColRow2.Location = new System.Drawing.Point(629, 389);
            this.txtThirdColRow2.Name = "txtThirdColRow2";
            this.txtThirdColRow2.Size = new System.Drawing.Size(60, 22);
            this.txtThirdColRow2.TabIndex = 14;
            // 
            // btnSumThirdColumn
            // 
            this.btnSumThirdColumn.Location = new System.Drawing.Point(563, 417);
            this.btnSumThirdColumn.Name = "btnSumThirdColumn";
            this.btnSumThirdColumn.Size = new System.Drawing.Size(210, 35);
            this.btnSumThirdColumn.TabIndex = 15;
            this.btnSumThirdColumn.Text = "Сума 2 елементів 3-го стовпця";
            this.btnSumThirdColumn.UseVisualStyleBackColor = true;
            this.btnSumThirdColumn.Click += new System.EventHandler(this.btnSumThirdColumn_Click);
            // 
            // lblSecondRowCols
            // 
            this.lblSecondRowCols.AutoSize = true;
            this.lblSecondRowCols.Location = new System.Drawing.Point(560, 485);
            this.lblSecondRowCols.Name = "lblSecondRowCols";
            this.lblSecondRowCols.Size = new System.Drawing.Size(170, 16);
            this.lblSecondRowCols.TabIndex = 16;
            this.lblSecondRowCols.Text = "2 стовпці для 2-го рядка:";
            // 
            // txtSecondRowCol1
            // 
            this.txtSecondRowCol1.Location = new System.Drawing.Point(563, 504);
            this.txtSecondRowCol1.Name = "txtSecondRowCol1";
            this.txtSecondRowCol1.Size = new System.Drawing.Size(60, 22);
            this.txtSecondRowCol1.TabIndex = 17;
            // 
            // txtSecondRowCol2
            // 
            this.txtSecondRowCol2.Location = new System.Drawing.Point(629, 504);
            this.txtSecondRowCol2.Name = "txtSecondRowCol2";
            this.txtSecondRowCol2.Size = new System.Drawing.Size(60, 22);
            this.txtSecondRowCol2.TabIndex = 18;
            // 
            // btnProductSecondRow
            // 
            this.btnProductSecondRow.Location = new System.Drawing.Point(563, 532);
            this.btnProductSecondRow.Name = "btnProductSecondRow";
            this.btnProductSecondRow.Size = new System.Drawing.Size(210, 35);
            this.btnProductSecondRow.TabIndex = 19;
            this.btnProductSecondRow.Text = "Добуток 2 елементів 2-го рядка";
            this.btnProductSecondRow.UseVisualStyleBackColor = true;
            this.btnProductSecondRow.Click += new System.EventHandler(this.btnProductSecondRow_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 630);
            this.Controls.Add(this.btnProductSecondRow);
            this.Controls.Add(this.txtSecondRowCol2);
            this.Controls.Add(this.txtSecondRowCol1);
            this.Controls.Add(this.lblSecondRowCols);
            this.Controls.Add(this.btnSumThirdColumn);
            this.Controls.Add(this.txtThirdColRow2);
            this.Controls.Add(this.txtThirdColRow1);
            this.Controls.Add(this.lblThirdColRows);
            this.Controls.Add(this.txtMatrixResult);
            this.Controls.Add(this.btnCreateMatrix);
            this.Controls.Add(this.txtMatrixInput);
            this.Controls.Add(this.lblMatrixInput);
            this.Controls.Add(this.txtCols);
            this.Controls.Add(this.txtRows);
            this.Controls.Add(this.lblCols);
            this.Controls.Add(this.lblRows);
            this.Controls.Add(this.txtArrayResult);
            this.Controls.Add(this.btnSolveArray);
            this.Controls.Add(this.txtArrayInput);
            this.Controls.Add(this.lblArrayInput);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Лабораторна робота 18 - Варіант 13";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblArrayInput;
        private System.Windows.Forms.TextBox txtArrayInput;
        private System.Windows.Forms.Button btnSolveArray;
        private System.Windows.Forms.TextBox txtArrayResult;
        private System.Windows.Forms.Label lblRows;
        private System.Windows.Forms.Label lblCols;
        private System.Windows.Forms.TextBox txtRows;
        private System.Windows.Forms.TextBox txtCols;
        private System.Windows.Forms.Label lblMatrixInput;
        private System.Windows.Forms.TextBox txtMatrixInput;
        private System.Windows.Forms.Button btnCreateMatrix;
        private System.Windows.Forms.TextBox txtMatrixResult;
        private System.Windows.Forms.Label lblThirdColRows;
        private System.Windows.Forms.TextBox txtThirdColRow1;
        private System.Windows.Forms.TextBox txtThirdColRow2;
        private System.Windows.Forms.Button btnSumThirdColumn;
        private System.Windows.Forms.Label lblSecondRowCols;
        private System.Windows.Forms.TextBox txtSecondRowCol1;
        private System.Windows.Forms.TextBox txtSecondRowCol2;
        private System.Windows.Forms.Button btnProductSecondRow;
    }
}