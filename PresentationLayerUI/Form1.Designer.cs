namespace PresentationLayerUI
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnList = new System.Windows.Forms.Button();
            this.btnSumComment = new System.Windows.Forms.Button();
            this.btnSumRating = new System.Windows.Forms.Button();
            this.btnStoreRating = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblSumComment = new System.Windows.Forms.Label();
            this.lblSumRating = new System.Windows.Forms.Label();
            this.lblStoreRating = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(12, 12);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(288, 342);
            this.dataGridView1.TabIndex = 0;
            // 
            // btnList
            // 
            this.btnList.Location = new System.Drawing.Point(12, 360);
            this.btnList.Name = "btnList";
            this.btnList.Size = new System.Drawing.Size(81, 34);
            this.btnList.TabIndex = 1;
            this.btnList.Text = "Listele";
            this.btnList.UseVisualStyleBackColor = true;
            this.btnList.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnSumComment
            // 
            this.btnSumComment.Location = new System.Drawing.Point(99, 360);
            this.btnSumComment.Name = "btnSumComment";
            this.btnSumComment.Size = new System.Drawing.Size(201, 34);
            this.btnSumComment.TabIndex = 2;
            this.btnSumComment.Text = "Mağaza Toplam Yorum";
            this.btnSumComment.UseVisualStyleBackColor = true;
            this.btnSumComment.Click += new System.EventHandler(this.btnSumComment_Click);
            // 
            // btnSumRating
            // 
            this.btnSumRating.Location = new System.Drawing.Point(99, 400);
            this.btnSumRating.Name = "btnSumRating";
            this.btnSumRating.Size = new System.Drawing.Size(201, 34);
            this.btnSumRating.TabIndex = 3;
            this.btnSumRating.Text = "Mağaza Toplam Derece";
            this.btnSumRating.UseVisualStyleBackColor = true;
            this.btnSumRating.Click += new System.EventHandler(this.btnSumRating_Click);
            // 
            // btnStoreRating
            // 
            this.btnStoreRating.Location = new System.Drawing.Point(99, 440);
            this.btnStoreRating.Name = "btnStoreRating";
            this.btnStoreRating.Size = new System.Drawing.Size(201, 34);
            this.btnStoreRating.TabIndex = 4;
            this.btnStoreRating.Text = "Mağazanın Ortalama Derecesi";
            this.btnStoreRating.UseVisualStyleBackColor = true;
            this.btnStoreRating.Click += new System.EventHandler(this.btnStoreRating_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(351, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(155, 16);
            this.label1.TabIndex = 5;
            this.label1.Text = "Mağazanın Yorum Sayısı";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(325, 44);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(181, 16);
            this.label2.TabIndex = 6;
            this.label2.Text = "Mağazanın Toplam Derecesi";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(317, 76);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(189, 16);
            this.label3.TabIndex = 7;
            this.label3.Text = "Mağazanın Ortalama Derecesi";
            // 
            // lblSumComment
            // 
            this.lblSumComment.AutoSize = true;
            this.lblSumComment.Location = new System.Drawing.Point(521, 12);
            this.lblSumComment.Name = "lblSumComment";
            this.lblSumComment.Size = new System.Drawing.Size(21, 16);
            this.lblSumComment.TabIndex = 8;
            this.lblSumComment.Text = "00";
            // 
            // lblSumRating
            // 
            this.lblSumRating.AutoSize = true;
            this.lblSumRating.Location = new System.Drawing.Point(521, 44);
            this.lblSumRating.Name = "lblSumRating";
            this.lblSumRating.Size = new System.Drawing.Size(21, 16);
            this.lblSumRating.TabIndex = 9;
            this.lblSumRating.Text = "00";
            // 
            // lblStoreRating
            // 
            this.lblStoreRating.AutoSize = true;
            this.lblStoreRating.Location = new System.Drawing.Point(521, 76);
            this.lblStoreRating.Name = "lblStoreRating";
            this.lblStoreRating.Size = new System.Drawing.Size(21, 16);
            this.lblStoreRating.TabIndex = 10;
            this.lblStoreRating.Text = "00";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(855, 541);
            this.Controls.Add(this.lblStoreRating);
            this.Controls.Add(this.lblSumRating);
            this.Controls.Add(this.lblSumComment);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnStoreRating);
            this.Controls.Add(this.btnSumRating);
            this.Controls.Add(this.btnSumComment);
            this.Controls.Add(this.btnList);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnList;
        private System.Windows.Forms.Button btnSumComment;
        private System.Windows.Forms.Button btnSumRating;
        private System.Windows.Forms.Button btnStoreRating;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblSumComment;
        private System.Windows.Forms.Label lblSumRating;
        private System.Windows.Forms.Label lblStoreRating;
    }
}

