Imports GVSoft.SistemaGerencial.ReglaNegocio
Imports GVSoft.SistemaGerencial.Utilidades

Public Class frmInsertarCheque

    Private Sub regCheque()

        Dim regCheq As New RNCheques
        Dim Resultado As Object()


        Resultado = regCheq.InsertaCheque(SUConversiones.ConvierteAInt(txtNumTransaccion.Text.Trim()), SUConversiones.ConvierteAInt(txtCodBeneficiario.Text.Trim()), txtNomBeneficiario.Text.Trim(),
                                       txtDescripcionCheque.Text.Trim(), DateTimePicker1.Value, txtSignoMonedaCuenta.Text.Trim(),
                                       SUConversiones.ConvierteADouble(txtMontoCheque.Text.Trim()), SUConversiones.ConvierteAInt(Label16.Text.Trim()))
        MsgBox(Resultado(1))
    End Sub

    Private Sub cmdGuardar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdGuardar.Click

        regCheque()

    End Sub

    Private Sub btnSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSalir.Click
        Me.Close()
    End Sub
End Class