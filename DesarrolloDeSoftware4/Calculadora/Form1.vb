Public Class Form1
    Private Sub lbl_num2_Click(sender As Object, e As EventArgs) Handles lbl_num2.Click

    End Sub

    Private Sub btn_sumar_Click(sender As Object, e As EventArgs) Handles btn_sumar.Click
        txt_res.Text = CInt(txt_num1.Text) + CInt(txt_num2.Text)

    End Sub

    Private Sub btn_restar_Click(sender As Object, e As EventArgs) Handles btn_restar.Click
        txt_res.Text = CInt(txt_num1.Text) - CInt(txt_num2.Text)
    End Sub

    Private Sub btn_multiplicar_Click(sender As Object, e As EventArgs) Handles btn_multiplicar.Click
        txt_res.Text = CInt(txt_num1.Text) * CInt(txt_num2.Text)
    End Sub

    Private Sub btn_dividir_Click(sender As Object, e As EventArgs) Handles btn_dividir.Click
        txt_res.Text = CInt(txt_num1.Text) / CInt(txt_num2.Text)
    End Sub
End Class
