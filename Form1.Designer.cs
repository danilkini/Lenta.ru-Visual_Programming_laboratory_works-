namespace Lenta.ru
{
    partial class Form1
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
            this.listBoxArticles = new System.Windows.Forms.ListBox();
            this.labelPubDate = new System.Windows.Forms.Label();
            this.labelTitle = new System.Windows.Forms.Label();
            this.pictureBoxArticle = new System.Windows.Forms.PictureBox();
            this.textBoxDescription = new System.Windows.Forms.RichTextBox();
            this.buttonReadMore = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxArticle)).BeginInit();
            this.SuspendLayout();
            // 
            // listBoxArticles
            // 
            this.listBoxArticles.DisplayMember = "Title";
            this.listBoxArticles.FormattingEnabled = true;
            this.listBoxArticles.ItemHeight = 16;
            this.listBoxArticles.Location = new System.Drawing.Point(12, 12);
            this.listBoxArticles.Name = "listBoxArticles";
            this.listBoxArticles.Size = new System.Drawing.Size(336, 340);
            this.listBoxArticles.TabIndex = 0;
            this.listBoxArticles.ValueMember = "Link";
            this.listBoxArticles.SelectedIndexChanged += new System.EventHandler(this.listBoxArticles_SelectedIndexChanged);
            // 
            // labelPubDate
            // 
            this.labelPubDate.AutoSize = true;
            this.labelPubDate.Location = new System.Drawing.Point(525, 50);
            this.labelPubDate.Name = "labelPubDate";
            this.labelPubDate.Size = new System.Drawing.Size(121, 16);
            this.labelPubDate.TabIndex = 1;
            this.labelPubDate.Text = "Дата публикации";
            // 
            // labelTitle
            // 
            this.labelTitle.AutoEllipsis = true;
            this.labelTitle.AutoSize = true;
            this.labelTitle.Location = new System.Drawing.Point(366, 12);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(77, 16);
            this.labelTitle.TabIndex = 2;
            this.labelTitle.Text = "Заголовок";
            this.labelTitle.Click += new System.EventHandler(this.label2_Click);
            // 
            // pictureBoxArticle
            // 
            this.pictureBoxArticle.Location = new System.Drawing.Point(369, 83);
            this.pictureBoxArticle.Name = "pictureBoxArticle";
            this.pictureBoxArticle.Size = new System.Drawing.Size(419, 125);
            this.pictureBoxArticle.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxArticle.TabIndex = 3;
            this.pictureBoxArticle.TabStop = false;
            // 
            // textBoxDescription
            // 
            this.textBoxDescription.Location = new System.Drawing.Point(369, 214);
            this.textBoxDescription.Name = "textBoxDescription";
            this.textBoxDescription.ReadOnly = true;
            this.textBoxDescription.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.textBoxDescription.Size = new System.Drawing.Size(421, 198);
            this.textBoxDescription.TabIndex = 4;
            this.textBoxDescription.Text = "";
            // 
            // buttonReadMore
            // 
            this.buttonReadMore.Enabled = false;
            this.buttonReadMore.Location = new System.Drawing.Point(634, 418);
            this.buttonReadMore.Name = "buttonReadMore";
            this.buttonReadMore.Size = new System.Drawing.Size(140, 28);
            this.buttonReadMore.TabIndex = 7;
            this.buttonReadMore.Text = "Читать Далее";
            this.buttonReadMore.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.buttonReadMore);
            this.Controls.Add(this.textBoxDescription);
            this.Controls.Add(this.pictureBoxArticle);
            this.Controls.Add(this.labelTitle);
            this.Controls.Add(this.labelPubDate);
            this.Controls.Add(this.listBoxArticles);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxArticle)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox listBoxArticles;
        private System.Windows.Forms.Label labelPubDate;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.PictureBox pictureBoxArticle;
        private System.Windows.Forms.RichTextBox textBoxDescription;
        private System.Windows.Forms.Button buttonReadMore;
    }
}

