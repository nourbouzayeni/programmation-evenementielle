<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.lblDate = New System.Windows.Forms.Label()
        Me.btnajouter = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.agetxt = New System.Windows.Forms.NumericUpDown()
        Me.dgvlistePatients = New System.Windows.Forms.DataGridView()
        Me.code = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.nom = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.prénom = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Age = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.prenomtxt = New System.Windows.Forms.TextBox()
        Me.nomtxt = New System.Windows.Forms.TextBox()
        Me.ErrorProvider1 = New System.Windows.Forms.ErrorProvider(Me.components)
        CType(Me.agetxt, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvlistePatients, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(49, 29)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(296, 29)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Ajouter un nouveau patient"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(51, 100)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(65, 29)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Nom"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(53, 159)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(96, 29)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "prénom"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(60, 219)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(56, 29)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "Age"
        '
        'lblDate
        '
        Me.lblDate.AutoSize = True
        Me.lblDate.Location = New System.Drawing.Point(513, 42)
        Me.lblDate.Name = "lblDate"
        Me.lblDate.Size = New System.Drawing.Size(0, 16)
        Me.lblDate.TabIndex = 4
        '
        'btnajouter
        '
        Me.btnajouter.BackColor = System.Drawing.Color.LawnGreen
        Me.btnajouter.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnajouter.Location = New System.Drawing.Point(56, 274)
        Me.btnajouter.Name = "btnajouter"
        Me.btnajouter.Size = New System.Drawing.Size(104, 49)
        Me.btnajouter.TabIndex = 5
        Me.btnajouter.Text = "Ajouter"
        Me.btnajouter.UseVisualStyleBackColor = False
        '
        'Button2
        '
        Me.Button2.BackColor = System.Drawing.Color.Red
        Me.Button2.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button2.Location = New System.Drawing.Point(212, 276)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(114, 49)
        Me.Button2.TabIndex = 6
        Me.Button2.Text = "Annuler"
        Me.Button2.UseVisualStyleBackColor = False
        '
        'agetxt
        '
        Me.agetxt.Location = New System.Drawing.Point(212, 219)
        Me.agetxt.Name = "agetxt"
        Me.agetxt.Size = New System.Drawing.Size(185, 22)
        Me.agetxt.TabIndex = 7
        '
        'dgvlistePatients
        '
        Me.dgvlistePatients.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvlistePatients.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.code, Me.nom, Me.prénom, Me.Age})
        Me.dgvlistePatients.Location = New System.Drawing.Point(416, 85)
        Me.dgvlistePatients.Name = "dgvlistePatients"
        Me.dgvlistePatients.RowHeadersWidth = 51
        Me.dgvlistePatients.RowTemplate.Height = 24
        Me.dgvlistePatients.Size = New System.Drawing.Size(515, 272)
        Me.dgvlistePatients.TabIndex = 8
        '
        'code
        '
        Me.code.HeaderText = "code"
        Me.code.MinimumWidth = 6
        Me.code.Name = "code"
        Me.code.Width = 125
        '
        'nom
        '
        Me.nom.HeaderText = "nom"
        Me.nom.MinimumWidth = 6
        Me.nom.Name = "nom"
        Me.nom.Width = 125
        '
        'prénom
        '
        Me.prénom.HeaderText = "Prénom"
        Me.prénom.MinimumWidth = 6
        Me.prénom.Name = "prénom"
        Me.prénom.Width = 125
        '
        'Age
        '
        Me.Age.HeaderText = "Age"
        Me.Age.MinimumWidth = 6
        Me.Age.Name = "Age"
        Me.Age.Width = 125
        '
        'prenomtxt
        '
        Me.prenomtxt.Location = New System.Drawing.Point(212, 159)
        Me.prenomtxt.Name = "prenomtxt"
        Me.prenomtxt.Size = New System.Drawing.Size(185, 22)
        Me.prenomtxt.TabIndex = 9
        '
        'nomtxt
        '
        Me.nomtxt.Location = New System.Drawing.Point(212, 106)
        Me.nomtxt.Name = "nomtxt"
        Me.nomtxt.Size = New System.Drawing.Size(185, 22)
        Me.nomtxt.TabIndex = 10
        '
        'ErrorProvider1
        '
        Me.ErrorProvider1.ContainerControl = Me
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Ivory
        Me.ClientSize = New System.Drawing.Size(943, 450)
        Me.Controls.Add(Me.nomtxt)
        Me.Controls.Add(Me.prenomtxt)
        Me.Controls.Add(Me.dgvlistePatients)
        Me.Controls.Add(Me.agetxt)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.btnajouter)
        Me.Controls.Add(Me.lblDate)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.agetxt, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvlistePatients, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents lblDate As Label
    Friend WithEvents btnajouter As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents agetxt As NumericUpDown
    Friend WithEvents dgvlistePatients As DataGridView
    Friend WithEvents prenomtxt As TextBox
    Friend WithEvents nomtxt As TextBox
    Friend WithEvents code As DataGridViewTextBoxColumn
    Friend WithEvents nom As DataGridViewTextBoxColumn
    Friend WithEvents prénom As DataGridViewTextBoxColumn
    Friend WithEvents Age As DataGridViewTextBoxColumn
    Friend WithEvents ErrorProvider1 As ErrorProvider
End Class
