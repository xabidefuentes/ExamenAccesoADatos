<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormCreditos
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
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

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormCreditos))
        Me.lblRepos = New System.Windows.Forms.Label()
        Me.lblNombre = New System.Windows.Forms.Label()
        Me.pbFoto = New System.Windows.Forms.PictureBox()
        CType(Me.pbFoto, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblRepos
        '
        Me.lblRepos.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!)
        Me.lblRepos.Location = New System.Drawing.Point(29, 296)
        Me.lblRepos.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblRepos.Name = "lblRepos"
        Me.lblRepos.Size = New System.Drawing.Size(480, 31)
        Me.lblRepos.TabIndex = 8
        Me.lblRepos.Text = "Repositorios públicos: 0"
        Me.lblRepos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblNombre
        '
        Me.lblNombre.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblNombre.Location = New System.Drawing.Point(29, 247)
        Me.lblNombre.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblNombre.Name = "lblNombre"
        Me.lblNombre.Size = New System.Drawing.Size(480, 37)
        Me.lblNombre.TabIndex = 7
        Me.lblNombre.Text = "Cargando..."
        Me.lblNombre.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pbFoto
        '
        Me.pbFoto.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pbFoto.Location = New System.Drawing.Point(169, 38)
        Me.pbFoto.Margin = New System.Windows.Forms.Padding(4)
        Me.pbFoto.Name = "pbFoto"
        Me.pbFoto.Size = New System.Drawing.Size(200, 185)
        Me.pbFoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pbFoto.TabIndex = 6
        Me.pbFoto.TabStop = False
        '
        'FormCreditos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.AntiqueWhite
        Me.ClientSize = New System.Drawing.Size(535, 386)
        Me.Controls.Add(Me.lblRepos)
        Me.Controls.Add(Me.lblNombre)
        Me.Controls.Add(Me.pbFoto)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FormCreditos"
        Me.Text = "Creditos"
        CType(Me.pbFoto, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents lblRepos As Label
    Friend WithEvents lblNombre As Label
    Friend WithEvents pbFoto As PictureBox
End Class
