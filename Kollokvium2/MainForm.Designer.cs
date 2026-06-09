namespace Kollokvium2
{
    partial class MainForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.listBoxAvailable = new System.Windows.Forms.ListBox();
            this.listBoxBooked = new System.Windows.Forms.ListBox();
            this.buttonBook = new System.Windows.Forms.Button();
            this.buttonCheck = new System.Windows.Forms.Button();
            this.lblAvailable = new System.Windows.Forms.Label();
            this.lblBooked = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // listBoxAvailable
            // 
            this.listBoxAvailable.FormattingEnabled = true;
            this.listBoxAvailable.Location = new System.Drawing.Point(111, 79);
            this.listBoxAvailable.Name = "listBoxAvailable";
            this.listBoxAvailable.Size = new System.Drawing.Size(120, 95);
            this.listBoxAvailable.TabIndex = 0;
            // 
            // listBoxBooked
            // 
            this.listBoxBooked.FormattingEnabled = true;
            this.listBoxBooked.Location = new System.Drawing.Point(324, 79);
            this.listBoxBooked.Name = "listBoxBooked";
            this.listBoxBooked.Size = new System.Drawing.Size(120, 95);
            this.listBoxBooked.TabIndex = 1;
            // 
            // buttonBook
            // 
            this.buttonBook.Location = new System.Drawing.Point(111, 214);
            this.buttonBook.Name = "buttonBook";
            this.buttonBook.Size = new System.Drawing.Size(120, 40);
            this.buttonBook.TabIndex = 2;
            this.buttonBook.Text = "Забронировать";
            this.buttonBook.UseVisualStyleBackColor = true;
            this.buttonBook.Click += new System.EventHandler(this.btnBook_Click);
            // 
            // buttonCheck
            // 
            this.buttonCheck.Location = new System.Drawing.Point(324, 214);
            this.buttonCheck.Name = "buttonCheck";
            this.buttonCheck.Size = new System.Drawing.Size(120, 40);
            this.buttonCheck.TabIndex = 3;
            this.buttonCheck.Text = "Проверка";
            this.buttonCheck.UseVisualStyleBackColor = true;
            this.buttonCheck.Click += new System.EventHandler(this.btnCheck_Click);
            // 
            // lblAvailable
            // 
            this.lblAvailable.AutoSize = true;
            this.lblAvailable.Location = new System.Drawing.Point(126, 34);
            this.lblAvailable.Name = "lblAvailable";
            this.lblAvailable.Size = new System.Drawing.Size(105, 13);
            this.lblAvailable.TabIndex = 4;
            this.lblAvailable.Text = "Доступная техника";
            // 
            // lblBooked
            // 
            this.lblBooked.AutoSize = true;
            this.lblBooked.Location = new System.Drawing.Point(304, 34);
            this.lblBooked.Name = "lblBooked";
            this.lblBooked.Size = new System.Drawing.Size(140, 13);
            this.lblBooked.TabIndex = 5;
            this.lblBooked.Text = "Забронтрованная техника";
            // 
            // MainForm
            // 
            this.AccessibleDescription = "lis";
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblBooked);
            this.Controls.Add(this.lblAvailable);
            this.Controls.Add(this.buttonCheck);
            this.Controls.Add(this.buttonBook);
            this.Controls.Add(this.listBoxBooked);
            this.Controls.Add(this.listBoxAvailable);
            this.Name = "MainForm";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox listBoxAvailable;
        private System.Windows.Forms.ListBox listBoxBooked;
        private System.Windows.Forms.Button buttonBook;
        private System.Windows.Forms.Button buttonCheck;
        private System.Windows.Forms.Label lblAvailable;
        private System.Windows.Forms.Label lblBooked;
    }
}

