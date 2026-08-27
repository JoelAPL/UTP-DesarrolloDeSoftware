<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.lbl_titulo = New System.Windows.Forms.Label()
        Me.lbl_num1 = New System.Windows.Forms.Label()
        Me.txt_num1 = New System.Windows.Forms.TextBox()
        Me.lbl_num2 = New System.Windows.Forms.Label()
        Me.txt_num2 = New System.Windows.Forms.TextBox()
        Me.lbl_res = New System.Windows.Forms.Label()
        Me.txt_res = New System.Windows.Forms.TextBox()
        Me.btn_sumar = New System.Windows.Forms.Button()
        Me.btn_restar = New System.Windows.Forms.Button()
        Me.btn_multiplicar = New System.Windows.Forms.Button()
        Me.btn_dividir = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lbl_titulo
        '
        Me.lbl_titulo.AutoSize = True
        Me.lbl_titulo.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lbl_titulo.Location = New System.Drawing.Point(296, 25)
        Me.lbl_titulo.Name = "lbl_titulo"
        Me.lbl_titulo.Size = New System.Drawing.Size(169, 37)
        Me.lbl_titulo.TabIndex = 0
        Me.lbl_titulo.Text = "Calculadora"
        '
        'lbl_num1
        '
        Me.lbl_num1.AutoSize = True
        Me.lbl_num1.Location = New System.Drawing.Point(204, 126)
        Me.lbl_num1.Name = "lbl_num1"
        Me.lbl_num1.Size = New System.Drawing.Size(40, 15)
        Me.lbl_num1.TabIndex = 1
        Me.lbl_num1.Text = "Num1"
        '
        'txt_num1
        '
        Me.txt_num1.Location = New System.Drawing.Point(309, 118)
        Me.txt_num1.Name = "txt_num1"
        Me.txt_num1.Size = New System.Drawing.Size(100, 23)
        Me.txt_num1.TabIndex = 2
        '
        'lbl_num2
        '
        Me.lbl_num2.AutoSize = True
        Me.lbl_num2.Location = New System.Drawing.Point(204, 166)
        Me.lbl_num2.Name = "lbl_num2"
        Me.lbl_num2.Size = New System.Drawing.Size(40, 15)
        Me.lbl_num2.TabIndex = 3
        Me.lbl_num2.Text = "Num2"
        '
        'txt_num2
        '
        Me.txt_num2.Location = New System.Drawing.Point(309, 158)
        Me.txt_num2.Name = "txt_num2"
        Me.txt_num2.Size = New System.Drawing.Size(100, 23)
        Me.txt_num2.TabIndex = 4
        '
        'lbl_res
        '
        Me.lbl_res.AutoSize = True
        Me.lbl_res.Location = New System.Drawing.Point(204, 216)
        Me.lbl_res.Name = "lbl_res"
        Me.lbl_res.Size = New System.Drawing.Size(25, 15)
        Me.lbl_res.TabIndex = 5
        Me.lbl_res.Text = "Res"
        '
        'txt_res
        '
        Me.txt_res.Location = New System.Drawing.Point(309, 208)
        Me.txt_res.Name = "txt_res"
        Me.txt_res.Size = New System.Drawing.Size(100, 23)
        Me.txt_res.TabIndex = 6
        '
        'btn_sumar
        '
        Me.btn_sumar.Location = New System.Drawing.Point(233, 274)
        Me.btn_sumar.Name = "btn_sumar"
        Me.btn_sumar.Size = New System.Drawing.Size(75, 23)
        Me.btn_sumar.TabIndex = 7
        Me.btn_sumar.Text = "Sumar"
        Me.btn_sumar.UseVisualStyleBackColor = True
        '
        'btn_restar
        '
        Me.btn_restar.Location = New System.Drawing.Point(344, 274)
        Me.btn_restar.Name = "btn_restar"
        Me.btn_restar.Size = New System.Drawing.Size(75, 23)
        Me.btn_restar.TabIndex = 8
        Me.btn_restar.Text = "Restar"
        Me.btn_restar.UseVisualStyleBackColor = True
        '
        'btn_multiplicar
        '
        Me.btn_multiplicar.Location = New System.Drawing.Point(442, 277)
        Me.btn_multiplicar.Name = "btn_multiplicar"
        Me.btn_multiplicar.Size = New System.Drawing.Size(75, 23)
        Me.btn_multiplicar.TabIndex = 9
        Me.btn_multiplicar.Text = "Multiplicar"
        Me.btn_multiplicar.UseVisualStyleBackColor = True
        '
        'btn_dividir
        '
        Me.btn_dividir.Location = New System.Drawing.Point(243, 315)
        Me.btn_dividir.Name = "btn_dividir"
        Me.btn_dividir.Size = New System.Drawing.Size(75, 23)
        Me.btn_dividir.TabIndex = 10
        Me.btn_dividir.Text = "Dividir"
        Me.btn_dividir.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btn_dividir)
        Me.Controls.Add(Me.btn_multiplicar)
        Me.Controls.Add(Me.btn_restar)
        Me.Controls.Add(Me.btn_sumar)
        Me.Controls.Add(Me.txt_res)
        Me.Controls.Add(Me.lbl_res)
        Me.Controls.Add(Me.txt_num2)
        Me.Controls.Add(Me.lbl_num2)
        Me.Controls.Add(Me.txt_num1)
        Me.Controls.Add(Me.lbl_num1)
        Me.Controls.Add(Me.lbl_titulo)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lbl_titulo As Label
    Friend WithEvents lbl_num1 As Label
    Friend WithEvents txt_num1 As TextBox
    Friend WithEvents lbl_num2 As Label
    Friend WithEvents txt_num2 As TextBox
    Friend WithEvents lbl_res As Label
    Friend WithEvents txt_res As TextBox
    Friend WithEvents btn_sumar As Button
    Friend WithEvents btn_restar As Button
    Friend WithEvents btn_multiplicar As Button
    Friend WithEvents btn_dividir As Button
End Class
