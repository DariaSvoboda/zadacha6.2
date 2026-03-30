namespace zadacha6._2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label labelAccountNumber;
        private System.Windows.Forms.Label labelBalance;
        private System.Windows.Forms.Label labelAmount;
        private System.Windows.Forms.TextBox textBoxAmount;
        private System.Windows.Forms.Button buttonDeposit;
        private System.Windows.Forms.Button buttonWithdraw;
        private System.Windows.Forms.Button buttonTestSequence;
        private System.Windows.Forms.ListBox listBoxOperations;
        private System.Windows.Forms.Label labelOperations;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            labelAccountNumber = new Label();
            labelBalance = new Label();
            labelAmount = new Label();
            textBoxAmount = new TextBox();
            buttonDeposit = new Button();
            buttonWithdraw = new Button();
            buttonTestSequence = new Button();
            listBoxOperations = new ListBox();
            labelOperations = new Label();
            SuspendLayout();
            // 
            // labelAccountNumber
            // 
            labelAccountNumber.AutoSize = true;
            labelAccountNumber.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            labelAccountNumber.Location = new Point(30, 30);
            labelAccountNumber.Name = "labelAccountNumber";
            labelAccountNumber.Size = new Size(0, 20);
            labelAccountNumber.TabIndex = 0;
            // 
            // labelBalance
            // 
            labelBalance.AutoSize = true;
            labelBalance.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelBalance.Location = new Point(30, 30);
            labelBalance.Name = "labelBalance";
            labelBalance.Size = new Size(82, 20);
            labelBalance.TabIndex = 1;
            labelBalance.Text = "Баланс: 0";
            // 
            // labelAmount
            // 
            labelAmount.AutoSize = true;
            labelAmount.Font = new Font("Microsoft Sans Serif", 10F);
            labelAmount.Location = new Point(30, 78);
            labelAmount.Name = "labelAmount";
            labelAmount.Size = new Size(54, 17);
            labelAmount.TabIndex = 2;
            labelAmount.Text = "Сумма:";
            // 
            // textBoxAmount
            // 
            textBoxAmount.Font = new Font("Microsoft Sans Serif", 10F);
            textBoxAmount.Location = new Point(100, 78);
            textBoxAmount.Name = "textBoxAmount";
            textBoxAmount.Size = new Size(150, 23);
            textBoxAmount.TabIndex = 3;
            // 
            // buttonDeposit
            // 
            buttonDeposit.Font = new Font("Microsoft Sans Serif", 10F);
            buttonDeposit.Location = new Point(30, 125);
            buttonDeposit.Name = "buttonDeposit";
            buttonDeposit.Size = new Size(100, 35);
            buttonDeposit.TabIndex = 4;
            buttonDeposit.Text = "Внести";
            buttonDeposit.UseVisualStyleBackColor = true;
            buttonDeposit.Click += buttonDeposit_Click;
            // 
            // buttonWithdraw
            // 
            buttonWithdraw.Font = new Font("Microsoft Sans Serif", 10F);
            buttonWithdraw.Location = new Point(150, 125);
            buttonWithdraw.Name = "buttonWithdraw";
            buttonWithdraw.Size = new Size(100, 35);
            buttonWithdraw.TabIndex = 5;
            buttonWithdraw.Text = "Снять";
            buttonWithdraw.UseVisualStyleBackColor = true;
            buttonWithdraw.Click += buttonWithdraw_Click;
            // 
            // buttonTestSequence
            // 
            buttonTestSequence.Font = new Font("Microsoft Sans Serif", 10F);
            buttonTestSequence.Location = new Point(274, 125);
            buttonTestSequence.Name = "buttonTestSequence";
            buttonTestSequence.Size = new Size(150, 35);
            buttonTestSequence.TabIndex = 6;
            buttonTestSequence.Text = "Выполнить тест (500, 200, 400)";
            buttonTestSequence.UseVisualStyleBackColor = true;
            buttonTestSequence.Click += buttonTestSequence_Click;
            // 
            // listBoxOperations
            // 
            listBoxOperations.Font = new Font("Microsoft Sans Serif", 10F);
            listBoxOperations.FormattingEnabled = true;
            listBoxOperations.Location = new Point(30, 222);
            listBoxOperations.Name = "listBoxOperations";
            listBoxOperations.Size = new Size(450, 132);
            listBoxOperations.TabIndex = 8;
            // 
            // labelOperations
            // 
            labelOperations.AutoSize = true;
            labelOperations.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelOperations.Location = new Point(30, 186);
            labelOperations.Name = "labelOperations";
            labelOperations.Size = new Size(76, 16);
            labelOperations.TabIndex = 7;
            labelOperations.Text = "Операции:";
            // 
            // Form1
            // 
            ClientSize = new Size(520, 410);
            Controls.Add(listBoxOperations);
            Controls.Add(labelOperations);
            Controls.Add(buttonTestSequence);
            Controls.Add(buttonWithdraw);
            Controls.Add(buttonDeposit);
            Controls.Add(textBoxAmount);
            Controls.Add(labelAmount);
            Controls.Add(labelBalance);
            Controls.Add(labelAccountNumber);
            Name = "Form1";
            Text = "Банковский счет";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}