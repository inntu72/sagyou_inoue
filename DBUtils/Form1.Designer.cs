namespace DBUtils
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
            components = new System.ComponentModel.Container();
            bindingSource1 = new BindingSource(components);
            dataSet11 = new DataSet1();
            kanshI_masterTableAdapter1 = new DBUtils.DataSet1TableAdapters.KANSHI_MASTERTableAdapter();
            kANSHIMASTERBindingSource1 = new BindingSource(components);
            dataGridView1 = new DataGridView();
            pATHDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            sEIDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            mEIDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            mAILDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            iDADDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            expr1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            expr2DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            expr3DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            expr4DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            expr5DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataSet11).BeginInit();
            ((System.ComponentModel.ISupportInitialize)kANSHIMASTERBindingSource1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // bindingSource1
            // 
            bindingSource1.AllowNew = true;
            bindingSource1.DataSource = dataSet11;
            bindingSource1.Position = 0;
            bindingSource1.CurrentChanged += bindingSource1_CurrentChanged;
            // 
            // dataSet11
            // 
            dataSet11.DataSetName = "DataSet1";
            dataSet11.Namespace = "http://tempuri.org/DataSet1.xsd";
            dataSet11.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // kanshI_masterTableAdapter1
            // 
            kanshI_masterTableAdapter1.ClearBeforeFill = true;
            // 
            // kANSHIMASTERBindingSource1
            // 
            kANSHIMASTERBindingSource1.DataMember = "KANSHI_MASTER";
            kANSHIMASTERBindingSource1.DataSource = bindingSource1;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { pATHDataGridViewTextBoxColumn, sEIDataGridViewTextBoxColumn, mEIDataGridViewTextBoxColumn, mAILDataGridViewTextBoxColumn, iDADDataGridViewTextBoxColumn, expr1DataGridViewTextBoxColumn, expr2DataGridViewTextBoxColumn, expr3DataGridViewTextBoxColumn, expr4DataGridViewTextBoxColumn, expr5DataGridViewTextBoxColumn });
            dataGridView1.DataSource = kANSHIMASTERBindingSource1;
            dataGridView1.Location = new Point(12, 6);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(772, 434);
            dataGridView1.TabIndex = 0;
            // 
            // pATHDataGridViewTextBoxColumn
            // 
            pATHDataGridViewTextBoxColumn.DataPropertyName = "PATH";
            pATHDataGridViewTextBoxColumn.HeaderText = "PATH";
            pATHDataGridViewTextBoxColumn.Name = "pATHDataGridViewTextBoxColumn";
            // 
            // sEIDataGridViewTextBoxColumn
            // 
            sEIDataGridViewTextBoxColumn.DataPropertyName = "SEI";
            sEIDataGridViewTextBoxColumn.HeaderText = "SEI";
            sEIDataGridViewTextBoxColumn.Name = "sEIDataGridViewTextBoxColumn";
            // 
            // mEIDataGridViewTextBoxColumn
            // 
            mEIDataGridViewTextBoxColumn.DataPropertyName = "MEI";
            mEIDataGridViewTextBoxColumn.HeaderText = "MEI";
            mEIDataGridViewTextBoxColumn.Name = "mEIDataGridViewTextBoxColumn";
            // 
            // mAILDataGridViewTextBoxColumn
            // 
            mAILDataGridViewTextBoxColumn.DataPropertyName = "MAIL";
            mAILDataGridViewTextBoxColumn.HeaderText = "MAIL";
            mAILDataGridViewTextBoxColumn.Name = "mAILDataGridViewTextBoxColumn";
            // 
            // iDADDataGridViewTextBoxColumn
            // 
            iDADDataGridViewTextBoxColumn.DataPropertyName = "ID_AD";
            iDADDataGridViewTextBoxColumn.HeaderText = "ID_AD";
            iDADDataGridViewTextBoxColumn.Name = "iDADDataGridViewTextBoxColumn";
            // 
            // expr1DataGridViewTextBoxColumn
            // 
            expr1DataGridViewTextBoxColumn.DataPropertyName = "Expr1";
            expr1DataGridViewTextBoxColumn.HeaderText = "Expr1";
            expr1DataGridViewTextBoxColumn.Name = "expr1DataGridViewTextBoxColumn";
            // 
            // expr2DataGridViewTextBoxColumn
            // 
            expr2DataGridViewTextBoxColumn.DataPropertyName = "Expr2";
            expr2DataGridViewTextBoxColumn.HeaderText = "Expr2";
            expr2DataGridViewTextBoxColumn.Name = "expr2DataGridViewTextBoxColumn";
            // 
            // expr3DataGridViewTextBoxColumn
            // 
            expr3DataGridViewTextBoxColumn.DataPropertyName = "Expr3";
            expr3DataGridViewTextBoxColumn.HeaderText = "Expr3";
            expr3DataGridViewTextBoxColumn.Name = "expr3DataGridViewTextBoxColumn";
            // 
            // expr4DataGridViewTextBoxColumn
            // 
            expr4DataGridViewTextBoxColumn.DataPropertyName = "Expr4";
            expr4DataGridViewTextBoxColumn.HeaderText = "Expr4";
            expr4DataGridViewTextBoxColumn.Name = "expr4DataGridViewTextBoxColumn";
            // 
            // expr5DataGridViewTextBoxColumn
            // 
            expr5DataGridViewTextBoxColumn.DataPropertyName = "Expr5";
            expr5DataGridViewTextBoxColumn.HeaderText = "Expr5";
            expr5DataGridViewTextBoxColumn.Name = "expr5DataGridViewTextBoxColumn";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataSet11).EndInit();
            ((System.ComponentModel.ISupportInitialize)kANSHIMASTERBindingSource1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private BindingSource bindingSource1;
        private DataSet1TableAdapters.KANSHI_MASTERTableAdapter kanshI_masterTableAdapter1;
        private DataSet1 dataSet11;
        private BindingSource kANSHIMASTERBindingSource1;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn pATHDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn sEIDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn mEIDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn mAILDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn iDADDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn expr1DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn expr2DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn expr3DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn expr4DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn expr5DataGridViewTextBoxColumn;
    }
}
