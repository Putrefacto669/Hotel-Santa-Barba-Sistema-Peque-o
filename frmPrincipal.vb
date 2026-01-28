Public Class frmPrincipal
    Private Sub btnAgregar_Click(sender As Object, e As EventArgs) Handles btnAgregar.Click
        If txtNuevo.Text.Trim <> "" Then
            ListClientes.Items.Add(txtNuevo.Text.Trim)
            ListClientes.Sorted = True ' Ordena automáticamente
            txtNuevo.Clear()
            txtNuevo.Focus()


            ' Contador usando ListCount
            lblClientes.Text = "Número Total de Clientes: " & ListClientes.Items.Count
        Else
            MessageBox.Show("Ingrese el nombre del cliente", "Aviso",
            MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnLimpiar_Click(sender As Object, e As EventArgs) Handles btnLimpiar.Click
        txtNuevo.Clear()
        lblClientes.Text = "Número Total de Clientes: 0"
        ListClientes.Items.Clear()
        txtNuevo.Focus()
    End Sub

    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click
        Me.Close()
    End Sub

    Private Sub txtNuevo_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtNuevo.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            btnAgregar.PerformClick()
        End If
    End Sub
End Class
