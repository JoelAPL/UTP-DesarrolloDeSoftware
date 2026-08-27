Public Class Form1
    Private Sub btn_nombre_Click(sender As Object, e As EventArgs) Handles btn_nombre.Click
        txt_nombre.Text = "Juan"

    End Sub

    Private Sub btn_copiar_Click(sender As Object, e As EventArgs) Handles btn_copiar.Click
        txt_apellido.Text = txt_nombre.Text

    End Sub

    Private Sub btn_limpiar_Click(sender As Object, e As EventArgs) Handles btn_limpiar.Click
        txt_nombre.Text = ""
        txt_apellido.Clear()
    End Sub

    Private Sub btn_doble_Click(sender As Object, e As EventArgs) Handles btn_doble.Click
        txt_apellido.Text = txt_nombre.Text * 2
    End Sub
End Class
