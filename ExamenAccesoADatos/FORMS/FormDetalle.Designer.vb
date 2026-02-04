<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormDetalle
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormDetalle))
        Me.btnVenderEntradas = New System.Windows.Forms.Button()
        Me.txtSinopsis = New System.Windows.Forms.TextBox()
        Me.lblPrecio = New System.Windows.Forms.Label()
        Me.lblDuracion = New System.Windows.Forms.Label()
        Me.lblAño = New System.Windows.Forms.Label()
        Me.lblTitulo = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnVenderEntradas
        '
        Me.btnVenderEntradas.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnVenderEntradas.Location = New System.Drawing.Point(27, 545)
        Me.btnVenderEntradas.Margin = New System.Windows.Forms.Padding(4)
        Me.btnVenderEntradas.Name = "btnVenderEntradas"
        Me.btnVenderEntradas.Size = New System.Drawing.Size(747, 62)
        Me.btnVenderEntradas.TabIndex = 11
        Me.btnVenderEntradas.Text = "Vender entradas"
        Me.btnVenderEntradas.UseVisualStyleBackColor = True
        '
        'txtSinopsis
        '
        Me.txtSinopsis.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.txtSinopsis.Location = New System.Drawing.Point(29, 336)
        Me.txtSinopsis.Margin = New System.Windows.Forms.Padding(4)
        Me.txtSinopsis.Multiline = True
        Me.txtSinopsis.Name = "txtSinopsis"
        Me.txtSinopsis.ReadOnly = True
        Me.txtSinopsis.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtSinopsis.Size = New System.Drawing.Size(745, 184)
        Me.txtSinopsis.TabIndex = 10
        '
        'lblPrecio
        '
        Me.lblPrecio.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.lblPrecio.Location = New System.Drawing.Point(40, 187)
        Me.lblPrecio.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblPrecio.Name = "lblPrecio"
        Me.lblPrecio.Size = New System.Drawing.Size(178, 25)
        Me.lblPrecio.TabIndex = 9
        Me.lblPrecio.Text = "Precio: 0€"
        '
        'lblDuracion
        '
        Me.lblDuracion.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.lblDuracion.Location = New System.Drawing.Point(40, 150)
        Me.lblDuracion.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblDuracion.Name = "lblDuracion"
        Me.lblDuracion.Size = New System.Drawing.Size(178, 25)
        Me.lblDuracion.TabIndex = 8
        Me.lblDuracion.Text = "Duración: 0 min"
        '
        'lblAño
        '
        Me.lblAño.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.lblAño.Location = New System.Drawing.Point(40, 113)
        Me.lblAño.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblAño.Name = "lblAño"
        Me.lblAño.Size = New System.Drawing.Size(178, 25)
        Me.lblAño.TabIndex = 7
        Me.lblAño.Text = "Año: 0"
        '
        'lblTitulo
        '
        Me.lblTitulo.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitulo.Location = New System.Drawing.Point(40, 64)
        Me.lblTitulo.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblTitulo.Name = "lblTitulo"
        Me.lblTitulo.Size = New System.Drawing.Size(463, 37)
        Me.lblTitulo.TabIndex = 6
        Me.lblTitulo.Text = "Título"
        '
        'PictureBox1
        '
        Me.PictureBox1.Location = New System.Drawing.Point(532, 13)
        Me.PictureBox1.Margin = New System.Windows.Forms.Padding(4)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(240, 295)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 12
        Me.PictureBox1.TabStop = False
        '
        'FormDetalle
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 660)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.btnVenderEntradas)
        Me.Controls.Add(Me.txtSinopsis)
        Me.Controls.Add(Me.lblPrecio)
        Me.Controls.Add(Me.lblDuracion)
        Me.Controls.Add(Me.lblAño)
        Me.Controls.Add(Me.lblTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FormDetalle"
        Me.Text = "Detalles de la pelicula"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnVenderEntradas As Button
    Friend WithEvents txtSinopsis As TextBox
    Friend WithEvents lblPrecio As Label
    Friend WithEvents lblDuracion As Label
    Friend WithEvents lblAño As Label
    Friend WithEvents lblTitulo As Label
    Friend WithEvents PictureBox1 As PictureBox
End Class
